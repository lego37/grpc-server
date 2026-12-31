# 03 — Pièges et limites

## 1. La « nature » est observée, pas prouvée

Chaque type reçoit une nature déduite du **nom + des membres** (`attribut`,
`composant MonoBehaviour`, `enum`, `structure de données`, `classe statique`).
C'est une **classification**, pas une affirmation de comportement. Les
comportements prouvés sont limités aux types de
[`01_cartographie.md`](01_cartographie.md) §3.

**Parade** : pour un type dont on veut le comportement, désassembler la méthode
(recette R4) ; les VA sont dans `il2cpp.json` (`find_group.py`).

## 2. Le namespace `Uncapped` est un fourre-tout

`Uncapped` est déclaré dans **7 assemblies** différents. Un même nom peut
exister ailleurs (`Unit`, `Bloom`, `Image`, …). Pour lever un doute, utiliser
la clé `assembly|classe` et `_lot22_whois_type.py` (voir
[`../packages/fonctions/02_attribution_assembly.md`](../packages/fonctions/02_attribution_assembly.md)).

## 3. Types sans `group` dans `il2cpp.json`

Certains types (ex. `GraphicsDeviceVendors`, `AudioMixerParams`,
`FlowGraphScreenIds`, `LocalizationKeys`, `TomlConst`) n'ont **aucun** `group`
dans `il2cpp.json` : ils sont **inlinés/supprimés** par IL2CPP (constantes,
enums jamais matérialisés). Le stub reste la seule preuve du contrat. Ce n'est
pas une limite de documentation : le type n'existe plus à l'exécution.

## 4. Valeurs d'énumération

Les valeurs sont lues dans le stub (`NAME = n,`). Un enum sans valeur explicite
n'apparaît pas dans le tableau ; le stub C# ne renumérote pas.

## 5. Stubs partiels

Le générateur de stubs (`DiffableCs`) omet :

- les attributs sur les **méthodes** (seuls `[SerializeField]`,
  `[CompilerGenerated]`, `[Extension]`, `[Conditional]` apparaissent) ;
- les corps (toujours vides) ;
- certaines implémentations explicites d'interface (un `struct` peut
  n'exposer aucun membre).

**Parade** : le désassemblage (`find_group.py` + `il2cpp_disasm.py`) donne les
méthodes réelles ; le contrat public reste lisible dans le stub.

## 6. Décimales du décompilateur

Les signatures du stub peuvent écrire `= 0,75` (virgule) là où le code C#
d'origine utilise `0.75f`. Recopier en **point** décimal.

## 7. Ce qui reste hors de portée

| Sujet | Raison |
|---|---|
| corps exact de `IndentableStringBuilder` (72 membres) | volume ; le contrat suffit, chaque méthode peut être désassemblée à la demande |
| types `Assembly-CSharp` de démonstration | échantillons, hors gameplay (voir LOT-17) |
| sémantique de champs non nommés | nécessite le runtime (voir `04_points_ouverts.md`) |