@echo off
REM ============================================================
REM  One-click backup: saves all changes to Git and uploads them
REM  to GitHub. Double-click this file to run it.
REM ============================================================
cd /d "%~dp0.."
echo Saving your work...
git add -A
git commit -m "Manual backup %date% %time%"
echo.
echo Uploading to GitHub...
git push
if errorlevel 1 (
    echo.
    echo *** UPLOAD FAILED. Your work is still saved on this laptop. ***
    echo Check your internet connection and try again, or ask Claude for help.
) else (
    echo.
    echo Backup complete.
)
echo.
pause
