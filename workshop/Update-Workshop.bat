@echo off
setlocal

rem ============================================================
rem  Coastal Embark - Steam Workshop updater
rem  Use this AFTER the first publish succeeded.
rem
rem  1. Set ITEM_ID below to your Workshop item's ID
rem     (the number in the item page URL, ?id=1234567890).
rem  2. Make sure the mod files in Modules\CoastalEmbark are
rem     the new version you want to upload.
rem  3. Double-click this file.
rem ============================================================

set "ITEM_ID=PASTE_YOUR_ITEM_ID_HERE"

set "GAME=D:\Steam\steamapps\common\Mount & Blade II Bannerlord"

if "%ITEM_ID%"=="PASTE_YOUR_ITEM_ID_HERE" (
    echo [ERROR] Open this file in Notepad and set ITEM_ID to your
    echo Workshop item's ID first (the number in the page URL).
    pause
    exit /b 1
)

if not exist "%GAME%\bin\Win64_Shipping_Client\TaleWorlds.MountAndBlade.SteamWorkshop.exe" (
    echo [ERROR] Steam Workshop uploader not found in:
    echo   %GAME%\bin\Win64_Shipping_Client
    echo Edit the GAME line in this file to match your game
    echo install folder, then run this file again.
    pause
    exit /b 1
)

powershell -NoProfile -Command "(Get-Content -Raw -LiteralPath '%~dp0WorkshopUpdate.xml').Replace('GAME_PATH','%GAME%').Replace('WORKSHOP_ITEM_ID','%ITEM_ID%').Replace('&','&amp;') | Set-Content -LiteralPath '%TEMP%\CoastalEmbark_WorkshopUpdate.xml'"

echo Updating Coastal Embark on the Steam Workshop...
echo.
"%GAME%\bin\Win64_Shipping_Client\TaleWorlds.MountAndBlade.SteamWorkshop.exe" "%TEMP%\CoastalEmbark_WorkshopUpdate.xml"
echo.
echo If no errors appeared above, the update succeeded.
pause
