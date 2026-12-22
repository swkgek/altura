@echo off
cd /d "%~dp0"
title Altura Website (local)
echo ============================================================
echo    Altura Risk ^& Compliance - local website
echo ============================================================
echo.
echo    Starting the website... your browser should open.
echo    If it doesn't, go to:  http://localhost:5109
echo    Keep this window open; press Ctrl+C to stop.
echo ============================================================
echo.
dotnet watch --project src/Altura.Web
echo.
echo The website has stopped.
pause
