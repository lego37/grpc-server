# 10 — Locale, identité et watermark

## Rôle

Fournir la langue du joueur, son identité Steam (pseudo, SteamID, avatar) et le
watermark anti-fuite affiché en jeu.

## Cartographie

| Élément | Rôle |
|---|---|
| `SteamLocaleSelector` | choix de locale (UI) |
| `SteamUtil` | helpers identité |
| `WatermarkVM` | 8 blocs de couleur + identifiants obfusqués |
| `SteamAPI_ISteamApps_GetCurrentGameLanguage` | export Valve (relayé) |
| `SteamAPI_ISteamUser_GetSteamID` | export Valve (relayé) |
| `SteamAPI_ISteamFriends_GetPersonaName` | export Valve (relayé) |

## Flux

```text
boot -> SteamAPI_Init -> identité (SteamID64, pseudo)
     -> locale = GetCurrentGameLanguage()
WatermarkVM.Refresh -> SteamID64 (hex, obfusqué) -> 8 blocs
```

## Dépendances

- Valve (`steam_api64_o.dll`) pour identité/langue.
- `Localization` (tables TMP) pour les textes.

## Points d'entrée

- `SteamLocaleSelector` pour changer la langue.
- `WatermarkVM` pour le watermark (déjà documenté `ui_menus/14` §5).

## Contraintes

- L'identité vient du **vrai** Steam (pas du proxy).
- La locale suit la langue Steam ; elle peut être forcée par le jeu.

## Exemples techniques

Identité réelle observée : `76561198090297144` (`ilego37`) dans
`Player.log` (`Steam Initialized!`).

## Recette

```powershell
Select-String -Path "$env:TEMP\ba_retail.log" -Pattern 'Steam Initialized'
```

## Limites

Aucune : ce module dépend de Valve et fonctionne tel quel.