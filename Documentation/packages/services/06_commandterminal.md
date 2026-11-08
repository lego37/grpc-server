# CommandTerminal

**Identité** : **Command Terminal** (`CommandTerminal.dll`, 7 classes
`MonoScript`, 617 méthodes) — **prouvé** (assets + code).
**Sources** : `Assets/Plugins/CommandTerminal.dll` ; bundle `8e675ab2…` ;
`DiffableCs/CommandTerminal/**`.

## 1. Rôle et frontière

Console de **commandes texte** in-game (autocomplétion, historique, log) pour
le debug et les opérations d'administration. Le package **possède** l'UI de
console, le parseur d'arguments (`CommandArg`) et le registre de commandes ; il
**ne possède pas** les commandes elles-mêmes (fournies par le jeu).

## 2. Cartographie

### 2.1 Classes

| Type | Rôle |
|---|---|
| `Terminal : MonoBehaviour` | console (état, input, historique, log) — **1 instance posée** |
| `CommandArg` (struct) | argument parsé (`String`, `Int`, `Float`, `Bool`, `Long`) |
| `CommandShell` | parseur de ligne → commande + args |
| `CommandLog` / `LogItem` / `TerminalLogType` | journal |
| `CommandHistory` | historique ↑/↓ |
| `CommandAutocomplete` | complétion |
| `RegisterCommandAttribute` | `[RegisterCommand]` sur une méthode statique |
| `BuiltinCommands` | `help`, `clear`, … |

### 2.2 Emplacement

| Bundle | `AssetBundle.name` | Détail |
|---|---|---|
| `8e675ab2882c5c16dacec2b050003038.bundle` | `cdc943fcab2a5cc156afa2faed61ff6a.bundle` | bundle de **scène** (`PreloadData`, `Camera`, `Light`, `RenderSettings`, `Canvas`), `GameObject` racine **`RGame`** → `Terminal` |

## 3. Flux d'exécution

```
Terminal.Init()                (au demarrage de la scene)
  -> CommandShell + CommandLog + CommandHistory + CommandAutocomplete
  -> decouvre les methodes [RegisterCommand] (reflection)
Terminal.ToggleState(state)    (touche ` par defaut)
  -> ouvre/ferme la console
  -> input -> CommandShell.Parse -> invoke la methode statique
  -> Terminal.Log(...) affiche le resultat
```

Commandes du **jeu** (prouvées) : `RGame/Uncapped/BattlerCommand.cs`,
`RGame/Uncapped/ClientDeckSelector.cs` (paramètres `CommandArg`) ;
`RGame/Uncapped/TerminalEventHandler.cs` et `RGameSingleton.cs` référencent
`Terminal`.

## 4. Dépendances

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `Terminal.Init` | `UnityEngine.UI`, `Input` | — | console prête |
| `CommandShell.Parse` | `Terminal` | ligne + `RegisterCommand` | appel de commande |
| `CommandArg.Int/Float/Bool` | `System` | texte | valeur typée |
| `Terminal.Log` | `UnityEngine` | format + args | entrée de log |

## 5. Points d'entrée

| Objectif | Où |
|---|---|
| ajouter une commande | méthode statique `[RegisterCommand("nom", Help=…, MinArgCount=…)]` |
| ajouter une commande runtime | `Terminal.AddAutoCompleteCommand(nom, Action<CommandArg[]>)` |
| loguer | `Terminal.Log(format, args)` |
| changer l'état | `Terminal.SetState(TerminalState)` / `ToggleState` |

## 6. Contraintes

- `[RegisterCommand]` ne s'applique qu'à des **méthodes statiques**
  (`AttributeUsage(Method)`).
- `CommandArg.Int/Float/Bool/Long` parsent le texte ; une valeur invalide lève
  ou renvoie 0 selon le getter.
- Un seul `Terminal` actif (`m_instance`), posé sur le `GameObject` `RGame`.
- Le terminal est **dans le build retail** (pas `#if UNITY_EDITOR`).

## 7. Exemples techniques

```csharp
using CommandTerminal;

public static class MesCommandes
{
    [RegisterCommand("give_gold",
        Help  = "Ajoute de l'or (debug)",
        Hint  = "<montant>",
        MinArgCount = 1, MaxArgCount = 1)]
    private static void GiveGold(CommandArg[] args)
    {
        int amount = args[0].Int;
        Terminal.Log("gold +{0}", amount);
        // ... action de jeu
    }
}

// Commande dynamique (sans attribut)
Terminal.AddAutoCompleteCommand("quit_game",
    args => Application.Quit());
```

## 8. Recettes

```powershell
python -u _lot22_locations.py CommandTerminal
python -u _lot22_asm_refs.py CommandTerminal
python -u find_group.py "CommandTerminal/Terminal" | Select-Object -Last 1
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `Terminal` posé sur `RGame` (bundle de scène `8e675ab2…`) | **prouvé** | `_lot22_locations.txt` + types d'objets du bundle |
| `CommandArg` référencé par `BattlerCommand`, `ClientDeckSelector` | **prouvé** | `_lot22_asm_refs.txt` |
| `Terminal` référencé par `RGameSingleton`, `TerminalEventHandler` | **prouvé** | idem |
| API `[RegisterCommand]` | **prouvé** | `DiffableCs/CommandTerminal/**` |

**État** : complet.