# 10 — Vérifications

**Rôle** : commandes et résultats attendus. Départ :
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Identité du build

```powershell
Get-FileHash 'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll' -Algorithm SHA256
```

Hash dans [`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md).

---

## 2. Types

```powershell
python -u _fixed_types.py     # 17 types
```

Attendu : `F32`, `F32Vec2/3/4`, `F64`, `F64Vec2/3/4`, `F64Quat`, `Fixed32`,
`Fixed64`, `FixedUtil`, `NativePluginLoader`, `PluginAttr`,
`PluginFunctionAttr`, `SystemLibrary`, `NativePluginLoadException`.

---

## 3. Constantes

```powershell
python -u _audit_roadmap_types.py FixMath FixPointCS FTS
```

Attendu : `TOTAL 17 types, 0 absents de la documentation`.

---

## 4. Représentation

| Vérification | Attendu |
|---|---|
| `Fixed32.Shift` | 16 |
| `Fixed32.One` | 65536 |
| `Fixed64.Shift` | 32 |
| `Fixed64.One` | 4294967296 |
| `F32.Raw` | `int` |
| `F64.Raw` | `long` |

---

## 5. Temps de simulation

```powershell
python -u il2cpp_disasm.py 0x183AFE3F0
```

Attendu : `GameTimeConversion.FloatTimeToFixed64Time` renvoie `long`.

---

## 6. Cohérence documentaire

```powershell
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'   # broken 0
python -u _check_fences.py                                                        # odd_fences 0
```

---

## 7. Voir aussi

- [`00_sources_et_preuves.md`](00_sources_et_preuves.md)
- [`08_recettes.md`](08_recettes.md)