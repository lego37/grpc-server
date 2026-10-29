"""Petit banc d'automatisation pour Battle Aces (Windows, sans dependance).

Sous-commandes (coordonnees ECRAN, en pixels physiques) :

    python autotest.py shot  out.png [echelle]  capture l'ecran (0.5 par defaut)
    python autotest.py info                     fenetre, rect client, premier plan
    python autotest.py click X Y                clic gauche
    python autotest.py rclick X Y               clic droit
    python autotest.py dclick X Y               double-clic (deux clics rapides)
    python autotest.py drag X1 Y1 X2 Y2 [sec]   glisser-deposer (bouton gauche)
    python autotest.py move  X Y                deplace la souris
    python autotest.py key   F1 [post]          frappe une touche
    python autotest.py keys  F1,F3 [post]       sequence (relache entre chaque)
    python autotest.py type  TEXTE              saisit du texte dans la fenetre active
    python autotest.py clicktype X Y TEXTE      clic puis saisie, sans perdre le focus
    python autotest.py focus                    met la fenetre du jeu au premier plan
    python autotest.py wait  SECONDES           pause

`game_hwnd` reconnait le client retail ("Battle Aces") ET le client LAN
("Battle Aces LAN Test"). Si plusieurs fenetres correspondent (deux clients
LAN cote a cote), c'est celle qui a deja le premier plan qui est utilisee :
`key`/`keys` ne volent donc pas le focus a l'autre client. `clicktype`
enchaine clic et saisie dans le MEME processus, car le shell/OpenCode reprend
le premier plan entre deux commandes.

Quand le retail et le client Unity 6 sont ouverts en meme temps, les deux
fenetres s'appellent "Battle Aces". Definir `AUTOTEST_PID=<pid>` pour ne
piloter que le processus voulu (le PID est affiche par `info`).

Variantes RELATIVES a la fenetre du jeu (fractions 0..1 du client) :

    python autotest.py wclick 0.86 0.90         clic a 86 % / 90 % de la zone
    python autotest.py wmove  0.5  0.5          deplace la souris
    python autotest.py wdrag  0.3 0.5 0.7 0.5   glisser-deposer
    python autotest.py wdclick 0.5 0.5          double-clic
    python autotest.py wcrop out.png 0.02 0.87 0.09 0.97 4
                                                zoom d'une zone (fractions)

Signature exacte de `wcrop` :
`wcrop out.png fx1 fy1 fx2 fy2 [zoom]` — les quatre fractions sont les coins
haut-gauche et bas-droit de la zone (x/1920, y/1080), `zoom` vaut 4 par defaut.

`wcrop` sert a MESURER un bouton : on donne la zone lue sur une capture en
fractions (x/1920, y/1080), le script recadre l'ecran reel et agrandit. On lit
ensuite le centre du bouton dans l'image zoomee, et on le passe a `wclick`
avec les memes fractions. Ne JAMAIS reutiliser les coordonnees d'un autre
ecran : deux ecrans peuvent placer le meme bouton a 70 px d'ecart (mesure du
24/10 : "COMMENCER L'ENTRAINEMENT" a y=962 sur l'ecran d'intro du tuto 1 et
y=889 sur celui du tuto 2).

`key`/`keys` mettent la fenetre au premier plan AVANT d'envoyer les touches
(SendInput n'agit que sur la fenetre active). Si le jeu ignore malgre tout
SendInput (plein ecran fenetre, peripheriques Raw Input), ajouter `post` :
la touche est alors postee directement a la fenetre (WM_KEYDOWN/WM_KEYUP),
ce qui contourne la file d'entree globale.

Les menus du jeu sont CONTEXTUELS : une touche n'agit que dans le menu
courant. Pour quitter une partie il faut F1 (ouvre le menu) PUIS F3
(conceder) ; F3 seul ne fait rien. La touche doit etre RELACHEE avant la
suivante (d'ou la pause de 0,6 s de `keys`).

Pourquoi pas du pyautogui : rien a installer, tout passe par user32 (SendInput).

ATTENTION aux coordonnees : `shot` reduit l'image par defaut (0.5), donc un
pixel de la capture vaut 1/0.5 = 2 pixels ecran. Les clics attendent des
coordonnees ECRAN : multiplier les coordonnees lues sur une capture 0.5 par 2.
`info` affiche la taille reelle ; `wclick` evite tout calcul (fractions).
"""
import ctypes
import ctypes.wintypes as wt
import os
import sys
import time

user32 = ctypes.WinDLL("user32", use_last_error=True)
gdi32 = ctypes.WinDLL("gdi32", use_last_error=True)
kernel32 = ctypes.WinDLL("kernel32", use_last_error=True)
user32.SetProcessDPIAware()

MOUSEEVENTF_LEFTDOWN = 0x0002
MOUSEEVENTF_LEFTUP = 0x0004
MOUSEEVENTF_RIGHTDOWN = 0x0008
MOUSEEVENTF_RIGHTUP = 0x0010
MOUSEEVENTF_MOVE = 0x0001
KEYEVENTF_KEYUP = 0x0002
KEYEVENTF_UNICODE = 0x0004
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


def _kbd_unicode(code, up=False):
    """Evenement clavier Unicode : c'est ce que Unity lit dans un TextField
    (WM_CHAR). Les scan codes virtuels n'y produisent aucun caractere."""
    flags = KEYEVENTF_UNICODE | (KEYEVENTF_KEYUP if up else 0)
    i = INPUT()
    i.type = INPUT_KEYBOARD
    i.ki = KEYBDINPUT(0, code, flags, 0, None)
    return i


def move(x, y):
    user32.SetCursorPos(int(x), int(y))
    time.sleep(0.05)


def click(x, y, button="left", clicks=1, interval=0.09):
    """Clic (ou double-clic) a des coordonnees ECRAN.

    Un vrai double-clic doit envoyer deux paires down/up en moins de
    GetDoubleClickTime() (500 ms par defaut). L'ancien `dclick` faisait un
    seul clic : Unity ne voyait jamais le double-clic (utile pour equiper un
    cosmétique, ouvrir un deck...).
    """
    ensure_focus()                  # le shell/OpenCode reprend le premier plan entre deux commandes
    move(x, y)
    down = MOUSEEVENTF_LEFTDOWN if button == "left" else MOUSEEVENTF_RIGHTDOWN
    up = MOUSEEVENTF_LEFTUP if button == "left" else MOUSEEVENTF_RIGHTUP
    for i in range(max(1, int(clicks))):
        _send(_mouse(down))
        time.sleep(0.04)
        _send(_mouse(up))
        if i + 1 < clicks:
            time.sleep(interval)
    time.sleep(0.25)


def dclick(x, y, button="left"):
    click(x, y, button=button, clicks=2, interval=0.09)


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
    "BACKSPACE": 0x08, "DELETE": 0x2E, "INSERT": 0x2D,
    "UP": 0x26, "DOWN": 0x28, "LEFT": 0x25, "RIGHT": 0x27,
    "F1": 0x70, "F2": 0x71, "F3": 0x72, "F4": 0x73,
    "F5": 0x74, "F6": 0x75, "F7": 0x76, "F8": 0x77,
}
WM_KEYDOWN = 0x0100
WM_KEYUP = 0x0101


def _vk(name):
    v = VK.get(name.upper())
    if v is None:
        if len(name) != 1:
            raise SystemExit("touche inconnue : %r" % name)
        v = ord(name.upper())
    return v


def key(name, hold=0.12, pause=0.15, scan=True, post=False):
    vk = _vk(name)
    if post:
        postkey(name, hold=hold, pause=pause)
        return
    ensure_focus()                  # SendInput n'agit que sur la fenetre active
    _send(_kbd(vk, False, scan))    # appui (scan code par defaut : Unity
    time.sleep(hold)                #  ignore parfois les VK virtuels)
    _send(_kbd(vk, True, scan))     # relachement (obligatoire avant la suivante)
    time.sleep(pause)


def keys(seq, hold=0.12, pause=0.6, scan=True, post=False):
    """Sequence de touches, chacune pressee puis relachee.

    Les menus sont contextuels : F1,F3 = ouvrir le menu de partie puis
    conceder. La pause laisse au jeu le temps de changer de menu.
    """
    for name in seq:
        key(name, hold=hold, pause=pause, scan=scan, post=post)


def type_text(text, hold=0.03, pause=0.03):
    """Saisit `text` dans la fenetre ACTIVE, sans toucher au focus.

    Passe par des evenements Unicode (WM_CHAR) : Unity remplit bien les
    champs IMGUI, alors que les scan codes n'y ecrivent rien. Limite aux
    caracteres BMP (lettres, chiffres, espaces), ce qui suffit aux champs du
    banc LAN. Pour saisir dans l'un des deux clients LAN, utiliser
    `clicktype` (clic + saisie dans le meme processus) : le shell/OpenCode
    reprend sinon le premier plan entre deux commandes et les touches
    partent dans l'autre fenetre.
    """
    for ch in text:
        code = ord(ch)
        _send(_kbd_unicode(code, False))
        time.sleep(hold)
        _send(_kbd_unicode(code, True))
        time.sleep(pause)


def postkey(name, to_hwnd=None, hold=0.12, pause=0.15):
    """Poste WM_KEYDOWN/WM_KEYUP directement a la fenetre du jeu.

    Contourne SendInput et la fenetre active : utile quand le jeu est en
    plein ecran fenetre et que le clavier global semble ignore. Unity lit
    quand meme le message (scan code dans les bits 16-23 de lParam).
    """
    h = to_hwnd or game_hwnd()
    if not h:
        print("fenetre 'Battle Aces' / 'Battle Aces LAN Test' introuvable")
        return 1
    vk = _vk(name)
    scan = USER32_MAPVK(vk, 0) if USER32_MAPVK else 0
    down = 1 | (scan << 16)
    up = down | (1 << 30) | (1 << 31)
    user32.PostMessageW(h, WM_KEYDOWN, vk, down)
    time.sleep(hold)
    user32.PostMessageW(h, WM_KEYUP, vk, up)
    time.sleep(pause)
    return 0


def _window_title(hwnd):
    title = ctypes.create_unicode_buffer(512)
    user32.GetWindowTextW(hwnd, title, 512)
    return title.value


def _window_pid(hwnd):
    pid = wt.DWORD()
    user32.GetWindowThreadProcessId(hwnd, ctypes.byref(pid))
    return pid.value


# Titres exacts des deux clients (retail et banc LAN). Surcharge possible par
# AUTOTEST_TITLE quand une autre variante de fenetre doit etre pilotee.
GAME_TITLES = ("Battle Aces", "Battle Aces LAN Test")


def _game_hwnds():
    override = os.environ.get("AUTOTEST_TITLE")
    titles = (override,) if override else GAME_TITLES
    # Deux clients retail/Unity 6 peuvent porter le meme titre. AUTOTEST_PID
    # limite la recherche au processus voulu, sans toucher au code appelant.
    wanted_pid = os.environ.get("AUTOTEST_PID")
    try:
        wanted_pid = int(wanted_pid) if wanted_pid else 0
    except ValueError:
        wanted_pid = 0
    hwnds = []
    @ctypes.WINFUNCTYPE(wt.BOOL, wt.HWND, wt.LPARAM)
    def cb(hwnd, _):
        if _window_title(hwnd) in titles:
            if wanted_pid and _window_pid(hwnd) != wanted_pid:
                return True
            hwnds.append(hwnd)
        return True
    user32.EnumWindows(cb, 0)
    return hwnds


def game_hwnd():
    """HWND du client retail ou du client LAN, en preferant le premier plan.

    Deux clients LAN portent le meme titre. Preferer la fenetre deja active
    evite que `key`/`keys` ramenent le focus sur l'autre client juste avant
    une saisie (le shell/OpenCode reprend le premier plan entre deux
    commandes, d'ou la commande `clicktype`).
    """
    hwnds = _game_hwnds()
    if not hwnds:
        return None
    fg = user32.GetForegroundWindow()
    if fg in hwnds:
        return fg
    return hwnds[0]


def client_rect(hwnd=None):
    """(x, y, largeur, hauteur) du client de la fenetre, en pixels ecran."""
    h = hwnd or game_hwnd()
    if not h:
        return None
    rc = wt.RECT()
    user32.GetClientRect(h, ctypes.byref(rc))
    pt = wt.POINT(0, 0)
    user32.ClientToScreen(h, ctypes.byref(pt))
    return pt.x, pt.y, rc.right, rc.bottom


def win_point(fx, fy):
    """Convertit une fraction (0..1) du client en coordonnees ecran."""
    r = client_rect()
    if not r:
        raise SystemExit("fenetre 'Battle Aces' / 'Battle Aces LAN Test' introuvable")
    x, y, w, h = r
    return int(x + w * float(fx)), int(y + h * float(fy))


def force_foreground(hwnd):
    """Met `hwnd` au premier plan, meme si un autre process a le focus.

    SetForegroundWindow est refuse quand l'appelant n'est pas au premier
    plan ; AttachThreadInput au thread du premier plan leve cette limite.
    """
    if user32.GetForegroundWindow() == hwnd:
        return True
    fg = user32.GetForegroundWindow()
    cur = kernel32.GetCurrentThreadId()
    fg_tid = user32.GetWindowThreadProcessId(fg, None) if fg else 0
    attached = False
    if fg_tid and fg_tid != cur:
        attached = bool(user32.AttachThreadInput(cur, fg_tid, True))
    user32.ShowWindow(hwnd, 9)          # SW_RESTORE
    user32.BringWindowToTop(hwnd)
    user32.SetForegroundWindow(hwnd)
    if attached:
        user32.AttachThreadInput(cur, fg_tid, False)
    time.sleep(0.3)
    if user32.GetForegroundWindow() == hwnd:
        return True
    # Dernier recours classique : simuler ALT pour debloquer le foreground.
    _send(_kbd(0x12, False))
    _send(_kbd(0x12, True))
    user32.SetForegroundWindow(hwnd)
    time.sleep(0.3)
    return user32.GetForegroundWindow() == hwnd


def ensure_focus(verbose=False):
    h = game_hwnd()
    if not h:
        print("fenetre 'Battle Aces' / 'Battle Aces LAN Test' introuvable")
        return None
    if not force_foreground(h) and verbose:
        print("impossible de donner le focus a la fenetre", h)
    return h


def focus():
    h = ensure_focus(verbose=True)
    if not h:
        return 1
    print("focus ok", h)
    return 0


def info():
    h = game_hwnd()
    fg = user32.GetForegroundWindow()
    title = ctypes.create_unicode_buffer(512)
    user32.GetWindowTextW(fg, title, 512) if fg else None
    print("premier plan : hwnd=%s titre=%r" % (fg, title.value))
    if not h:
        print("fenetre 'Battle Aces' / 'Battle Aces LAN Test' introuvable")
        return 1
    print("jeu          : hwnd=%s pid=%d" % (h, _window_pid(h)))
    matches = _game_hwnds()
    print("fenetres     : %d (AUTOTEST_PID=%r)" %
          (len(matches), os.environ.get("AUTOTEST_PID")))
    for m in matches:
        mw = wt.RECT()
        user32.GetWindowRect(m, ctypes.byref(mw))
        print("  hwnd=%s pid=%d titre=%r x=%d y=%d %dx%d" %
              (m, _window_pid(m), _window_title(m), mw.left, mw.top,
               mw.right - mw.left, mw.bottom - mw.top))
    wr = wt.RECT()
    user32.GetWindowRect(h, ctypes.byref(wr))
    print("fenetre      : x=%d y=%d %dx%d" %
          (wr.left, wr.top, wr.right - wr.left, wr.bottom - wr.top))
    r = client_rect(h)
    print("client       : x=%d y=%d %dx%d (origine ecran, taille)" % r)
    try:
        print("dpi          : %d" % user32.GetDpiForWindow(h))
    except AttributeError:
        pass
    print("rappel       : shot reduit de moitie par defaut -> x2 pour cliquer")
    return 0


def wcrop(path, fx1, fy1, fx2, fy2, zoom=4.0):
    """Recadre une zone du client (fractions 0..1) et l'agrandit.

    Sert uniquement a MESURER : le rectangle est lu sur une capture reduite
    (1920x1080 pour un client 3840x2160), exprime en fractions, puis applique
    a l'ecran reel. Le fichier de sortie est agrandi `zoom` fois.
    """
    try:
        from PIL import ImageGrab
    except Exception as exc:
        print("PIL indisponible (pip install pillow) :", exc)
        return 1
    r = client_rect()
    if not r:
        print("fenetre 'Battle Aces' / 'Battle Aces LAN Test' introuvable")
        return 1
    ox, oy, w, h = r
    fx1, fy1 = float(fx1), float(fy1)
    fx2, fy2 = float(fx2), float(fy2)
    aria_ok = 0.0 <= min(fx1, fx2) and max(fx1, fx2) <= 1.0 \
        and 0.0 <= min(fy1, fy2) and max(fy1, fy2) <= 1.0
    if not aria_ok:
        print("fractions attendues entre 0 et 1 : %s %s %s %s"
              % (fx1, fy1, fx2, fy2))
        return 2
    x1 = int(ox + w * fx1)
    y1 = int(oy + h * fy1)
    x2 = int(ox + w * fx2)
    y2 = int(oy + h * fy2)
    img = ImageGrab.grab().crop((x1, y1, x2, y2))
    if zoom != 1.0:
        img = img.resize((int(img.width * zoom), int(img.height * zoom)))
    img.save(path)
    print("%s  ecran=(%d,%d)-(%d,%d)  zoom=%.1f  -> %dx%d"
          % (path, x1, y1, x2, y2, zoom, img.width, img.height))
    print("centre de la zone en fractions : %.4f %.4f"
          % ((fx1 + fx2) / 2, (fy1 + fy2) / 2))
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
    if cmd == "info":
        return info()
    if cmd == "click":
        click(int(sys.argv[2]), int(sys.argv[3]))
        return 0
    if cmd == "rclick":
        click(int(sys.argv[2]), int(sys.argv[3]), button="right")
        return 0
    if cmd == "dclick":
        dclick(int(sys.argv[2]), int(sys.argv[3]))
        return 0
    if cmd == "wclick":
        click(*win_point(sys.argv[2], sys.argv[3]))
        return 0
    if cmd == "wrclick":
        click(*win_point(sys.argv[2], sys.argv[3]), button="right")
        return 0
    if cmd == "wdclick":
        dclick(*win_point(sys.argv[2], sys.argv[3]))
        return 0
    if cmd == "wmove":
        move(*win_point(sys.argv[2], sys.argv[3]))
        return 0
    if cmd == "wcrop":
        zoom = float(sys.argv[7]) if len(sys.argv) > 7 else 4.0
        return wcrop(sys.argv[2], sys.argv[3], sys.argv[4], sys.argv[5],
                     sys.argv[6], zoom)
    if cmd == "wdrag":
        x1, y1 = win_point(sys.argv[2], sys.argv[3])
        x2, y2 = win_point(sys.argv[4], sys.argv[5])
        dur = float(sys.argv[6]) if len(sys.argv) > 6 else 0.6
        drag(x1, y1, x2, y2, dur)
        return 0
    if cmd == "drag":
        dur = float(sys.argv[6]) if len(sys.argv) > 6 else 0.6
        drag(int(sys.argv[2]), int(sys.argv[3]), int(sys.argv[4]), int(sys.argv[5]), dur)
        return 0
    if cmd == "move":
        move(int(sys.argv[2]), int(sys.argv[3]))
        return 0
    if cmd == "key":
        key(sys.argv[2], post=("post" in sys.argv[3:]))
        return 0
    if cmd == "keys":
        seq = [s.strip() for s in sys.argv[2].split(",") if s.strip()]
        rest = sys.argv[3:]
        post = "post" in rest
        nums = [a for a in rest if a != "post"]
        hold = float(nums[0]) if len(nums) > 0 else 0.08
        pause = float(nums[1]) if len(nums) > 1 else 0.6
        keys(seq, hold=hold, pause=pause, post=post)
        return 0
    if cmd == "type":
        type_text(sys.argv[2])
        return 0
    if cmd == "clicktype":
        click(int(sys.argv[2]), int(sys.argv[3]))
        type_text(sys.argv[4])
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
