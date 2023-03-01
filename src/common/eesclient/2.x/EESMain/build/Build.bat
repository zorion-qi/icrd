rem -- 01. Build MainContainer ----------------------------------------------------

"C:\Program Files (x86)\Microsoft Visual Studio\2017\Enterprise\MSBuild\15.0\Bin\msbuild" build.sln /tv:15.0 /p:Configuration=Release /p:Platform="AnyCPU" %*

rem -- 02. Clear Publish Directory/Files --------------------------------------------

set currentpath=%cd%

cd ..\..\Web\

set eeswebpath=%cd%

rd "%eeswebpath%\Application Files" /s /q
IF EXIST "%eeswebpath%\EES.application" del "%eeswebpath%\EES.application" /f /q
IF EXIST "%eeswebpath%\setup.exe" del "%eeswebpath%\setup.exe" /f /q

cd %currentpath%

rem -- 03. Publish MainContainer --------------------------------------------------

FOR %%A IN (%*) DO (    
  IF "%%A" ==  "/t:Clean" (goto END)
)

rem %SYSTEMROOT%\Microsoft.NET\Framework\v4.0.30319\msbuild ..\src\EESMainContainer\EESMainContainer.csproj /p:Configuration=Release /t:Publish /p:PublishDir=..\..\..\Web\src\EESWeb\ %*
msbuild ..\src\EESMainContainer\EESMainContainer.csproj /tv:15.0 /p:Configuration=Release /p:Platform="AnyCPU" /t:Publish /p:PublishDir=..\..\..\Web\src\EESWeb\ %*

:END
