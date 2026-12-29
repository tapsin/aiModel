@echo off
cd /d "%~dp0"
if not exist bin mkdir bin
"%windir%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /r:System.Security.dll /target:winexe /win32icon:HatTURK.ico /out:bin\Dory.exe Dory.cs
