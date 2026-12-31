# 10 — Locale, identité et watermark

**Rôle** : documenter la sélection de locale depuis Steam, la conversion
SteamID 32/64 et le **watermark** d'identité (encodage couleur du SteamID).

Preuves : `SteamLocaleSelector.cs`, `SteamUtil.cs`, `SteamIdModel.cs`,
`GetStartupLocale` `0x183B64300`, `ToWatermarkColor` `0x183E91100`,
`ToWatermark` `0x183E91320`, `TryReadWatermark` `0x183E914D0`.

---

## 1. Locale — `SteamLocaleSelector`

```csharp
public class SteamLocaleSelector : IStartupLocaleSelector
{
    public Locale GetStartupLocale(ILocalesProvider localeProvider);
}
```

### 1.1 Algorithme prouvé (`0x183B64300`)

```text
GetStartupLocale(provider):
    if !SteamClient.IsValid:
        Log("Steam Client is not valid - will fallback to system language, and then english if that fails.")
        return null

    lang = SteamUtils.GameLanguage          // 0x180A4FD40
    if !Localization.TryGetLocaleForSteamLanguageCode(lang, out id):
        Log("Could not determine locale from steam language '" + lang +
            "' - will fallback to system language, and then english if that fails.")
        return null

    locale = provider.GetLocale(id)
    if locale == null:
        Log("Locale {0} not found - will fallback to system language, and then english if that fails.")
        return null

    Log("Determined game locale to be '{0}' based on steam game language setting of '{1}'")
    Log("Locale {0} found: {1} - set successfully")
    return locale
```

### 1.2 Chaîne de repli

```text
SteamUtils.GameLanguage
  -> TryGetLocaleForSteamLanguageCode
  -> provider.GetLocale(id)
  -> (échec) système -> anglais
```

Le repli final est géré par le système de localisation Unity (l'ordre des
`IStartupLocaleSelector`).

### 1.3 Pièges

| Piège | Réalité |
|---|---|
| `SteamUtils.Language` = `GameLanguage` | ce sont deux propriétés ; le jeu utilise `GameLanguage` |
| locale Steam = code ISO | il faut `TryGetLocaleForSteamLanguageCode` |
| pas de repli | le système puis l'anglais |

---

## 2. Identité — SteamID 32/64

```csharp
public static uint To32BitSteamId(ulong steamId64);
public static ulong To64BitSteamId(uint steamId32);
public static bool TryParse32BitSteamIdAsHex(string hex, out uint id);
public static bool TryParse64BitSteamIdAsHex(string hex, out ulong id);
```

### 2.1 Contrat

```text
To32BitSteamId(steamId64)  = (uint)(steamId64 & 0xFFFFFFFF)
To64BitSteamId(steamId32)  = steamId32 | 0x110000100000000
                           = 76561197960265728 + steamId32   (ids < 2^32)
```

Preuve : `movabs rcx, 0x110000100000000` / `or rax, rcx` (`0x183E911F2`).
`0x110000100000000` = `76561197960265728`, la base des SteamID64 individuels.

### 2.2 Usages

| Usage | SteamID |
|---|---|
| `SteamIdModel.ID` | 64 bits (`SteamId`) |
| watermark | 32 bits |
| rich presence | 64 bits |
| logs | 64 bits |

`SteamIdModel` :

```csharp
public class SteamIdModel : IObservableModel
{
    private AccountService _accountService;   // +0x10
    private SteamId _id;                      // +0x18
    public SteamId ID { get; }
    private void OnProfileDataLoaded(ProfileData profileData);
}
```

Il lit l'identité depuis le profil chargé (`ProfileData`) et notifie les
observateurs.

---

## 3. Watermark — `SteamUtil`

### 3.1 But

Le watermark encode le **SteamID 32 bits** dans une séquence de couleurs
affichée dans l'UI (bannière/portrait). Il permet de tracer une capture d'écran
jusqu'au compte Steam.

### 3.2 Palette

```csharp
public static readonly Color32[] WatermarkColorTable;   // 16 couleurs
```

16 couleurs ⇒ 4 bits par couleur (un nibble).

### 3.3 `ToWatermarkColor` — VA `0x183E91100`

```text
ToWatermarkColor(uint steamId32, int pos):
    shift = pos & 0x1F
    value = steamId32 >> shift
    index = value & 0xF
    return WatermarkColorTable[index]
```

Preuves : `and ecx,0x1f` (`0x183E9113D`), `shr ebx,cl` (`0x183E91140`),
`and eax,0xf` (`0x183E9116C`), indexation `[rcx + rax*4 + 0x20]`
(`0x183E91174`).

### 3.4 `ToWatermark` — VA `0x183E91320`

```text
ToWatermark(uint steamId32):
    result = new Color[<taille>]
    pour chaque position p (0, 4, 8, ..., 28):
        result[k] = ToWatermarkColor(steamId32, p)
    return result
```

Le désassemblage montre les décalages `0`, `8`, `0x10`, `0x18` (extraction des
octets) et l'usage de `WatermarkColorTable`. La taille exacte du tableau inclut
des couleurs de garde (début/fin) ; elle se déduit de
`TryReadWatermark`.

### 3.5 `TryReadWatermark` — VA `0x183E914D0`

```text
TryReadWatermark(Color[] watermark, out uint steamId32):
    if watermark == null: ArgumentNullException("array")
    id = 0
    pour chaque couleur c à la position p (pas de 4 bits):
        nibble = index de c dans WatermarkColorTable
        id |= nibble << (p & 0x1F)
    steamId32 = id
    return true
```

Preuves : `and ecx,0x1f; shl eax,cl; add r12d,4` (`0x183E91727`), comparaison
des couleurs via `DefaultEquals` (`0x183E9169E`), exception `"array"`
(`0x183E91796`).

### 3.6 Autres utilitaires

| Méthode | Rôle |
|---|---|
| `IsValidColor(Color32)` | couleur non nulle/valide |
| `FlipTexture(Texture2D)` | retourne verticalement une texture |
| `MakeTextureFromRGBA(Image)` | construit une `Texture2D` depuis des octets |
| `TryParse32BitSteamIdAsHex` / `TryParse64BitSteamIdAsHex` | parse hexadécimal |

### 3.7 Pièges

| Piège | Réalité |
|---|---|
| watermark = texte | c'est une séquence de couleurs |
| SteamID 64 dans le watermark | c'est le 32 bits |
| palette arbitraire | `WatermarkColorTable` (16 entrées) |
| `TryReadWatermark` accepte n'importe quelle couleur | il compare à la palette |

---

## 4. Émulation

```python
WATERMARK_COLORS = [(0,0,0,255), ...]   # 16 couleurs

def to_watermark_color(steam_id32, pos):
    return WATERMARK_COLORS[(steam_id32 >> (pos & 31)) & 0xF]

def to_watermark(steam_id32):
    return [to_watermark_color(steam_id32, p) for p in range(0, 32, 4)]

def try_read_watermark(colors):
    steam_id32 = 0
    for i, c in enumerate(colors):
        nibble = WATERMARK_COLORS.index(c)
        steam_id32 |= nibble << ((i * 4) & 31)
    return steam_id32
```

L'émulateur Steam n'a pas besoin du watermark : il est calculé côté client à
partir de `SteamClient.SteamId` (32 bits).

---

## 5. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183B64300
python -u il2cpp_disasm.py 0x183E91100 0x183E91320 0x183E914D0
```

Voir aussi : [09_amis_richpresence_et_join.md](09_amis_richpresence_et_join.md),
[`../cosmetiques/03_modele_de_donnees.md`](../cosmetiques/03_modele_de_donnees.md).