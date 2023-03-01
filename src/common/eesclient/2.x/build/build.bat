cd ..\Web\build
call build.bat %*

cd ..\..\WebService\build
call build.bat %*

cd ..\..\..\..\..\product\build
call build_WebRef.bat %*

cd ..\..\EESMain\build
echo call build.bat /tv:15.0 /p:Configuration=Release /p:Platform="AnyCPU" %*
call build.bat %*

