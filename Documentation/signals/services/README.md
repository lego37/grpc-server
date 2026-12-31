# services/ — fiches par service

**Rôle** : une fiche par **famille** de signaux, couvrant les **86 types** de
`Uncapped.Signals` + les 2 types du mécanisme. Chaque fiche donne, par signal :
champs, producteurs (`PostSignal`), abonnés (`AddSignalReceiver`),
désabonnements (`RemoveSignalReceiver`), et une note de comportement.

Les listes producteurs/abonnés viennent de `serveur/analysis/_signals_map.tsv`
(scan des `MethodInfo*` de `il2cpp.json`) ; chaque entrée porte la VA de la
méthode porteuse. Voir [`../03_dependances.md`](../03_dependances.md) et
[`../fonctions/04_carte_producteurs_consommateurs.md`](../fonctions/04_carte_producteurs_consommateurs.md).

| Fiche | Types couverts | État |
|---|---|---|
| [01_signalrouter.md](01_signalrouter.md) | `SignalRouter` (mécanisme) | **complet** |
| [02_handler_collection.md](02_handler_collection.md) | `HandlerCollection<T>`, `CollectionChange<T>`, `ChangeType`, `IHandlerCollection` | **complet** |
| [03_cycle_de_vie_partie.md](03_cycle_de_vie_partie.md) | 16 (cycle de vie, session, chargement) | **complet** |
| [04_connexion_et_matchmaking.md](04_connexion_et_matchmaking.md) | 7 | **complet** |
| [05_economie_expansion_capacite.md](05_economie_expansion_capacite.md) | 5 | **complet** |
| [06_combat_unites_labels_et_lumieres.md](06_combat_unites_labels_et_lumieres.md) | 12 | **complet** |
| [07_vfx_audio_emotes_et_sprays.md](07_vfx_audio_emotes_et_sprays.md) | 12 | **complet** |
| [08_ui_navigation_tooltips_et_chargement.md](08_ui_navigation_tooltips_et_chargement.md) | 11 | **complet** |
| [09_postgame_progression_et_boutique.md](09_postgame_progression_et_boutique.md) | 12 | **complet** |
| [10_ftue_tutoriels_et_debug.md](10_ftue_tutoriels_et_debug.md) | 5 | **complet** |
| [11_hover_et_entrees.md](11_hover_et_entrees.md) | 6 | **complet** |
| [12_signaux_morts_et_generiques.md](12_signaux_morts_et_generiques.md) | 2 morts + `UIObjectRequestSignal<T>` | **complet** |
| **Total** | **86 types** (+ mécanisme) | — |

Chaque fiche se termine par une section **« Réimplémentation (code propre) »**
pour les signaux dont un corps de méthode est significatif, et renvoie au code
du bus ([`01_signalrouter.md`](01_signalrouter.md),
[`02_handler_collection.md`](02_handler_collection.md)).

---

## Conventions des fiches

- **Post** = méthode(s) qui appelle `PostSignal<S>` ; **Add** = qui appelle
  `AddSignalReceiver<S>` ; **Rmv** = qui appelle `RemoveSignalReceiver<S>`.
- Les noms de classes sont ceux du groupe `il2cpp.json` (ex.
  `RGame.dll/Uncapped/Systems/HealthSystem`).
- Les VA entre parenthèses sont celles de la **méthode porteuse** de l'appel,
  pas celle de `PostSignal` (générique partagé).
