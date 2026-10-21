"""Petit banc d'automatisation pour Battle Aces (Windows, sans dependance).

Sous-commandes :

    python autotest.py shot  out.png            capture l'ecran
    python autotest.py click X Y                clic gauche (coordonnees ecran)
    python autotest.py rclick X Y               clic droit
    python autotest.py dclick X Y               double-clic
    python autotest.py drag X1 Y1 X2 Y2 [sec]   glisser-deposer (bouton gauche)
    python autotest.py move  X Y                deplace la souris
    python autotest.py key   F1|ESC|ENTER|...   frappe une touche
    python autotest.py keys  F1,F3              sequence (relache entre chaque)
    python autotest.py focus                    met la fenetre du jeu au premier plan
    python autotest.py wait  SECONDES           pause

Les menus du jeu sont CONTEXTUELS : une touche n'agit que dans le menu
courant. Pour quitter une partie il faut F1 (ouvre le menu) PUIS F3
(concéder) ; F3 seul ne fait rien. La touche doit etre RELACHEE avant la
suivante (d'ou la pause de 0,6 s de `keys`).

Pourquoi pas du pyautogui : rien a installer, tout passe par user32 (SendInput).

Attention : le jeu est en plein ecran 2560x1440 sur ce poste ; les coordonnees
sont celles de l'ecran, pas de la fenetre.
"""
import ctypes
import ctypes.wintypes as wt
import os
import subprocess
import sys
import time

user32 = ctypes.WinDLL("user32", use_last_error=True)
gdi32 = ctypes.WinDLL("gdi32", use_last_error=True)
user32.SetProcessDPIAware()

MOUSEEVENTF_LEFTDOWN = 0x0002
MOUSEEVENTF_LEFTUP = 0x0004
MOUSEEVENTF_RIGHTDOWN = 0x0008
MOUSEEVENTF_RIGHTUP = 0x0010
MOUSEEVENTF_MOVE = 0x0001
KEYEVENTF_KEYUP = 0x0002
KEYEVENTF_SCANCODE = 0x0008
USER32_MAPVK = getattr(user32, "MapVirtualKeyW", None)
INPUT_MOUSE = 0
INPUT_KEYBOARD = 1


class MOUSEINPUT(ctypes.Structure):
    _fields_ = [("dx", wt.LONG), ("dy", wt.LONG), ("mouseData", wt.DWORD),
                ("dwFlags", wt.DWORD), ("time", wt.DWORD),
                ("dwExtraInfo", ctypes.c_void_p)]


class KEYBDINPUT(ctypes.Structure):
    _fields_ = [("wVk", wt.WORD), ("wScan", wt.WORD), ("dwFlags", wt.DWORD),
                ("time", wt.DWORD), ("dwExtraInfo", ctypes.c_void_p)]


class INPUT(ctypes.Structure):
    class _U(ctypes.Union):
        _fields_ = [("mi", MOUSEINPUT), ("ki", KEYBDINPUT)]
    _anonymous_ = ("u",)
    _fields_ = [("type", wt.DWORD), ("u", _U)]


def _send(*inputs):
    n = len(inputs)
    arr = (INPUT * n)(*inputs)
    user32.SendInput(n, ctypes.byref(arr), ctypes.sizeof(INPUT))


def _mouse(flags):
    i = INPUT()
    i.type = INPUT_MOUSE
    i.mi = MOUSEINPUT(0, 0, 0, flags, 0, None)
    return i


def _kbd(vk, up, scan=False):
    i = INPUT()
    i.type = INPUT_KEYBOARD
    flags = KEYEVENTF_KEYUP if up else 0
    code = vk
    if scan and USER32_MAPVK:
        code = USER32_MAPVK(vk, 0)
        flags |= KEYEVENTF_SCANCODE
    i.ki = KEYBDINPUT(code, 0, flags, 0, None)
    return i


def move(x, y):
    user32.SetCursorPos(int(x), int(y))
    time.sleep(0.05)


def click(x, y, button="left"):
    move(x, y)
    down = MOUSEEVENTF_LEFTDOWN if button == "left" else MOUSEEVENTF_RIGHTDOWN
    up = MOUSEEVENTF_LEFTUP if button == "left" else MOUSEEVENTF_RIGHTUP
    _send(_mouse(down))
    time.sleep(0.08)
    _send(_mouse(up))
    time.sleep(0.25)


def drag(x1, y1, x2, y2, duration=0.6, steps=24):
    """Glisser-deposer au bouton gauche, avec mouvements intermediaires.

    Unity ignore un simple saut de curseur entre down et up : il faut
    plusieurs evenements de mouvement pour que le drag soit reconnu.
    """
    x1, y1, x2, y2 = int(x1), int(y1), int(x2), int(y2)
    move(x1, y1)
    _send(_mouse(MOUSEEVENTF_LEFTDOWN))
    time.sleep(0.15)
    for i in range(1, steps + 1):
        t = i / steps
        user32.SetCursorPos(int(x1 + (x2 - x1) * t), int(y1 + (y2 - y1) * t))
        time.sleep(duration / steps)
    time.sleep(0.2)
    _send(_mouse(MOUSEEVENTF_LEFTUP))
    time.sleep(0.4)


VK = {
    "ESC": 0x1B, "ENTER": 0x0D, "SPACE": 0x20, "TAB": 0x09,
    "F1": 0x70, "F2": 0x71, "F3": 0x72, "F4": 0x73,
}


def key(name, hold=0.12, pause=0.15, scan=True):
    vk = VK.get(name.upper())
    if vk is None:
        vk = ord(name.upper())
    _send(_kbd(vk, False, scan))    # appui (scan code par defaut : Unity
    time.sleep(hold)                #  ignore parfois les VK virtuels)
    _send(_kbd(vk, True, scan))     # relachement (obligatoire avant la suivante)
    time.sleep(pause)


def keys(seq, hold=0.12, pause=0.6, scan=True):
    """Sequence de touches, chacune pressee puis relachee.

    Les menus sont contextuels : F1,F3 = ouvrir le menu de partie puis
    conceder. La pause laisse au jeu le temps de changer de menu.
    """
    for name in seq:
        key(name, hold=hold, pause=pause, scan=scan)


def game_hwnd():
    hwnds = []
    @ctypes.WINFUNCTYPE(wt.BOOL, wt.HWND, wt.LPARAM)
    def cb(hwnd, _):
        pid = wt.DWORD()
        user32.GetWindowThreadProcessId(hwnd, ctypes.byref(pid))
        try:
            import psutil  # noqa
        except ImportError:
            pass
        title = ctypes.create_unicode_buffer(512)
        user32.GetWindowTextW(hwnd, title, 512)
        if title.value == "Battle Aces":
            hwnds.append(hwnd)
        return True
    user32.EnumWindows(cb, 0)
    return hwnds[0] if hwnds else None


def focus():
    h = game_hwnd()
    if not h:
        print("fenetre 'Battle Aces' introuvable")
        return 1
    user32.ShowWindow(h, 9)          # SW_RESTORE
    user32.SetForegroundWindow(h)
    time.sleep(0.4)
    print("focus ok", h)
    return 0


def shot(path, scale=0.5, all_screens=False):
    try:
        from PIL import ImageGrab
        img = ImageGrab.grab(all_screens=all_screens)
        if scale != 1.0:
            img = img.resize((int(img.width * scale), int(img.height * scale)))
        img.save(path)
        print(path, img.width, "x", img.height, os.path.getsize(path), "octets")
        return 0
    except Exception as exc:          # PIL absent : repli GDI (BMP brut)
        print("PIL indisponible, repli GDI :", exc)
    hwnd = game_hwnd()
    if hwnd:
        rect = wt.RECT()
        user32.GetClientRect(hwnd, ctypes.byref(rect))
        w, h = rect.right, rect.bottom
        pt = wt.POINT(0, 0)
        user32.ClientToScreen(hwnd, ctypes.byref(pt))
        ox, oy = pt.x, pt.y
    else:
        rect = wt.RECT()
        user32.GetWindowRect(user32.GetDesktopWindow(), ctypes.byref(rect))
        w, h = rect.right, rect.bottom
        ox = oy = 0
    hdc = user32.GetDC(0)
    mdc = gdi32.CreateCompatibleDC(hdc)
    bmp = gdi32.CreateCompatibleBitmap(hdc, w, h)
    gdi32.SelectObject(mdc, bmp)
    gdi32.BitBlt(mdc, 0, 0, w, h, hdc, ox, oy, 0x00CC0020)
    gdi32.SelectObject(mdc, bmp)

    class BITMAPINFOHEADER(ctypes.Structure):
        _fields_ = [("biSize", wt.DWORD), ("biWidth", wt.LONG),
                    ("biHeight", wt.LONG), ("biPlanes", wt.WORD),
                    ("biBitCount", wt.WORD), ("biCompression", wt.DWORD),
                    ("biSizeImage", wt.DWORD), ("biXPelsPerMeter", wt.LONG),
                    ("biYPelsPerMeter", wt.LONG), ("biClrUsed", wt.DWORD),
                    ("biClrImportant", wt.DWORD)]

    class BITMAPINFO(ctypes.Structure):
        _fields_ = [("bmiHeader", BITMAPINFOHEADER), ("bmiColors", wt.DWORD * 3)]

    bi = BITMAPINFO()
    bi.bmiHeader.biSize = ctypes.sizeof(BITMAPINFOHEADER)
    bi.bmiHeader.biWidth = w
    bi.bmiHeader.biHeight = -h
    bi.bmiHeader.biPlanes = 1
    bi.bmiHeader.biBitCount = 32
    bi.bmiHeader.biCompression = 0
    buf = ctypes.create_string_buffer(w * h * 4)
    gdi32.GetDIBits(mdc, bmp, 0, h, buf, ctypes.byref(bi), 0)
    gdi32.DeleteObject(bmp)
    gdi32.DeleteDC(mdc)
    user32.ReleaseDC(0, hdc)

    # BMP 32 bits, sans compression (lisible par le tool `read`)
    header = b"BM" + (54 + len(buf)).to_bytes(4, "little") + b"\0\0\0\0" + \
             (54).to_bytes(4, "little") + (40).to_bytes(4, "little") + \
             w.to_bytes(4, "little") + h.to_bytes(4, "little", signed=True) + \
             (1).to_bytes(2, "little") + (32).to_bytes(2, "little") + \
             (0).to_bytes(4, "little") + (len(buf)).to_bytes(4, "little") + \
             (2835).to_bytes(4, "little") * 2 + (0).to_bytes(4, "little") * 2
    with open(path, "wb") as f:
        f.write(header)
        f.write(buf.raw)
    print(path, w, "x", h, os.path.getsize(path), "octets")
    return 0


def main():
    if len(sys.argv) < 2:
        print(__doc__)
        return 2
    cmd = sys.argv[1]
    if cmd == "shot":
        sc = float(sys.argv[3]) if len(sys.argv) > 3 else 0.5
        return shot(sys.argv[2], sc)
    if cmd == "click":
        click(int(sys.argv[2]), int(sys.argv[3]))
        return 0
    if cmd == "rclick":
        click(int(sys.argv[2]), int(sys.argv[3]), button="right")
        return 0
    if cmd == "dclick":
        click(int(sys.argv[2]), int(sys.argv[3]))
        return 0
    if cmd == "drag":
        dur = float(sys.argv[6]) if len(sys.argv) > 6 else 0.6
        drag(int(sys.argv[2]), int(sys.argv[3]), int(sys.argv[4]), int(sys.argv[5]), dur)
        return 0
    if cmd == "move":
        move(int(sys.argv[2]), int(sys.argv[3]))
        return 0
    if cmd == "key":
        key(sys.argv[2])
        return 0
    if cmd == "keys":
        seq = [s.strip() for s in sys.argv[2].split(",") if s.strip()]
        hold = float(sys.argv[3]) if len(sys.argv) > 3 else 0.08
        pause = float(sys.argv[4]) if len(sys.argv) > 4 else 0.6
        keys(seq, hold=hold, pause=pause)
        return 0
    if cmd == "focus":
        return focus()
    if cmd == "wait":
        time.sleep(float(sys.argv[2]))
        return 0
    print(__doc__)
    return 2


if __name__ == "__main__":
    sys.exit(main())
