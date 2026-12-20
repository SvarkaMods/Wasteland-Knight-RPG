import os
import socket
import ctypes
import threading

ROOT_DIR = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SOUNDS_DIR = os.path.join(ROOT_DIR, "Assets", "Sounds")
os.makedirs(SOUNDS_DIR, exist_ok=True)

winmm = ctypes.windll.winmm
_play_counter = 0

def play_sound_file(sound_name):
    global _play_counter
    filepath = None
    for ext in (".wav", ".mp3", ".ogg"):
        candidate = os.path.join(SOUNDS_DIR, sound_name + ext)
        if os.path.exists(candidate):
            filepath = candidate
            break

    if not filepath:
        return

    _play_counter += 1
    alias = f"snd_{_play_counter}"
    # Используем встроенный Windows MCI для поддержки WAV и MP3 одновременно
    winmm.mciSendStringW(f'open "{filepath}" alias {alias}', None, 0, None)
    winmm.mciSendStringW(f'play {alias}', None, 0, None)

def run_sound_server():
    sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
    sock.bind(("127.0.0.1", 45123))
    print(f"Звуковой сервер Python запущен. Папка звуков: {SOUNDS_DIR}")

    while True:
        data, _ = sock.recvfrom(1024)
        cmd = data.decode("utf-8", errors="ignore").strip()
        if cmd == "EXIT":
            break
        if cmd:
            threading.Thread(target=play_sound_file, args=(cmd,), daemon=True).start()

if __name__ == "__main__":
    run_sound_server()
