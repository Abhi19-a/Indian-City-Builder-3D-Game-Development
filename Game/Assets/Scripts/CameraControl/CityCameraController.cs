// CityCameraController.cs
// City-builder camera that works with mouse/keyboard (PC) and touch (phone).
//
// PC controls:
//   W A S D / arrow keys ... move
//   Left or middle drag .... move (left-drag is turned off later when a build tool is active)
//   Right drag ............. rotate and tilt
//   Mouse wheel / Z X ...... zoom
//   Q E .................... rotate
// Phone controls:
//   One finger drag ........ move
//   Two finger pinch ....... zoom
//   Two finger twist ....... rotate

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace IndianCityBuilder.CameraControl
{
    public class CityCameraController : MonoBehaviour
    {
        [SerializeField] private Camera cam;

        [Header("Limits")]
        [Tooltip("Half the width of the playable map in metres. The camera focus stays inside it.")]
        [SerializeField] private float mapHalfSize = 480f;
        [SerializeField] private float minDistance = 12f;
        [SerializeField] private float maxDistance = 320f;
        [SerializeField] private float minPitch = 25f;
        [SerializeField] private float maxPitch = 80f;

        [Header("Start view")]
        [SerializeField] private float startYaw = 30f;
        [SerializeField] private float startPitch = 50f;
        [SerializeField] private float startDistance = 120f;

        [Header("Speeds")]
        [Tooltip("Keyboard move speed, as a fraction of the zoom distance per second.")]
        [SerializeField] private float keyPanSpeed = 0.9f;
        [SerializeField] private float keyRotateSpeed = 90f;
        [SerializeField] private float keyZoomSpeed = 1.5f;
        [SerializeField] private float mouseRotateSensitivity = 0.25f;
        [SerializeField] private float scrollZoomStep = 0.12f;
        [SerializeField] private float smoothing = 12f;

        [Tooltip("Build tools turn this off so left-click can place things instead of moving the camera.")]
        public bool allowLeftDragPan = true;

        private Vector3 _pivot, _targetPivot;
        private float _yaw, _targetYaw, _pitch, _targetPitch, _distance, _targetDistance;

        private readonly Plane _ground = new Plane(Vector3.up, Vector3.zero);

        // Drag state (mouse or one finger, or the two-finger midpoint)
        private bool _dragging;
        private Vector3 _dragWorldStart;

        // Two-finger gesture state
        private bool _twoFingerActive;
        private float _lastSpan, _lastAngle;

        // When a gesture starts on top of a UI button, ignore it until all fingers/buttons are released
        private bool _gestureBlockedByUI;
        private int _lastTouchCount;

        private void Awake()
        {
            if (cam == null) cam = GetComponentInChildren<Camera>();
            _pivot = _targetPivot = transform.position;
            _yaw = _targetYaw = startYaw;
            _pitch = _targetPitch = startPitch;
            _distance = _targetDistance = startDistance;
            ApplyTransform();
        }

        private void OnEnable() => EnhancedTouchSupport.Enable();
        private void OnDisable() => EnhancedTouchSupport.Disable();

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;

            if (Touch.activeTouches.Count > 0 || _lastTouchCount > 0)
                HandleTouch();
            else
                HandleMouseAndKeyboard(dt);

            _targetDistance = Mathf.Clamp(_targetDistance, minDistance, maxDistance);
            _targetPitch = Mathf.Clamp(_targetPitch, minPitch, maxPitch);
            _targetPivot.x = Mathf.Clamp(_targetPivot.x, -mapHalfSize, mapHalfSize);
            _targetPivot.z = Mathf.Clamp(_targetPivot.z, -mapHalfSize, mapHalfSize);
            _targetPivot.y = 0f;

            float t = 1f - Mathf.Exp(-smoothing * dt);
            if (!_dragging) _pivot = Vector3.Lerp(_pivot, _targetPivot, t);
            _yaw = Mathf.LerpAngle(_yaw, _targetYaw, t);
            _pitch = Mathf.Lerp(_pitch, _targetPitch, t);
            _distance = Mathf.Lerp(_distance, _targetDistance, t);
            ApplyTransform();
        }

        // ---------------- PC ----------------

        private void HandleMouseAndKeyboard(float dt)
        {
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;

            if (keyboard != null)
            {
                Vector2 move = Vector2.zero;
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) move.y += 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) move.y -= 1f;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) move.x += 1f;
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) move.x -= 1f;
                if (move != Vector2.zero)
                {
                    Quaternion yawRot = Quaternion.Euler(0f, _targetYaw, 0f);
                    Vector3 dir = yawRot * new Vector3(move.x, 0f, move.y).normalized;
                    _targetPivot += dir * (keyPanSpeed * _targetDistance * dt);
                }

                if (keyboard.qKey.isPressed) _targetYaw += keyRotateSpeed * dt;
                if (keyboard.eKey.isPressed) _targetYaw -= keyRotateSpeed * dt;
                if (keyboard.zKey.isPressed) _targetDistance *= 1f - keyZoomSpeed * dt * 0.5f;
                if (keyboard.xKey.isPressed) _targetDistance *= 1f + keyZoomSpeed * dt * 0.5f;
            }

            if (mouse == null) return;

            Vector2 pointer = mouse.position.ReadValue();
            bool anyPressedThisFrame = mouse.leftButton.wasPressedThisFrame ||
                                       mouse.middleButton.wasPressedThisFrame ||
                                       mouse.rightButton.wasPressedThisFrame;
            bool anyHeld = mouse.leftButton.isPressed || mouse.middleButton.isPressed || mouse.rightButton.isPressed;

            if (anyPressedThisFrame && !anyHeldBefore(mouse))
                _gestureBlockedByUI = IsPointerOverUI(-1);
            if (!anyHeld) _gestureBlockedByUI = false;
            if (_gestureBlockedByUI) { _dragging = false; return; }

            // Zoom with wheel (only when not over UI)
            float scroll = mouse.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0.01f && !IsPointerOverUI(-1))
                _targetDistance *= scroll > 0 ? 1f - scrollZoomStep : 1f + scrollZoomStep;

            // Rotate / tilt with right drag
            if (mouse.rightButton.isPressed)
            {
                Vector2 delta = mouse.delta.ReadValue();
                _targetYaw += delta.x * mouseRotateSensitivity;
                _targetPitch -= delta.y * mouseRotateSensitivity;
            }

            // Pan with left or middle drag (ground stays under the cursor)
            bool panHeld = mouse.middleButton.isPressed || (allowLeftDragPan && mouse.leftButton.isPressed);
            UpdateDrag(panHeld, pointer);
        }

        private static bool anyHeldBefore(Mouse mouse)
        {
            // True if some button was already held before this frame (a second button pressed mid-drag)
            return (mouse.leftButton.isPressed && !mouse.leftButton.wasPressedThisFrame) ||
                   (mouse.middleButton.isPressed && !mouse.middleButton.wasPressedThisFrame) ||
                   (mouse.rightButton.isPressed && !mouse.rightButton.wasPressedThisFrame);
        }

        // ---------------- Touch ----------------

        private void HandleTouch()
        {
            var touches = Touch.activeTouches;
            int count = touches.Count;

            // A new gesture starts when the finger count goes up from zero
            if (_lastTouchCount == 0 && count > 0)
                _gestureBlockedByUI = IsPointerOverUI(touches[0].touchId);
            if (count == 0)
            {
                _gestureBlockedByUI = false;
                _dragging = false;
                _twoFingerActive = false;
                _lastTouchCount = 0;
                return;
            }

            // Finger count changed: restart the drag so the camera doesn't jump
            if (count != _lastTouchCount)
            {
                _dragging = false;
                _twoFingerActive = false;
            }
            _lastTouchCount = count;

            if (_gestureBlockedByUI) return;

            if (count == 1)
            {
                UpdateDrag(true, touches[0].screenPosition);
                return;
            }

            Vector2 p0 = touches[0].screenPosition;
            Vector2 p1 = touches[1].screenPosition;
            Vector2 mid = (p0 + p1) * 0.5f;
            float span = Vector2.Distance(p0, p1);
            float angle = Mathf.Atan2(p1.y - p0.y, p1.x - p0.x) * Mathf.Rad2Deg;

            if (_twoFingerActive && span > 1f && _lastSpan > 1f)
            {
                _targetDistance *= _lastSpan / span;                 // pinch = zoom
                _targetYaw -= Mathf.DeltaAngle(_lastAngle, angle);  // twist = rotate
                _distance = _targetDistance;                         // keep ground under fingers
                _yaw = _targetYaw;
            }
            _twoFingerActive = true;
            _lastSpan = span;
            _lastAngle = angle;

            UpdateDrag(true, mid);
        }

        // ---------------- Shared drag ----------------

        private void UpdateDrag(bool held, Vector2 screenPos)
        {
            if (!held)
            {
                _dragging = false;
                return;
            }

            if (!_dragging)
            {
                if (ScreenToGround(screenPos, out _dragWorldStart))
                {
                    _dragging = true;
                    _pivot = _targetPivot; // stop any glide so the drag starts cleanly
                }
                return;
            }

            ApplyTransform(); // make sure the ray uses the latest camera pose
            if (ScreenToGround(screenPos, out Vector3 now))
            {
                Vector3 delta = _dragWorldStart - now;
                delta.y = 0f;
                _targetPivot += delta;
                _targetPivot.x = Mathf.Clamp(_targetPivot.x, -mapHalfSize, mapHalfSize);
                _targetPivot.z = Mathf.Clamp(_targetPivot.z, -mapHalfSize, mapHalfSize);
                _pivot = _targetPivot; // follow the finger exactly while dragging
            }
        }

        private bool ScreenToGround(Vector2 screenPos, out Vector3 world)
        {
            Ray ray = cam.ScreenPointToRay(screenPos);
            if (_ground.Raycast(ray, out float enter) && enter < 5000f)
            {
                world = ray.GetPoint(enter);
                return true;
            }
            world = default;
            return false;
        }

        private static bool IsPointerOverUI(int pointerId)
        {
            var es = EventSystem.current;
            return es != null && es.IsPointerOverGameObject(pointerId);
        }

        private void ApplyTransform()
        {
            transform.SetPositionAndRotation(_pivot, Quaternion.Euler(0f, _yaw, 0f));
            if (cam == null) return;
            Quaternion rot = Quaternion.Euler(_pitch, _yaw, 0f);
            cam.transform.SetPositionAndRotation(_pivot - rot * Vector3.forward * _distance, rot);
        }
    }
}
