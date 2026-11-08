# 04 — Recettes reproductibles

**Rôle** : commandes et procédures exactes. Départ :
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Inventorier et extraire

```powershell
python -u _replay_types.py                       # 3 types -> _replay_types.txt
python -u il2cpp_disasm.py 0x183DE1290 0x183B76E60 > _dis_replay.txt
```

## 2. Prouver le scaling de lecture

```powershell
python -u il2cpp_disasm.py 0x183DE1290
```

Attendu : lecture de `+0x14` (`UseTruePlaybackScalingInSloMo`), test
`speed < 1`, puis `divss`/`mulss` + `Math.Log` (`0x183DF4290`).

## 3. Prouver le compteur de spectateurs

```powershell
python -u il2cpp_disasm.py 0x183B76E60
```

Attendu : `"{0}"` (`0x186B51450`) + `TMP_Text.SetText` (`0x184D95270`).

## 4. Calculer une échelle de lecture

```csharp
var scalar = new SpectatorPlaybackScalar
{
    LogScalar = 0.5f,                          // 0x10
    UseTruePlaybackScalingInSloMo = true,      // 0x14
};
float s = scalar.GetScaledValue(0.5f);         // 0x183DE1290 -> 0.5 (linéaire)
```

## 5. Construire une option de joueur spectaté

```csharp
// dans UIInGameReplayController
SpectatedPlayerOption opt = new SpectatedPlayerOption(playerName, armyId);
// record : Deconstruct(out var name, out var id)
```

## 6. Mettre à jour le HUD spectateur

```csharp
observerContent.UpdateSpectatorCount();        // 0x183B76E60
```

## 7. Vérifications

```powershell
python -u _audit_roadmap_types.py --types-file _replay_types.txt   # 3, 0 absent
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'
python -u _check_fences.py
```

---

## 8. Voir aussi

- [`06_verifications.md`](06_verifications.md)
- [`../HDRP/10_replays.md`](../HDRP/10_replays.md)