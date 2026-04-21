@echo off
setlocal

REM Path to your embedded Python
set PYTHON=C:\Users\Hendrik\Documents\Operations Portal\OperationsPortal\OperationsPortal\PythonEmbed\python.exe

REM Target site-packages folder inside embedded Python
set TARGET=C:\Users\Hendrik\Documents\Operations Portal\OperationsPortal\OperationsPortal\PythonEmbed\Lib\site-packages

echo Installing PyDocX into embedded Python...
"%PYTHON%" -m pip install pydocx --target="%TARGET%"

echo Installing xhtml2pdf into embedded Python...
"%PYTHON%" -m pip install xhtml2pdf --target="%TARGET%"

echo.
echo ============================================
echo   PyDocX + xhtml2pdf installed successfully
echo   Packages are now inside your embedded env
echo ============================================

pause
endlocal
