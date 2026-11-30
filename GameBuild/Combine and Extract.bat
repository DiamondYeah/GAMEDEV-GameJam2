@echo off
cd /d "%~dp0"
echo Combining parts...
copy /b LiarsDeception-Windows.zip.001 + LiarsDeception-Windows.zip.002 + LiarsDeception-Windows.zip.003 LiarsDeception-Windows.zip >nul
echo Extracting...
tar -xf LiarsDeception-Windows.zip
echo Done! Open the "Liar's Deception" folder and run "Liar's Deception.exe".
pause
