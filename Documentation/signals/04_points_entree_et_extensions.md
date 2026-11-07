# 04 — Points d'entrée et extensions

**Rôle** : répondre à « où j'interviens » pour publier, écouter, remplacer ou
ajouter un signal, sans casser le bus.

---

## 1. Publier un signal existant

| Objectif | Point d'entrée | Remarque |
|---|---|---|
| poster un signal depuis du code de jeu | `signalRouter.PostSignal(new MonSignal(...))` | résolution générique ; no-op silencieux si personne n'écoute |
| poster un signal dont le type est inconnu à la compilation | `signalRouter.PostSignal((object)signal)` | boxing + unbox vérifié ; voir §3 |
| poster depuis une méthode générique `f<T>` | `PostSignal<T>(signal)` | le contexte générique est passé par `rgctx` ; pas de `MethodInfo` par `T` |
| diffuser à tous les écrans | passer par `RGameSingleton.get_SignalRouter` ou le dépendance provider | un seul routeur pour tout le jeu |

**Ne pas** : instancier un `new SignalRouter()` pour « envoyer » un signal aux
autres — chaque instance a son propre dictionnaire et ses propres abonnés.

---

## 2. Écouter un signal existant

| Objectif | Point d'entrée | Cycle |
|---|---|---|
| s'abonner | `signalRouter.AddSignalReceiver<MonSignal>(OnMonSignal)` | à faire dans `Initialize()`/`Create()` |
| se désabonner | `signalRouter.RemoveSignalReceiver<MonSignal>(OnMonSignal)` | à faire dans `Release()`/`Destroy()` |
| handler | `void OnMonSignal(MonSignal s)` | **même delegate** que celui passé à `Add` pour pouvoir retirer |

L'ordre d'appel est l'ordre d'abonnement. Si un handler doit passer avant un
autre, il faut s'abonner avant (aucune notion de priorité).

---

## 3. Choisir le chemin typé ou `object`

| Critère | `PostSignal<T>` | `PostSignal(object)` |
|---|---|---|
| Type connu à la compilation | oui | non |
| Allocation | non (struct passée par valeur) | boxing du struct |
| Type non enregistré | no-op | no-op |
| Type boxé différent de `T` | — | `InvalidCastException` |
| Signaux génériques (`UIObjectRequestSignal<T>`) | possible si `T` connu | possible |
| Usage typique | 99 % du code | dispatcher générique / UIObjectAccessor |

---

## 4. Signaux hors `Uncapped.Signals` transportés par le même routeur

Le `SignalRouter` n'est **pas** limité au namespace `Uncapped.Signals`. La
table `_signals_map.tsv` recense 132 noms de signaux distincts (tous
namespaces confondus). Les principaux hors périmètre :

| Namespace | Exemples | Fiche |
|---|---|---|
| `Uncapped` | `PlayerPingSignal`, `CastAtTargetSignal`, `CasterActivatedSignal`, `ConnectionStatusSignal`, `MatchmakingStatusSignal`, `ReturnedToMainMenuSignal`, `Steam*`, `TracerEvent` | [`../vfx/`](../vfx/README.md), [`../reseau_et_steam/`](../reseau_et_steam/README.md) |
| `Uncapped.Systems` | `AddTimePresenterSignal`, `RemoveTimePresenterSignal` | [`../systems/`](../systems/README.md) |
| `Uncapped.UI` / `Uncapped.UI.Signals` | `DeckChangedEvent`, `UIShowSimpleDialogSignal`, `UINotificationDataSignal`, ... | [`../ui_menus/`](../ui_menus/README.md) |
| `Uncapped.FogOfWar` | `RefreshFogOfWarModeSignal` | [`../RGame/05`](../RGame/05_partie_simulation_et_gameplay.md) |
| `Uncapped.ObjectiveFramework` | `UIBackSignal` (consommé), objectifs | LOT-05 |

**Règle** : ne pas créer un deuxième bus pour ces signaux ; ils partagent
`_typeLookup` et l'ordre global d'abonnement.

---

## 5. Ajouter un nouveau signal

1. **Type** : créer un `struct` (ou `class` si identité nécessaire) dans
   `Uncapped.Signals`, champs publics ou propriétés get-only, `readonly` si
   possible (comme les 40 types `[IsReadOnly]` existants).
2. **Producteur** : `router.PostSignal(new MonSignal(...))` au moment exact de
   l'événement.
3. **Abonné** : `router.AddSignalReceiver<MonSignal>(OnMonSignal)` dans le hook
   d'initialisation, `RemoveSignalReceiver` dans le hook de libération.
4. **Rien à enregistrer** : le routeur crée `HandlerCollection<MonSignal>` au
   premier `AddSignalReceiver`. Aucun catalogue, aucun ID.
5. **Vérifier** : `python -u _signals_map.py` doit voir le nouveau
   `PostSignal[MonSignal]` / `AddSignalReceiver[MonSignal]` dans
   `methodInfoPointers` (si le type est compilé dans un assembly scanné).

Recette complète : [`fonctions/05_ajouter_un_signal.md`](fonctions/05_ajouter_un_signal.md).

---

## 6. Étendre le routeur lui-même

| Besoin | Point | Contrainte |
|---|---|---|
| priorité / tri des handlers | modifier `HandlerCollection<T>.Handle` (ou trier `_handlers` à l'ajout) | l'ordre actuel est **l'ordre d'abonnement** ; un tri changerait le contrat |
| handlers faibles | remplacer `List<Action<T>>` par des `WeakReference` | le retail ne le fait pas ; fuite assumée |
| distribution sur un autre thread | sérialiser `PostSignal` | `_handlers` et `_handlingCount` ne sont **pas** thread-safe |
| file de rejeu (signaux postés avant abonnement) | ajouter un buffer par type | le retail **perd** ces signaux |
| filtrage par type de signal | ajouter un `Dictionary<Type, bool>` | aucun mécanisme actuel |

Toute modification doit préserver : (a) un `HandlerCollection<T>` par `Type`,
(b) `_handlers` en ordre d'abonnement, (c) Add/Remove différés pendant
`Handle`, (d) le no-op si type inconnu.

---

## 7. Points d'entrée de diagnostic

| Objectif | Point |
|---|---|
| lister les abonnés d'un signal | `_handlers.Count` de la `HandlerCollection<T>` (via débogueur) |
| vérifier qu'un signal est posté | breakpoint sur `PostSignal<S>` (`find_group.py`) |
| vérifier l'ordre | journaliser dans chaque handler, comparer à l'ordre des `Add` |
| retrouver un producteur | `_signals_map.py` → colonne `kind=post` |
| retrouver un abonné | `_signals_map.py` → colonne `kind=add` |
| vérifier un signal mort | `Select-String il2cpp.json -Pattern <type>` → 0 |

---

## 8. Voir aussi

- [`fonctions/05_ajouter_un_signal.md`](fonctions/05_ajouter_un_signal.md)
- [`06_recettes.md`](06_recettes.md)
- [`../systems/04_points_entree_et_extensions.md`](../systems/04_points_entree_et_extensions.md)