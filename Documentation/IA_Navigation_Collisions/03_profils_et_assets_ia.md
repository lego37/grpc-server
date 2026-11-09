# 03 — Profils, configurations et assets IA

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'épuisement des approches (désassemblage natif, tailles de structures, runtime Frida, `MapFrame` flatbuffer) est consigné dans ../LEDGER/04_points_ouverts.md §3.12. Aucun **contrat d'API** affirmé n'est concerné.


**Rôle** : décrire le graphe d'assets qui relie un **profil jouable** (difficulté,
mode de jeu) à ses **règles**, son **tuning** et son **deck**, puis donner les
recettes d'ajout.

**Preuves** : assets retail `AIProfileTable.asset`, `AIConfig *.asset`,
`AIDeckPresetTable.asset`, les 13 `AIFuzzyTuning` et les 12 `AIProfileObject`
de l'export AssetRipper 2026 ; classes `AIProfile`, `AIConfigDefinition`,
`AIConfig`, `AIDeck`, `AIDeckPreset`, `AICharacter`, `AIProfileObject`,
`AIProfileOrganizer`, `IRuleOrganizer`, `AIType` ; `AIManager` (managé).

---

## 1. Le graphe

```
AIProfileTable.asset                      (IntTable<AIProfile>)
└─ AIProfile { _id, Enable, GameMode, Name,
               AIConfigDefinition ─────► AIConfigDefinition.asset
               AIFuzzyTuning ──────────► AIFuzzyTuning.asset }
                                            ├─ Rules[] : IRuleOrganizer (SerializeReference)
                                            │    └─ AIProfileOrganizer ─► AIProfileObject.asset
                                            │         └─ Rules[] : IRuleOrganizer
                                            │              ├─ HQRuleSingle      ─► HQRule.asset
                                            │              ├─ HQRuleInlineGroup ─► HQRule[]
                                            │              ├─ HQRuleGroup       ─► HQRules.asset
                                            │              ├─ UnitRuleSingle    ─► UnitRule.asset
                                            │              ├─ UnitRuleGroup     ─► UnitRules.asset
                                            │              ├─ TacticalRuleGroup ─► TacticalGroupRules.asset
                                            │              └─ UnitAbilityRuleGroup ─► UnitAbilityRules.asset
                                            ├─ FuzzySetTuning            ─► FuzzySetTuning_Normal.asset
                                            ├─ FuzzySetTuningOverride    ─► (optionnel)
                                            ├─ CrispValueTuning          ─► DefaultCrispValues.asset
                                            ├─ CrispValueTuningOverride  ─► (optionnel)
                                            └─ AllowedUnits[] : IntKey<UnitType>

AIConfigDefinition.asset
├─ _losingAI : bool
├─ ProfileRating { MMR, Variance }
├─ _cheatModifiersByRating[]           (AICheatModifier par palier de MMR)
├─ _cheatModifiersByDifficultyLevel[]  (AICheatModifier par niveau)
└─ _decks[] : AIDeck
     ├─ Type = Custom          → _deck inline
     ├─ Type = CharacterPreset → _characterPreset : IntKey<AICharacter>
     └─ Type = DeckPreset      → _deckPreset     : IntKey<AIDeckPreset> ─► AIDeckPresetTable.asset
```

**Deux niveaux d'indirection** expliquent la structure retail :

1. `AIProfileTable` est indexé par un `_id` entier (1..63) et sert de
   **catalogue** ; le moteur sélectionne un profil par `IntKey<AIProfile>`.
2. `AIFuzzyTuning` ne contient **presque aucune règle** : c'est un **assemblage**
   de `AIProfileObject` réutilisables (`HQRules Normal Baseline`,
   `PG Specialist Rules`, `AI Rush Specialist Rules`…). Une même base sert à
   plusieurs profils.

---

## 2. `AIProfileTable`

### 2.1 Classe

```csharp
public class AIProfile : IntegerElement<AIProfile, AIProfileTable> {
    public static readonly IntKey<AIProfile> IsAITypeKey;
    public bool Enable;                    // 0x18
    public GameMode GameMode;              // 0x1C
    public string Name;                    // 0x20
    public AIConfigDefinition AIConfigDefinition; // 0x28
    public AIFuzzyTuning AIFuzzyTuning;    // 0x30
}
```

`GameMode` est le protobuf `CommonPb.GameMode` (les valeurs de la table le
confirment) :

| Valeur | Nom | Usage dans `AIProfileTable` |
|---:|---|---|
| 0 | `ModeNone` | profils réservés / `test` / `Dummy Bot` |
| 1 | `Mode1V1` | 1v1, proving grounds |
| 2 | `Mode2V2` | 2v2 |
| 3 | `ModeFtue` | non utilisé dans la table (réservé tutoriel) |
| 4 | `Mode1Vai` | `Easy/Normal/Hard 1vAI bot` |
| 5 | `Mode2Vai` | bots co-op et `2VAI Normal` |
| 100 | `ModeTempFtueTutorial2` | absent de la table (valeur spéciale tutoriel 2) |

> Ne pas confondre avec `Uncapped.UI.GameMode` (`Q1v1=0`, `Q2v2=1`,
> `Q2v2Arranged=2`), qui est l'enum de l'interface. `AIProfile.GameMode` est
> bien la version protobuf à 7 valeurs.

### 2.2 Contenu retail

`AIProfileTable.asset` contient **63 entrées**, `_id` de **1 à 64** (le `34`
est absent), dont **62 activées** :

| `_id` | Nom | `GameMode` |
|---:|---|---:|
| 1 | `Reserved ID for other native non data driven AI` (`Enable: 0`) | 0 |
| 2 | `Easy Bot I` | 1 |
| 3–5 | `Losing Bot III / II / I` | 1 |
| 6 | `Normal Bot I` | 1 |
| 7 | `Proving Ground One` | 1 |
| 8 | `Unused Slot (deleted alpha ai)` | 0 |
| 9 | `Losing Bot IV` | 1 |
| 10–11 | `Proving Ground Two / Three` | 1 |
| 12 | `test` | 0 |
| 13 | `Dummy Bot` | 0 |
| 14–16 | `Easy / Medium / Hard Co-op Bot` | 5 |
| 17–19 | `Easy / Normal / Hard 1vAI bot` | 4 |
| 20–33 | `Co-op Level 1..14` | 5 |
| 35–45 | `1v1 Level 1..11` | 1 |
| 46–56 | `2v2 Level 1..11` | 2 |
| 57 | `Proving Grounds Four` | 1 |
| 58 | `1v1 PVP` | 1 |
| 59 | `2v2 PVP` | 2 |
| 60 | `2VAI Normal` | 5 |
| 61 | `Proving Grounds Five` | 1 |
| 62 | `Recall Specialist AI 1v1` | 1 |
| 63 | `Rush Specialist AI 1v1` | 1 |
| 64 | `Timing Attack Specialist` | 1 |

> Les `_id` ne sont pas contigus dans le YAML ; la numérotation ci-dessus suit
> l'ordre du fichier. Un `_id` est une **clé stable** : le changer casse les
> références `IntKey<AIProfile>` des configurations de partie et des replays.

### 2.3 Sélection d'un profil

`AIProfilesByGameMode` associe à chaque `GameMode` :

- `OpponentAIProfilesByWeight[]` — profils adverses possibles ;
- `TeammateAIProfilesByWeight[]` — profils coéquipiers ;
- `ProvingGroundsProfiles[]` — profils de tutoriel.

`AIProfileByWeight { IntKey<AIProfile> AiProfile, uint Weight }` : le tirage
est pondéré. Un profil absent de ces listes ne sera **jamais** instancié par le
matchmaking, même activé dans la table.

---

## 3. `AIConfigDefinition` / `AIConfig`

### 3.1 Champs

```csharp
public class AIConfigDefinition : ScriptableObject {
    private bool _losingAI;                                  // 0x18
    public AIRating ProfileRating;                           // 0x20 (MMR:double, Variance:double)
    private AICheatModifierByRating[] _cheatModifiersByRating;             // 0x30
    private AICheatModifierByDifficultyLevel[] _cheatModifiersByDifficultyLevel; // 0x38
    private AIDeck[] _decks;                                 // 0x40
}
```

`AICheatModifier` : `ResourceMultiplier`, `UnitDamageMultiplier`,
`UnitHealthMultiplier` (tous `float`). Ce sont les **handicaps** appliqués à
l'IA — le seul mécanisme de difficulté « numérique » du jeu.

Exemple retail (`AIConfig 1V1Level01`) : 11 paliers de MMR de `1` à `-4.5`,
avec `UnitDamageMultiplier` / `UnitHealthMultiplier` décroissants de `1.1` à
`0.6`, `ResourceMultiplier` toujours `1`. `_cheatModifiersByDifficultyLevel`
est vide dans cet asset : les deux tableaux sont alternatifs, pas cumulatifs
(— limite, cf. note).

### 3.2 `AIDeck`

```csharp
public class AIDeck {
    internal enum DeckType { Custom = 0, CharacterPreset = 1, DeckPreset = 2 }
    public DeckType Type;                    // 0x10
    private Deck _deck;                      // 0x18
    private IntKey<AICharacter> _characterPreset; // 0x20
    private IntKey<AIDeckPreset> _deckPreset;     // 0x24
    private Deck _deckPreview;               // 0x28
}
```

- `Custom` : `_deck` inline (nom, 8 unités, 4 aptitudes actives).
- `CharacterPreset` : deck du personnage jouable (`AICharacterTable`).
- `DeckPreset` : deck figé de `AIDeckPresetTable`.

Les assets `AIConfig 1V1LevelNN` utilisent tous `Type: 0` avec un `_deck`
inline de 8 unités (`_units: [{_id: …} ×8]`) et 4 `_activeAbilities`. C'est la
forme la plus simple pour un nouveau bot.

### 3.3 `AIDeckPresetTable`

**18 presets** dans l'asset retail :

`Gunbot Deck PVP`, `Recall Deck PVP`, `Wasp Deck PVP`, `Scorpian Deck PVP`,
`Blink Deck PVP`, `Crab Deck PVP`, `Knight Deck PVP`,
`Recall Specalist Deck 1/2`, `Rush Specialist Deck 1/2/3`,
`Timing Attack Specialist Deck 1..6`.

Chaque preset est un `AIDeckPresetDefinition { Deck _deck }` — mêmes 8 unités
+ 4 aptitudes qu'un deck joueur. Les `_id` de `_units` sont des `UnitType`
(voir `../HDRP/04_unites_et_donnees.md`).

`AIDeckPreset : IntegerElement<AIDeckPreset, AIDeckPresetTable>` et
`AICharacter : IntegerElement<AICharacter, AICharacterTable>` : mêmes
contraintes de clé stable que `AIProfile`.

---

## 4. `AIFuzzyTuning`

### 4.1 Champs

```csharp
public class AIFuzzyTuning : ScriptableObject {
    [SerializeReference] public IRuleOrganizer[] Rules;   // 0x18
    public FuzzySetTuning FuzzySetTuning;                 // 0x20
    public FuzzySetTuning FuzzySetTuningOverride;         // 0x28
    public CrispValues CrispValueTuning;                  // 0x30
    public CrispValues CrispValueTuningOverride;          // 0x38
    public IntKey<UnitType>[] AllowedUnits;               // 0x40
    private Dictionary<uint, IRuleId> _cachedLookup;      // 0x48
}
```

`AllowedUnits` n'est **pas** un filtre de deck : il n'est lu que par les règles
qui écrivent `UseAllowedUnitSetting` (`HQDecisionOutputs.UseAllowedUnitSetting`
= 62) ou `HQDecisionOutputs.BuildAnyUnit`. Sans la règle correspondante, la
liste est inerte. C'est le mécanisme retail des « profils spécialistes »
(Rush/Recall/Timing) qui se limitent à quelques unités.

### 4.2 Les 13 `AIFuzzyTuning` retail

| Tuning | `AIProfileOrganizer` ciblé |
|---|---|
| `CBT1 Easy AI - Try Deck Bot` | `CBT1 - Easy AI - Proving Ground - SubProfile` |
| `CBT1 Normal AI - PVE` | `HQRules Normal Baseline` |
| `CBT1 Normal AI - PVP - Level I` | `HQRules Normal Baseline` |
| `CBT3 Normal AI - PG - Avoid Attack HQ - No Harass` | `HQRules Normal Baseline` |
| `CBT3 Normal AI - PG - One` | `PG Specialist Rules` |
| `CBT3 Normal AI - PG - Two` | `PG Specialist Rules` |
| `CBT3 Normal AI - PG - Three` | `PG Specialist Rules` |
| `CBT3 Normal AI - PG - Four` | `PG Specialist Rules` |
| `CBT3 Normal AI - PG - Five` | `PG 5 Specialist Rules` |
| `CBT3 Normal AI - Recall Specialist` | `AI Recall Specialist Rules` |
| `CBT3 Normal AI - Rush Specialist` | `AI Rush Specialist Rules` |
| `CBT3 Normal AI - Timing Attack Specialist` | `AI Timing Attack Specialist Rules` |
| `Dummy AI` | *(aucune règle)* |

**Lecture** : « One », « Two », « Three » et « Four » partagent **le même**
`PG Specialist Rules`. Ce qui les distingue n'est donc pas le tuning mais
l'`AIConfigDefinition` (rating, cheats, deck) et/ou le `AIProfile` parent.
« Five » a son propre jeu de règles.

### 4.3 Les 12 `AIProfileObject`

`AIProfileObject` est un `ScriptableObject` avec un seul champ
`[SerializeReference] IRuleOrganizer[] Rules`. C'est l'unité de
**réutilisation** des règles.

| Asset | Lignes | Rôle |
|---|---:|---|
| `HQRules Normal Baseline` | 118 | base complète (HQ + unités + tactique) |
| `PG Specialist Rules` | 28 | variante proving grounds |
| `PG 5 Specialist Rules` | 29 | variante « Five » |
| `AI Recall Specialist Rules` | 33 | spécialiste recall |
| `AI Rush Specialist Rules` | 28 | spécialiste rush |
| `AI Timing Attack Specialist Rules` | 28 | spécialiste timing |
| `CBT1 - Easy AI - Proving Ground - SubProfile` | 53 | tutoriel facile |
| `CBT1 - HQRules - matching spyed enemy force` | 25 | adaptation à la force espionnée |
| `CBT1 - Lose AI - Level II and above - SubProfile` | 23 | IA qui perd |
| `CBT1 - Normal AI UnitGroupAbility SubProfile` | 23 | aptitudes d'unité |
| `Normal AI Expansion rules` | 28 | expansion seule |
| `Normal AI Harass tactic rules` | 28 | harass seul |

### 4.4 Les organisateurs

| Classe | Champ | Cible |
|---|---|---|
| `AIProfileOrganizer` | `Profile : AIProfileObject` | inclut un `AIProfileObject` entier |
| `HQRuleSingle` | `Rule : HQRule` | une règle |
| `HQRuleInlineGroup` | `Rules : HQRule[]` | tableau inline |
| `HQRuleGroup` | `Rules : HQRules` | asset `HQRules` |
| `UnitRuleSingle` | `Rule : UnitRule` | une règle |
| `UnitRuleGroup` | `Rules : UnitRules` | asset `UnitRules` |
| `TacticalRuleGroup` | `Rules : TacticalGroupRules` | asset `TacticalGroupRules` |
| `UnitAbilityRuleGroup` | `Rules : UnitAbilityRules` | asset `UnitAbilityRules` |

Tous implémentent `IRuleOrganizer.GetRules()` qui rend une
`IEnumerable<IRuleId>`. L'ordre de `GetRules()` détermine l'ordre d'insertion
dans le flatbuffer ; il n'a pas d'effet sur le résultat des règles en
`Addition`, mais peut en avoir sur `Multiplication`/`Division`
(voir [02_moteur_fuzzy.md](02_moteur_fuzzy.md) §5.4).

Le champ `Rules` est sérialisé en **`[SerializeReference]`** : dans le YAML,
les objets sont dans un bloc `references: RefIds:` avec un `rid`, et le tableau
ne contient que des `- rid: <nombre>`. **Éditer le YAML à la main est
dangereux** : un `rid` dupliqué ou orphelin fait perdre silencieusement des
règles. Passer par l'éditeur ou par un script qui régénère le bloc.

---

## 5. Inventaire des assets de règles

**Méthode** : les assets retail ne suivent pas toujours la convention de nom
(`ally share defense load.asset` est un `HQRule`, `HQRules Normal Baseline.asset`
est un `AIProfileObject`). Le comptage fiable se fait par le `fileID` du
`m_Script` dans chaque `.asset`, pas par le nom de fichier.

| Type | `m_Script` | Nombre |
|---|---:|---:|
| `HQRule` | `-546050632` | 105 |
| `TacticalGroupRule` | `-50506776` | 89 |
| `UnitRule` | `1413131045` | 45 |
| `UnitAbilityRule` | `317164147` | 3 |
| **Total règles** | | **242** |
| `HQRules` (conteneur) | `-683940836` | 23 |
| `TacticalGroupRules` (conteneur) | `-490268163` | 10 |
| `UnitRules` (conteneur) | `1135279451` | 3 |
| `UnitAbilityRules` (conteneur) | `1920489758` | 1 |
| `HQRuleEntries` (entrées partagées) | `-138379283` | 3 |
| `AIConfig` | `1446478383` | 60 |
| `AIFuzzyTuning` | `1707540559` | 13 |
| `AIProfileObject` | `654717136` | 12 |
| `FuzzySetTuning` | `778778972` | 4 |
| `CrispValues` | `1751270798` | 9 |
| `AIDeckPresetTable` | `-514559517` | 1 (18 presets) |
| `AIProfileTable` | `1329966737` | 1 (63 profils) |

Répartition des 242 règles : **194** avec `SharedRuleInputs` (105 `HQRule` +
89 `TacticalGroupRule`) et **48** sans (45 `UnitRule` + 3 `UnitAbilityRule`).

> **Piège de comptage** : une première passe par préfixe de nom donne
> 67/71/47/1, soit 186 règles — c'est faux. Les 56 assets manquants portent des
> noms libres (`CBT1 - HQRule - …`, `ally share defense load`, …) ou sont des
> variantes `AlwaysLose_*`. Toujours compter par `m_Script`.

## 6. Recettes

### 6.1 Ajouter un profil IA complet

1. **Choisir un `AIProfileObject` de base** : `HQRules Normal Baseline` pour
   un bot standard, `AI Rush Specialist Rules` pour un rush.
2. **Créer `AIProfileObject`** (menu `Scriptable Objects/AIFuzzyTuning/AIProfileObject`).
   Y placer un `AIProfileOrganizer` vers la base, puis les organisateurs de
   surcharge (`HQRuleSingle` pour ajouter une règle, etc.).
3. **Créer `AIFuzzyTuning`** (menu `Scriptable Objects/AIFuzzyTuning`) :
   - `Rules` → un `AIProfileOrganizer` vers l'objet créé à l'étape 2 ;
   - `FuzzySetTuning` → `FuzzySetTuning_Normal` (ou une variante) ;
   - `CrispValueTuning` → `DefaultCrispValues` ;
   - `CrispValueTuningOverride` → asset dédié si les poids doivent changer ;
   - `AllowedUnits` → uniquement si une règle `UseAllowedUnitSetting` est
     active.
4. **Créer `AIConfigDefinition`** : `ProfileRating.MMR` (échelle retail
   `-4.5 .. 1`), `_losingAI`, `_decks` (au moins un deck de 8 unités),
   `_cheatModifiersByRating` si handicap.
5. **Ajouter une entrée dans `AIProfileTable`** : nouvel `_id` **jamais
   utilisé**, `Enable: 1`, `GameMode`, `Name`, les deux références.
6. **Référencer le profil** dans `AIProfilesByGameMode` (opponent / teammate /
   proving grounds) avec un `Weight` non nul.
7. **Vérifier** : le profil doit apparaître dans `AIManager.ActiveAIProfile`
   au lancement d'une partie du bon `GameMode`.

### 6.2 Ajouter un deck à un bot existant

1. Créer le `Deck` (8 unités + 4 aptitudes) — soit inline dans `AIConfig`,
   soit comme `AIDeckPreset` dans `AIDeckPresetTable`.
2. Dans `AIConfigDefinition._decks`, ajouter un `AIDeck` :
   - `Type: 0` + `_deck` inline, ou
   - `Type: 2` + `_deckPreset: {_id: N}`.
3. Le matchmaking choisit un deck au hasard parmi `_decks` (limite : aucune
   pondération n'est stockée).

### 6.3 Ajouter un tuning de sets flous

1. Dupliquer `FuzzySetTuning_Normal`.
2. Modifier uniquement les `A/B/C/D` des sets concernés — **garder les mêmes
   `SetId`**, sinon les règles ne correspondent plus.
3. Référencer l'asset dans `AIFuzzyTuning.FuzzySetTuning` (ou
   `FuzzySetTuningOverride` pour ne surcharger qu'un profil).
4. Ne jamais supprimer un `SetId` utilisé : le moteur retombe sur les bornes
   `A/B/C/D` littérales de la règle (souvent `0`), donc sur une appartenance
   dégénérée.

### 6.4 Ajouter un poids nommé

1. Ajouter la valeur dans `CrispWeight` (enum) — **en fin d'enum**, jamais au
   milieu : les assets stockent l'entier.
2. Ajouter `{Id: <enum>, Value: <float>}` dans `DefaultCrispValues.asset`.
3. Utiliser `Weight: <enum>` dans un `CrispOutput`.
4. Si le poids doit varier par profil, le surcharger dans un
   `CrispValues` dédié référencé par `CrispValueTuningOverride`.

---

## 7. Pièges

| Piège | Conséquence | Parade |
|---|---|---|
| Changer un `_id` de `AIProfile` / `AIDeckPreset` / `AICharacter` | références cassées, bot sans deck | considérer ces ids comme immuables |
| `Enable: 0` sur un `AIProfile` | profil jamais sélectionné, sans erreur | vérifier la table avant de debugger les règles |
| Profil absent de `AIProfilesByGameMode` | jamais instancié même activé | vérifier les trois listes du mode |
| `AIFuzzyTuning.Rules` vide (`Dummy AI`) | bot totalement passif | c'est volontaire pour `Dummy AI` |
| Éditer `references: RefIds:` à la main | règles perdues silencieusement | passer par l'éditeur ou régénérer |
| `AIConfigDefinition` sans `_decks` | bot sans armée | toujours au moins un deck |
| `AllowedUnits` sans règle `UseAllowedUnitSetting` | liste ignorée | ajouter la règle ou retirer la liste |
| `FuzzySetTuningOverride` partiel | les sets absents retombent sur la base | surcharger en connaissance de cause |

Voir [08_echecs_et_pieges.md](08_echecs_et_pieges.md) pour les pièges de
mesure, et [02_moteur_fuzzy.md](02_moteur_fuzzy.md) pour la sémantique des
règles.
