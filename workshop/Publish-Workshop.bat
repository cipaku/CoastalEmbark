@echo off
setlocal

rem ============================================================
rem  Coastal Embark - Steam Workshop publisher
rem  Double-click this file to upload the mod.
rem
rem  If your game is installed somewhere else, edit the GAME
rem  line below to match your install folder.
rem ============================================================

set "GAME=D:\Steam\steamapps\common\Mount & Blade II Bannerlord"

if not exist "%GAME%\bin\Win64_Shipping_Client\TaleWorlds.MountAndBlade.SteamWorkshop.exe" (
    echo [ERROR] Steam Workshop uploader not found in:
    echo   %GAME%\bin\Win64_Shipping_Client
    echo.
    echo Edit the GAME line in this file to match your game
    echo install folder, then run this file again.
    pause
    exit /b 1
)

if not exist "%GAME%\Modules\CoastalEmbark\SubModule.xml" (
    echo [ERROR] The mod is not installed at:
    echo   %GAME%\Modules\CoastalEmbark
    echo.
    echo Install the mod first, then run this file again.
    pause
    exit /b 1
)

powershell -NoProfile -Command "(Get-Content -Raw -LiteralPath '%~dp0WorkshopCreate.xml').Replace('GAME_PATH','%GAME%').Replace('IMAGE_PATH','%~dp0steam_workshop_image.jpg').Replace('&','&amp;') | Set-Content -LiteralPath '%TEMP%\CoastalEmbark_WorkshopCreate.xml'"

echo Uploading Coastal Embark to the Steam Workshop...
echo (Steam must be running and signed in, Steam Cloud enabled)
echo.
"%GAME%\bin\Win64_Shipping_Client\TaleWorlds.MountAndBlade.SteamWorkshop.exe" "%TEMP%\CoastalEmbark_WorkshopCreate.xml"
echo.
echo If no errors appeared above, the upload succeeded.
echo The Workshop item page URL contains your Item ID - save it
echo for future updates (see WorkshopUpdate.xml).
pause
