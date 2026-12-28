@echo off
set /p SPT="SPT folder (with EscapeFromTarkov.exe): "
dotnet build "%~dp0RaidMute.csproj" -c Release -p:SPTPath="%SPT%"
if errorlevel 1 goto end
copy /y "%~dp0bin\Release\net10.0\RaidMute.dll" "%SPT%\BepInEx\plugins\"
:end
pause
