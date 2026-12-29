@echo off
if exist "%~dp0EtutMerkeziOtomasyonu\bin\Debug\EtutMerkeziOtomasyonu.exe" (
    start "" "%~dp0EtutMerkeziOtomasyonu\bin\Debug\EtutMerkeziOtomasyonu.exe"
) else (
    echo EtutMerkeziOtomasyonu.exe bulunamadi.
    echo Once EtutMerkeziOtomasyonu.sln dosyasini Visual Studio ile acip F5 ile calistirin.
    pause
)
