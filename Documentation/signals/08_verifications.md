# 08 — Vérifications

**Rôle** : commandes reproductibles et résultats attendus pour chaque
affirmation structurante de ce dossier. Toutes partent de
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Identité du build

```powershell
Get-FileHash 'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll' -Algorithm SHA256
```

Attendu : hash consigné dans
[`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md).

---

## 2. Création du routeur

```powershell
python -u il2cpp_disasm.py 0x183E57DA0 > _verif_sig_ctor.txt
python -u _il2cpp_type_refs.py --filter "RGame" SignalRouter
```

Attendu :

- `SignalRouter()` alloue `Dictionary<Type,int>` puis `List<IHandlerCollection>`
  et les stocke à `+0x10` et `+0x18` ;
- `_il2cpp_type_refs.py` : 1 `TypeInfo` `SignalRouter` (`0x186AC5358`), 4
  méthodes : `RGameSingleton..ctor` `0x183DEA900`, `SetDevGameModeConfig`
  `0x183DE9DF0`, `SteamInventory..ctor` `0x183E7E0B0`, `SteamInventory.Reset`
  `0x183E7F470`.

---

## 3. Publication typée

```powershell
python -u find_group.py "MapLoadedSignal" | Select-String "PostSignal"
python -u il2cpp_disasm.py 0x1811F3260 > _verif_sig_post.txt
```

Attendu : `PostSignal[MapLoadedSignal]` à `0x1811F3260` ; le corps lit
`_typeLookup` à `+0x10`, appelle `Dictionary.FindValue` (`0x182D548F0`),
`js` si absent, lit `_handlerCollections` à `+0x18`, puis `call 0x1817E67A0`
(`HandlerCollection<MapLoadedSignal>.Handle`).

---

## 4. Instantiations génériques partagées

```powershell
python -u -c "import json;am=json.load(open(r'E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json',encoding='utf-8'))['addressMap'];vas=set();[vas.add(m['virtualAddress']) for m in am['constructedGenericMethods'] if 'AddSignalReceiver[' in (m.get('dotNetSignature') or '') and 'FullyShared' not in m['dotNetSignature']];print('Add',len(vas),sorted(vas));vas=set();[vas.add(m['virtualAddress']) for m in am['constructedGenericMethods'] if 'RemoveSignalReceiver[' in (m.get('dotNetSignature') or '') and 'FullyShared' not in m['dotNetSignature']];print('Remove',len(vas),sorted(vas))"
```

Attendu : `Add 1 ['0x00000001811F2090']`, `Remove 1 ['0x00000001811F4D00']`.

---

## 5. Ordre de distribution et réentrance

```powershell
python -u il2cpp_disasm.py 0x1817E67A0 0x1817E63F0 0x1817E65F0 0x1817E6BC0 0x1817E6980 > _verif_sig_handle.txt
```

Attendu :

- `Handle` : `inc dword [rcx+0x20]`, itère `_handlers` (`+0x10`) via
  `List<T>.Enumerator.MoveNext` (`0x182E77FC0`), `call rax` (délégué),
  `dec dword [rcx+0x20]`, `call 0x1817E6BC0` ;
- `Add`/`Remove` : `cmp dword [rcx+0x20],0` → soit `List.Add`/`List.Remove`
  direct, soit ajout à `_pendingCollectionChanges` (`+0x18`) ;
- `HandlePendingCollectionChanges` : `jne return` si `_handlingCount != 0` ;
  sinon itère les changements et appelle `Add` (`0x1817E63F0`) ou
  `Remove` (`0x1817E65F0`) ;
- `IHandlerCollection.Handle(object)` : unbox avec comparaison de méthode table
  `[box+0x40]` vs `[TSignal+0x40]`, `InvalidCastException` (`0x1805E4D90`) sinon.

---

## 6. Désabonnement

```powershell
python -u il2cpp_disasm.py 0x1811F4D00 > _verif_sig_remove.txt
```

Attendu : `RemoveSignalReceiver<T>` (VA unique) fait le même lookup
`_typeLookup` → `_handlerCollections[index]` → `Remove` ; `js` = no-op si le
type n'est pas enregistré.

---

## 7. Carte producteurs / abonnés

```powershell
python -u _signals_map.py > _signals_map.tsv
python -u _signals_report.py > _signals_report.tsv
```

Attendu :

- `_signals_map.log` : `MethodInfo cibles : 326`, `methodes a scanner : 51153`,
  `scan termine en ~69s` ;
- `_signals_map.tsv` : 629 lignes (en-tête + 628) ; colonnes
  `post`/`add`/`remove` ;
- `_signals_report.tsv` : 87 lignes, `# 86 types`.

Exemple de contrôle (signal très utilisé) :

```powershell
Select-String -Path _signals_map.tsv -Pattern "`tLocalArmyChangedSignal$" | Measure-Object
# attendu : 2 post + 13 add + 4 remove (voir 01_cartographie_stack / services)
```

---

## 8. Signaux morts

```powershell
foreach ($n in @("UIPostGamePGRewardDismissSignal","UIPostGamePGUnitChoicePopupSignal")) {
  $c = (Select-String -Path 'serveur\Il2CppInspector_output\il2cpp.json' -Pattern $n -SimpleMatch | Measure-Object).Count
  "$n : $c"
}
```

Attendu : `0` pour les deux.

---

## 9. Signal générique

```powershell
Select-String -Path 'serveur\Il2CppInspector_output\il2cpp.json' -Pattern 'UIObjectRequestSignal' -SimpleMatch | Measure-Object
# attendu : ~678 occurrences
Select-String -Path 'DiffableCs\RGame\Uncapped\UI\UIObjectAccessorComponent`1.cs' -Pattern 'UIObjectRequestSignal'
```

Attendu : usage `HandleUIObjectRequest(UIObjectRequestSignal<T> signal)` +
`Callback`, et `HandlerCollection<...UIObjectRequestSignal<System.Object>>`
présent dans `il2cpp.json`.

---

## 10. Couverture du lot

```powershell
python -u _audit_roadmap_types.py Uncapped.Signals
```

Attendu : `TOTAL 86 types, 0 absents de la documentation`.

---

## 11. Cohérence documentaire

```powershell
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'
python -u _check_fences.py --root signals
```

Attendu : `broken 0` ; `odd_fences 0`.

---

## 12. Tableau récapitulatif

| Vérification | Attendu |
|---|---|
| `SignalRouter` champs | `_typeLookup@0x10`, `_handlerCollections@0x18` |
| `AddSignalReceiver<T>` | VA unique `0x1811F2090` |
| `RemoveSignalReceiver<T>` | VA unique `0x1811F4D00` |
| `PostSignal<T>` | résolution par `Type`, 11 variantes ABI |
| `HandlerCollection<T>` | `_handlers@0x10`, `_pendingCollectionChanges@0x18`, `_handlingCount@0x20` |
| ordre | ordre d'abonnement |
| réentrance | Add/Remove différés, appliqués après `Handle` |
| types du lot | 86, 0 absent |
| signaux morts | 2 (`UIPostGamePGRewardDismiss`, `UIPostGamePGUnitChoicePopup`) |

---

## 13. Voir aussi

- [`00_sources_et_preuves.md`](00_sources_et_preuves.md)
- [`06_recettes.md`](06_recettes.md)
- [`../collections/08_verifications.md`](../collections/08_verifications.md)