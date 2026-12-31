# 03 — Sérialisation : protobuf et code hexadécimal

**Rôle de la fiche** : documenter les conversions entre le `Deck` local et
(a) les messages protobuf (réseau) et (b) le **code hexadécimal de partage**.
Le format hex est désormais **entièrement décodé** (plus d'inférence).

---

## 1. Format du code hexadécimal — spécification complète

**Prouvé** par `Deck.ToHexString` (`0x183CD51A0`) et
`Deck.LoadFromHexString` (`0x183CD4D70`).

### 1.1 Grammaire

```text
code   := units "_" abilities
units  := id ("-" id)*        // de 0 à 8 ids
abilities := id ("-" id)*     // de 0 à 4 ids
id     := hex-uint sans padding, MAJUSCULES   // format "{0:X}"
```

- séparateur d'unités et de capacités : `-` (U+002D) ;
- séparateur de sections : `_` (U+005F) ;
- les ids sont des `uint` en hexadécimal **sans zéro de tête** (`75` → `4B`) ;
- le `_` est **toujours** présent, même sans capacité ;
- les slots vides **de fin** sont supprimés ; un trou au milieu est écrit `0` ;
- le nom (`_name`) **n'est pas** encodé.

### 1.2 Exemples

| Deck | Code |
|---|---|
| vide | `"_"` |
| 8 unités `[75,25,20,73,37,12,8,11]`, capacités `[9,1,0,0]` | `"4B-19-14-49-25-C-8-B_9-1"` |
| 2 unités `[1,2]`, aucune capacité | `"1-2_"` |
| 8 unités, aucune capacité | `"…-B_"` |
| unité `0` au milieu, puis `5` | `"0-5_"` (le `0` est un slot vide explicite) |

> Le deck réel du joueur (`[75,25,20,73,37,12,8,11]` / `[9,1,0,0]`) donne donc
> `4B-19-14-49-25-C-8-B_9-1`. C'est vérifiable à la main.

### 1.3 `ToHexString()` — VA `0x183CD51A0`

**Algorithme prouvé** :

```text
builder = _deckStringBuilder ?? new StringBuilder()
builder.Length = 0

lastUnit = 7
tant que lastUnit >= 0 et (_units[lastUnit] == 0 ou -1) : lastUnit--

pour i = 0 .. lastUnit :
    si i > 0 : builder.Append('-')
    builder.AppendFormat("{0:X}", (uint)_units[i])

builder.Append('_')                       // toujours

lastAbility = 3
tant que lastAbility >= 0 et (_activeAbilities[lastAbility] == 0 ou -1) : lastAbility--

pour i = 0 .. lastAbility :
    si i > 0 : builder.Append('-')
    builder.AppendFormat("{0:X}", (uint)_activeAbilities[i])

retourner builder.ToString()
```

La valeur `-1` est aussi traitée comme « vide » (`units[i] == 0 || units[i] == -1`),
ce qui protège les decks construits avec `default` non initialisé.

**Code propre** :

```csharp
public string ToHexString()
{
    _deckStringBuilder ??= new StringBuilder();
    _deckStringBuilder.Clear();

    int lastUnit = LastNonEmpty(_units);
    for (int i = 0; i <= lastUnit; i++)
    {
        if (i > 0) _deckStringBuilder.Append('-');
        _deckStringBuilder.Append(((uint)_units[i].Id).ToString("X"));
    }

    _deckStringBuilder.Append('_');

    int lastAbility = LastNonEmpty(_activeAbilities);
    for (int i = 0; i <= lastAbility; i++)
    {
        if (i > 0) _deckStringBuilder.Append('-');
        _deckStringBuilder.Append(((uint)_activeAbilities[i].Id).ToString("X"));
    }

    return _deckStringBuilder.ToString();
}

private static int LastNonEmpty<T>(IntKey<T>[] slots) where T : struct
{
    for (int i = slots.Length - 1; i >= 0; i--)
        if (slots[i].Id != 0 && slots[i].Id != uint.MaxValue) return i;
    return -1;
}
```

**Pièges** :

- `StringBuilder` est **réutilisé** (`_deckStringBuilder`) : `Clear()` est
  obligatoire, sinon le code s'allonge à chaque appel ;
- `"{0:X}"` sur un `uint` : pas de `0x`, pas de padding ;
- un deck vide renvoie `"_"`, pas `""`.

### 1.4 `LoadFromHexString(string, bool isDebug)` — VA `0x183CD4D70`

**Algorithme prouvé** :

```text
si input == null : retourner false
parts = input.Split('_')                 // 0 = unités, 1 = capacités
unitTokens = parts.Length > 0 ? parts[0].Split('-') : null
abilityTokens = parts.Length > 1 ? parts[1].Split('-') : null

ok = true
pour i = 0 .. 7 :
    si unitTokens == null ou i >= unitTokens.Length ou token vide :
        ResetUnitSlot(i)                 // slot absent = vide, pas une erreur
    sinon :
        essayer : UpdateUnitSlot(i, Convert.ToUInt32(token, 16))
        catch  : ResetUnitSlot(i) ; ok = false ;
                 si isDebug : Debug.LogError("Invalid unit hex " + token)

pour i = 0 .. 3 :
    idem avec abilityTokens et "Invalid ability hex "

retourner ok
```

**Code propre** :

```csharp
public bool LoadFromHexString(string code, bool isDebug = false)
{
    if (code == null) return false;

    string[] parts = code.Split('_');
    string[] units = parts.Length > 0 ? parts[0].Split('-') : null;
    string[] abilities = parts.Length > 1 ? parts[1].Split('-') : null;

    bool ok = true;

    for (int i = 0; i < DeckSize; i++)
    {
        string token = units != null && i < units.Length ? units[i] : null;
        if (string.IsNullOrEmpty(token))
        {
            ResetUnitSlot(i);
            continue;
        }

        if (uint.TryParse(token, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint id))
        {
            UpdateUnitSlot(i, new IntKey<UnitType>(id));
        }
        else
        {
            ResetUnitSlot(i);
            ok = false;
            if (isDebug) Debug.LogError("Invalid unit hex " + token);
        }
    }

    for (int i = 0; i < ActiveAbilitiesSize; i++)
    {
        string token = abilities != null && i < abilities.Length ? abilities[i] : null;
        if (string.IsNullOrEmpty(token))
        {
            ResetAbilitySlot(i);
            continue;
        }

        if (uint.TryParse(token, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint id))
        {
            UpdateAbilitySlot(i, new IntKey<ActiveAbilityGroup>(id));
        }
        else
        {
            ResetAbilitySlot(i);
            ok = false;
            if (isDebug) Debug.LogError("Invalid ability hex " + token);
        }
    }

    return ok;
}
```

**Pièges** :

- `Convert.ToUInt32(token, 16)` accepte `0x` et les minuscules, mais le format
  retail produit des majuscules sans préfixe ; pour un portage strict, utiliser
  `uint.TryParse(..., NumberStyles.HexNumber)` ;
- un token absent **n'est pas une erreur** (le slot est simplement vide) ;
- un token présent mais invalide vide le slot et met `ok = false` ;
- la méthode **mute** le deck (elle appelle `UpdateUnitSlot`, donc `Changed`) :
  lire dans un deck temporaire avant de l'appliquer au deck courant.

### 1.5 Aller-retour garanti

```csharp
var copy = new Deck();
if (!copy.LoadFromHexString(deck.ToHexString()))
    throw new InvalidOperationException("code de deck invalide");
// copy a les mêmes 8 unités et 4 capacités (les slots de fin vides diffèrent)
```

`ToHexString` supprime les slots de fin vides ; `LoadFromHexString` les remet à
zéro. Le contenu logique est identique.

---

## 2. Protobuf (`CommonPb.Deck`)

### 2.1 Schéma

```csharp
public sealed class Deck : IMessage<Deck>
{
    public const int UnitsFieldNumber = 1;                 // repeated uint32
    public const int ActiveAbilityGroupsFieldNumber = 2;   // repeated uint32
    public const int EntitlementsFieldNumber = 3;          // repeated Entitlement
}
```

### 2.2 `ToProtoShared()` — VA `0x183CD40A0`

**Rôle** : construire le message commun (unités + capacités), sans droits.

```text
proto = new CommonPb.Deck()
proto.Units.AddRange(_units.Select(u => u.Id))
proto.ActiveAbilityGroups.AddRange(_activeAbilities.Select(a => a.Id))
retourner proto
```

```csharp
public CommonPb.Deck ToProtoShared()
{
    var proto = new CommonPb.Deck();
    foreach (var u in _units) proto.Units.Add(u.Id);
    foreach (var a in _activeAbilities) proto.ActiveAbilityGroups.Add(a.Id);
    return proto;
}
```

### 2.3 `ToProtoRuntime(...)` — VA `0x183CD4180`

**Rôle** : export réseau d'un deck joué ; ajoute les **droits cosmétiques**
équipés et valide chaque slot.

```text
proto = ToProtoShared()
AddCosmeticsEntitlements(cosmetics, ref proto.Entitlements, ...)   // 0x183CC1D30
pour i = 0..7 :
    si !IsValidSlot(_units[i], i, data, account, ...) :
        // slot laissé tel quel mais signalé (le proto reste la source)
retourner proto
```

```csharp
public CommonPb.Deck ToProtoRuntime(StaticGameData data, AccountService account,
                                    Cosmetics cosmetics, bool includeEntitlements)
{
    var proto = ToProtoShared();
    if (includeEntitlements)
        cosmetics.AddCosmeticsEntitlements(proto.Entitlements);

    for (int i = 0; i < DeckSize; i++)
        _ = IsValidSlot(_units[i], i, data, account); // validation/telemetrie

    return proto;
}
```

### 2.4 `ToProtoBuildtime(Cosmetics)` — VA `0x183CD43C0`

**Rôle** : export « build time » (génération de contenu / prévisualisation) ;
utilise `AddCosmeticsEntitlementsBuildTime`.

### 2.5 `FromProto(CommonPb.Deck)` — VA `0x183CD4630`

**Rôle** : reconstruire un `Deck` depuis le réseau.

**Algorithme prouvé** :

```text
si proto == null : Debug.LogWarning("Deck proto is null! Returning null.") ; retourner null
deck = new Deck()
pour i = 0..7 : deck.DeckSlot_i = proto.Units[i] (borné)
si proto.ActiveAbilityGroups.Count > 4 :
    Debug.LogWarning("Deck proto has N active abilities, incompatible with 4 slots!")
pour i = 0..3 : affecter, puis ClearDuplicatesForAbilitySlot(i)
retourner deck
```

```csharp
public static Deck FromProto(CommonPb.Deck proto)
{
    if (proto == null) { Debug.LogWarning("Deck proto is null! Returning null."); return null; }

    var deck = new Deck();
    for (int i = 0; i < DeckSize && i < proto.Units.Count; i++)
        deck.UpdateUnitSlot(i, new IntKey<UnitType>(proto.Units[i]));

    if (proto.ActiveAbilityGroups.Count > ActiveAbilitiesSize)
        Debug.LogWarning($"Deck proto has {proto.ActiveAbilityGroups.Count} active abilities, incompatible with 4 slots!");

    for (int i = 0; i < ActiveAbilitiesSize && i < proto.ActiveAbilityGroups.Count; i++)
        deck.UpdateAbilitySlot(i, new IntKey<ActiveAbilityGroup>(proto.ActiveAbilityGroups[i]));

    return deck;
}
```

### 2.6 `CreateFromSimDeck(SimDeck)` — VA `0x183CD3EE0`

**Rôle** : copier un deck de simulation vers un deck client (8 slots), sans
capacités.

```csharp
public static Deck CreateFromSimDeck(SimDeck simDeck)
{
    var deck = new Deck();
    for (int i = 0; i < DeckSize; i++)
        deck.UpdateUnitSlot(i, new IntKey<UnitType>(simDeck.GetUnitId(i)));
    return deck;
}
```

> Prouvé : le corps appelle `set_DeckSlot0` … `set_DeckSlot7` (VA
> `0x183CD0DE0`…`0x183CD14E0`).

---

## 3. Codes d'erreur et robustesse

| Situation | Comportement retail |
|---|---|
| `proto == null` | warning + `null` |
| `proto.Units.Count > 8` | les 8 premiers, le reste ignoré |
| `proto.ActiveAbilityGroups.Count > 4` | warning, 4 premières |
| code hex `null` | `false` |
| token hex invalide | slot vidé + `false` (+ log si `isDebug`) |
| token absent | slot vidé, pas une erreur |
| deux `_` dans le code | seule la deuxième section est lue |

---

## 4. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183CD51A0 0x183CD4D70
python -u il2cpp_disasm.py 0x183CD40A0 0x183CD4180 0x183CD43C0 0x183CD4630 0x183CD3EE0
```

Attendu :

- `ToHexString` : `AppendFormat("{0:X}")`, `Append('_')`, `Append('-')` ;
- `LoadFromHexString` : `Split('_')`, `Split('-')`, `Convert.ToUInt32(...,16)`,
  `ResetUnitSlot`/`UpdateUnitSlot`.

Test manuel :

```csharp
var d = new Deck();
d.LoadFromHexString("4B-19-14-49-25-C-8-B_9-1");
Debug.Assert(d.ToHexString() == "4B-19-14-49-25-C-8-B_9-1");
```

Voir aussi : [01](01_modele_deck.md), [04](04_persistance_et_compte.md),
`../04_persistance_et_comptes.md` (TOML).