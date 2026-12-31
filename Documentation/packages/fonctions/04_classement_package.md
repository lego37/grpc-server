# Classement d'un package

## 1. Contrat

Entrée : un nom d'assembly tiers.
Sortie : un verdict parmi `UTILISÉ (assets)`, `UTILISÉ (code)`, `UTILISÉ
(assets+code)`, `CONFIG`, `ÉDITEUR`, `INDIRECT`, `DÉMO`, `NON UTILISÉ`, avec
les preuves associées.

## 2. Algorithme

```text
fonction classer(assembly):
    # preuve 1 : assets
    n_cls  ← |{classe : attached["asm|classe"] > 0}|
    n_inst ← somme(attached["asm|*"])

    # preuve 2 : code
    types  ← types_de(assembly, il2cpp.json)
    refs   ← {t dans types : t est unique a assembly ET t apparait dans DiffableCs jeu}
    refs_ok ← refs non vides

    si n_cls >= 2 et seulement des classes de config :
        retourner "CONFIG"
    si n_cls >= 1 :
        retourner "UTILISÉ (assets)" + ("+code" si refs_ok)
    si refs_ok :
        retourner "UTILISÉ (code)"
    si attributs editor-only ([Conditional("UNITY_EDITOR")]) ou outil editeur :
        retourner "ÉDITEUR"
    si dependency d'un autre package (ex. Silk.NET.Maths pour Unity) :
        retourner "INDIRECT"
    si prefab de demo/echantillon :
        retourner "DÉMO"
    retourner "NON UTILISÉ"
```

## 3. Détection « config seulement »

Un package de configuration n'a **qu'une** classe posée, et c'est un
`ScriptableObject` global :

| Package | Classe | Signature |
|---|---|---|
| `DOTween` | `DOTweenSettings` | `ScriptableObject` |
| `Sirenix.Serialization.Config` | `GlobalSerializationConfig` | `ScriptableObject` |
| `Bugsnag` | `BugsnagSettingsObject` | `ScriptableObject` |

Seuil : `n_cls == 1` **et** classe de type `Settings`/`Config`.

## 4. Détection « code seulement »

Un package sans `MonoBehaviour` (0 classe `MonoScript` de type composant) ne
peut **jamais** apparaître dans `attached`. Il faut alors la preuve de type :

```text
MEC    -> CoroutineHandle
Tommy  -> TomlTable / TomlNode / TomlArray / TomlString
Steamworks -> SteamId / InventoryDef / AuthTicket / ...
ALINE  -> Drawing.CommandBuilder
```

## 5. Détection « indirect »

Un type ambigu (`Plane`, `Image`) **ne compte pas**. Pour être retenu, le nom
doit être défini par **un seul** assembly (vérifié par `_lot22_whois_type.py`).

`Silk.NET.Maths` n'a aucun type non ambigu cité par le jeu : c'est une
dépendance transitive de `Unity.RenderPipelines` — donc **indirect**.

## 6. Cas limites

| Cas | Traitement |
|---|---|
| classe homonyme dans 2 assemblies | la clé `assembly|classe` tranche ; `attached` est déjà désambiguïsé |
| type cité seulement dans `UnitySourceGeneratedAssemblyMonoScriptTypes_v1.cs` | exclu (fichier généré) |
| attributs (`*Attribute`) | exclus de la preuve code |
| `Directions`, `Draw`, `Stat` | homonymes → écartés |
| 0 type mais assembly compilée | `NON UTILISÉ` (Unity ne strippe pas) |

## 7. Réutilisation

```python
def classer(asm, attached, unique_types, game_text):
    classes = [k.split("|",1)[1] for k in attached
               if k.startswith(asm + "|") and attached[k] > 0]
    inst = sum(attached[k] for k in attached if k.startswith(asm + "|"))
    refs = [t for t in unique_types.get(asm, ()) if t in game_text]
    if not classes and not refs:
        return "NON UTILISE"
    if classes and refs:
        return "UTILISE (assets+code)"
    return "UTILISE (assets)" if classes else "UTILISE (code)"
```