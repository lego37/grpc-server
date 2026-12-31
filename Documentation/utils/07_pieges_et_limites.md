# 07 — Pièges et limites

## 1. Corps IL vides dans les stubs managés

`DiffableCs/**` ne contient **aucun corps** (`{ }`). Ne jamais conclure un
comportement depuis ces fichiers : ils ne donnent que les **signatures**, les
**offsets de champs** et la **structure** (classes imbriquées, machines à
états). Toute affirmation de comportement vient du désassemblage.

## 2. Homonymes entre assemblies (piège majeur)

| Nom simple | Assembly(s) | Ne pas confondre |
|---|---|---|
| `ArrayExtensions` | `RGame.Util.dll/Uncapped/Extensions` **vs** `UnityEngine.Rendering.HighDefinition` | seules `ArrayEquals`/`RemoveFromDuplicate` sont LOT-20 |
| `ListExtensions` | `Uncapped/Extensions` **vs** MagicaCloth2 et autres | seules `SwapAndRemoveBack` (0x1815017D0) est LOT-20 |
| `GameObjectExtensions` | `RGame.Util.dll/Uncapped/Extensions` **vs** `DoozyRuntime.dll/Doozy/Runtime/Common/Extensions` | `GetOrAddComponent` (0x181463980) et `HasComponent` (0x181463A90) sont **Doozy** ; seul `EnsureComponent` (0x181463B90) est LOT-20 |
| `StringExtensions` | `Folder` **vs** plusieurs autres (`3F68DA0`, `970..`) | LOT-20 = `Folder/StringExtensions` = 0x1807337B0/0x180733820/0x181222060 |
| `Utils` | `FolderInternal.Utils` **vs** `System.Security`/`System.Linq`/mono | LOT-20 = `Assembly-CSharp-firstpass/FolderInternal/Utils` (RVA `732670`…`733550`) |

Vérification systématique : `python -u find_group.py "<NomSimple>"` et lire la
colonne `group`.

## 3. Doublons fuzzy : `Debug` vs `Flatbuffers`

`RuleSetDebug`, `RuleInfoDebug`, `OutputInfoDebug`, `FuzzyDebug` existent en
**deux versions** :

- `RGame.dll/Uncapped/FuzzyLogicAI/Debug/*` — classes plates de **débogage**
  (celles documentées ici) ;
- `RGame.Generated.dll/Uncapped/Flatbuffers/*` — accès FlatBuffers généré
  (`GetRootAs…`, `Create…`), autre ensemble d'adresses.

`find_group.py "FuzzyDebug"` renvoie en premier la version FlatBuffers : il
faut filtrer sur `FuzzyLogicAI/Debug`. Les adresses `0x39F…` = FlatBuffers,
`0x1817B…`/`0x183D9…` = Debug.

## 4. Décodage des assets fuzzy

- UnityPy **ne résout pas** le typetree des filtres (script absent du bundle) :
  `read_typetree()` échoue et le repli n'expose que `m_Enabled/m_Name/m_Script`.
- La *clé* `object_reader` peut apparaître dans `vars()` : l'ignorer.
- Le nom de l'objet est stocké avec des **espaces de bourrage** : le `m_Name`
  de `HQRuleFilter` fait 12 caractères, suivi immédiatement du compteur de
  liste (`0x51 = 81`) sans padding supplémentaire (12 est multiple de 4).
- Un `PPtr` sérialisé = `int32 fileID` + `int64 pathID` = **12 octets** ; les
  `fileID` valent 0 dans ces assets.

## 5. Points résiduels (non tranchables par désassemblage/décodage seul)

Ces points sont **délimités** (comportement d'ensemble prouvé) mais leur détail
interne n'a pas été isolé ; ils sont consignés dans
[`../LEDGER/04_points_ouverts.md`](../LEDGER/04_points_ouverts.md) :

1. **`CosmeticAssetExtensions.FindFatalityAssets` / `FindSkinCosmeticEvents`** :
   signatures, lambdas (`b__0/b__1/b__3/b__8_2`) et type de retour prouvés
   (0x183DA5F80/0x183DA5FA0/0x183DA5FC0/0x183DA5CB0) ; l'**enchaînement exact**
   des filtres (quelle clé d'`EventCollection` est retenue) est prouvé au niveau
   du graphe d'appels (`_utils_dis11.u8.txt`) mais la sémantique métier
   (« fatality par défaut » vs « fatality joueur ») dépend de données
   d'exécution absentes des assets inspectés.
2. **`Folder.StringExtensions.LoadFolder<T>`** : prouvé = validation du chemin
   sous `Resources/` + tri naturel (`StringBuilder`/`ToLower`/`IsDigit`/`Parse`
   /`"{0}{1}"`) ; le type exact de la collection retournée (`T[]` trié) est lu
   dans la signature mais l'ordre du tri `0x18338CAE0`→`0x1835AA420`
   (comparaison de chaînes casse-insensible + segment numérique) n'a pas été
   réexécuté.

Aucun autre point n'est laissé ouvert pour les 46 autres types : chacun est
adossé à une VA, un décodage d'asset, ou une signature `il2cpp.json`.

## 6. Pièges d'outillage

| Piège | Parade |
|---|---|
| `scan_callers_fast.py` attend des VA et nomme mal les appelants | utiliser `_utils_callers.py` |
| PowerShell interprète le backtick | chemins entre guillemets **simples** (`'FuzzyRuleFilter`2.cs'`) |
| `MathfExtensions.Normalize` s'appelle `Remap` dans `il2cpp.json` | même VA `0x183B08150` |
| `0x1806AF170` = méthode vide partagée | constructeurs/`Shutdown`/`ValidateVersion` sans corps |
| `find_group.py` ignore son argument `want_addr` | filtrer le `group` par motif |
| VA tronquée (`0x13B02DF0` au lieu de `0x183B02DF0`) | toujours préfixer par `0x18` |
