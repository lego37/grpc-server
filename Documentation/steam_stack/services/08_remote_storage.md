# 08 — Remote Storage (Steam Cloud)

## Rôle

Synchroniser les fichiers de sauvegarde du joueur (deck, profil, réglages) via
`ISteamRemoteStorage`, et exposer une abstraction de fichier au jeu.

## Cartographie

| Élément | Rôle |
|---|---|
| `UncappedSteamRemoteStorageSync` | orchestrateur de synchro |
| `ISteamRemoteFileDataAccessor` | abstraction lecture/écriture |
| `SteamRemoteFile` | fichier (nom, taille, contenu) |
| `FileStorage` | accès disque local |
| `SteamAPI_ISteamRemoteStorage_*` | exports Valve (non surchargés par le proxy) |

Détail et VAs : [`../../steam/08_remote_storage.md`](../../steam/08_remote_storage.md).

## Flux

```text
boot -> UncappedSteamRemoteStorageSync
  -> list remote files
  -> compare (timestamp/taille) avec FileStorage
  -> download si distant plus récent / upload sinon
  -> expose les fichiers au jeu
```

## Dépendances

- API Valve `ISteamRemoteStorage` (le proxy **relaie** ces exports vers
  `steam_api64_o.dll`).
- Système de fichiers local (`FileStorage`).

## Points d'entrée

- Ajouter un fichier synchronisé : côté jeu (`RemoteStorage`).
- Simuler un Cloud : surcharger les exports `ISteamRemoteStorage_*` dans le
  proxy (non fait aujourd'hui).

## Contraintes

- Non intercepté par le proxy : le comportement dépend du vrai Steam.
- La sauvegarde de deck locale (`LocalDeckStorage`) existe **en parallèle**.

## Exemples techniques

Format de sauvegarde du deck : JSON `{SelectedDeck, Decks}` dans
`[account] decks` du TOML (voir `deck_unite/04`).

## Recette

```powershell
Get-ChildItem "$env:USERPROFILE\AppData\LocalLow\Uncapped Games\Battle Aces" -Recurse
```

## Limites

Aucun pont Cloud local n'est implémenté : hors périmètre du pont d'inventaire.