# 07 — Pièges et limites

**Rôle** : erreurs déjà rencontrées ou déductibles du binaire, et limites
explicites du présent dossier. Chaque piège est prouvé.

---

## 1. Pièges de comportement

| Piège | Réalité prouvée | Parade |
|---|---|---|
| croire qu'un signal non écouté lève | `PostSignal<T>` retourne si `_typeLookup` ne connaît pas `T` | tester côté producteur si nécessaire ; rien ne s'affiche dans les logs |
| croire à un ordre de priorité | `Handle` itère `_handlers` **dans l'ordre d'ajout** | s'abonner plus tôt ; ne pas compter sur la déclaration |
| s'abonner après le premier post | aucun rejeu | s'abonner dans `Initialize`/`Create`, avant le producteur |
| oublier `RemoveSignalReceiver` | delegates **forts** : l'objet reste référencé et son handler sera rappelé | toujours retirer dans `Release`/`Destroy` |
| ajouter deux fois le même handler | `List.Add` ne déduplique pas | n'ajouter qu'une fois, ou retirer avant |
| modifier les abonnés pendant un post | Add/Remove sont **différés** ; l'abonné ajouté ne reçoit pas le signal courant, le retiré le reçoit encore | le savoir pour les handlers qui se ré-abonnent |
| supposer un thread-safe | aucun verrou | poster uniquement sur le thread principal |
| posté depuis un job/worker | risque de corruption de `_handlers` | marshaler vers le thread principal |

---

## 2. Pièges de compilation/reconstruction

| Piège | Explication |
|---|---|
| classe au lieu de struct | la classe `CinematicFinishedSignal` existe, mais 81 signaux sont des `struct` ; changer un struct en classe change l'ABI et le boxing |
| `readonly` absent | les champs `readonly`/`[IsReadOnly]` sont la règle (40 types) ; les rendre mutables casse la sémantique valeur |
| backing fields privés | les signaux à propriétés get-only ont des champs `<X>k__BackingField` ; en reconstruction, utiliser des propriétés ou des champs `readonly` équivalents |
| offsets `0x0` pour deux champs | dans le dump des types **génériques** (`CollectionChange<TSignal>`), deux champs affichent `0x0` : c'est un artefact de générique construit, pas un vrai offset |
| une VA pour plusieurs méthodes | `AddSignalReceiver<T>` (`0x1811F2090`) et `RemoveSignalReceiver<T>` (`0x1811F4D00`) sont **partagés** par tous les `T` (identical code folding) ; ne pas en déduire un « alias » |

---

## 3. Limites de la carte producteurs/abonnés

| Limite | Détail | Contournement |
|---|---|---|
| signaux **génériques** | `UIObjectRequestSignal<T>` n'a pas de `MethodInfo` par `T` : l'appel générique passe le contexte par `rgctx` | usage documenté via `UIObjectAccessorComponent<T>` / `UIObjectInstanceAccessorComponent<T>` ; `HandlerCollection<UIObjectRequestSignal<object>>` est bien présent dans `il2cpp.json` (678 occurrences) |
| post via `PostSignal(object)` | un producteur qui boxe n'apparaît pas dans `_signals_map.tsv` (pas de `MethodInfo` typé) | chercher `PostSignal(Object)` (`0x183E57C80`) comme appelant via `find_group.py` |
| assemblies non scannées | `_signals_map.py` scanne par défaut `RGame*`, `Assembly-CSharp*`, `DoozyRuntime`, `UI.Compass`, `AutoTranslateUI` | `--all` scanne tout (plus lent) |
| lambda compilée | l'abonné est souvent une méthode `<>c`/`Action<T>` générée : le nom indique la classe, pas la ligne | compléter par le désassemblage de la méthode `Initialize` |

---

## 4. Signaux morts (prouvé)

| Signal | Occurrences `il2cpp.json` | Verdict |
|---|---:|---|
| `UIPostGamePGRewardDismissSignal` | **0** | jamais posté, jamais écouté, aucun `TypeInfo` |
| `UIPostGamePGUnitChoicePopupSignal` | **0** | idem |

Ces deux types existent dans le dump managé mais sont **absents du binaire** :
leur logique a été retirée ou remplacée (la sélection d'unité Proving Grounds
passe par `UIPostGamePGUnitChoiceSelectedSignal`, lui bien présent). Ne pas les
reconstruire sans preuve d'usage.

---

## 5. Pièges de documentation (erreurs passées)

| Affirmation d'ébauche | Correction prouvée |
|---|---|
| `RGame/03` §8 : « ordre de distribution » (marqué limite à l'origine) | **prouvé** : ordre d'abonnement (`HandlerCollection.Handle` `0x1817E67A0`) |
| « `SignalRouter` est un pub/sub classique » | il est **typé par `Type`** avec une collection par type et Add/Remove différés ; ce n'est pas un `event` C# |
| « 84 fichiers = 84 types » | 84 fichiers, **86 types** (2 enums imbriqués) |
| « tous les signaux sont des structs » | 81 structs + 1 classe (`CinematicFinishedSignal`) + 2 enums |

---

## 6. Limites générales du dossier

- Aucun **PDB** : les noms de méthodes génériques viennent d'`il2cpp.json`.
- Aucune **preuve runtime** n'a été nécessaire ici : le comportement du bus est
  intégralement prouvable par désassemblage ; la carte producteurs/abonnés est
  prouvée par les `MethodInfo` (donnée d'`il2cpp.json`), pas par exécution.
  Une trace Frida reste possible (recette §3 de [`06_recettes.md`](06_recettes.md))
  pour confirmer l'ordre observé.
- Les signaux **hors `Uncapped.Signals`** partagent le bus mais sont documentés
  dans leurs domaines (UI, systèmes, VFX, réseau).

---

## 7. Voir aussi

- [`05_contraintes.md`](05_contraintes.md)
- [`services/12_signaux_morts_et_generiques.md`](services/12_signaux_morts_et_generiques.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)