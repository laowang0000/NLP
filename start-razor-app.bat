@echo off
setlocal
set "ROOT=%~dp0"
set "PROJECT=%ROOT%src\TnlBrandSentiment.Web\TnlBrandSentiment.Web.csproj"
set "URL=http://127.0.0.1:5077"
set "HAS_SDK="

for /f "delims=" %%S in ('dotnet --list-sdks 2^>nul') do set "HAS_SDK=1"
if defined HAS_SDK (
  dotnet run --project "%PROJECT%" --urls "%URL%"
  exit /b %ERRORLEVEL%
)

if exist "%TEMP%\codex-dotnet-sdk\dotnet.exe" (
  "%TEMP%\codex-dotnet-sdk\dotnet.exe" run --project "%PROJECT%" --urls "%URL%"
  exit /b %ERRORLEVEL%
)

if exist "%ROOT%src\TnlBrandSentiment.Web\bin\Debug\net9.0\TnlBrandSentiment.Web.dll" (
  pushd "%ROOT%src\TnlBrandSentiment.Web"
  dotnet ".\bin\Debug\net9.0\TnlBrandSentiment.Web.dll" --urls "%URL%"
  set "RESULT=%ERRORLEVEL%"
  popd
  exit /b %RESULT%
)

echo .NET 9 SDK is required to build this Razor project.
exit /b 1
