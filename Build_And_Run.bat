@echo off
chcp 65001 > nul
cd /d "%~dp0"
set DOTNET_PATH="C:\Program Files\dotnet\dotnet.exe"

:: Закрываем старые копии игры и звукового сервера, если они висят в фоне
taskkill /F /IM WastelandKnight.exe > nul 2>&1
taskkill /F /IM pythonw.exe > nul 2>&1

:: Создаём папку для звуков, если её ещё нет
if not exist "Assets\Sounds" mkdir "Assets\Sounds"

echo [1/4] Проверка и генерация новых спрайтов через Python...
python "Tools\generate_sprites.py"
if %errorlevel% neq 0 (
    echo Ошибка в generate_sprites.py!
    pause
    exit /b 1
)

echo [2/4] Генерация карты пустоши через Python...
python "Tools\generate_world.py"
if %errorlevel% neq 0 (
    echo Ошибка в generate_world.py!
    pause
    exit /b 1
)

echo [3/4] Запуск звукового движка Python в фоне...
start /B "" pythonw "Tools\sound_player.py"

echo [4/4] Сборка и запуск WastelandKnightRPG (.NET 10)...
%DOTNET_PATH% build "WastelandKnight.csproj" -c Release
if %errorlevel% equ 0 (
    start "" /D "bin\Release\net10.0" "bin\Release\net10.0\WastelandKnight.exe"
) else (
    echo Ошибка сборки C#! Проверь код.
    pause
)
