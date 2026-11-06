# 03 — Authentification et login Steam

**Rôle** : documenter le chemin d'authentification Steam → front, le contenu du
ticket, la validation serveur et l'émulation.

Preuves : `0x183E3CB70` (`SteamLoginAsync`), `0x183E3CEA0` (`Login`),
`0x180A51C30` (`SteamClient.Init`), protos `FrontPb`.

---

## 1. Chemin réel vs debug

`FrontServerIntegration.Login` (`0x183E3CEA0`) teste
`SteamClient.initialized` (`+0xb8`, champ `[0]`) :

```text
si SteamClient.initialized :
    SteamLoginAsync()
sinon :
    LogWarning("Steam not initialized! ... using debug path...")
    BuildDebugLogin()
```

**C'est le seul interrupteur** : aucun réglage TOML/CLI ne le change.

---

## 2. `SteamLoginAsync` — VA `0x183E3CB70`

```text
ticket = await SteamUser.GetAuthSessionTicketAsync(10.0)
si ticket ne peut être obtenu :
    LogError("SteamLoginAsync: Failed to Get Authentication ticket from Steam!")
    retry avec backoff
requête = SteamLoginRequestData {
    steam_auth_ticket = ticket.Data,     // octets
    player_handle.steam_id = SteamClient.SteamId,
    name = SteamClient.Name,
    ...
}
FrontServerConsumer.steam_login_request(requête)
```

```csharp
private async Task SteamLoginAsync()
{
    var ticket = await SteamUser.GetAuthSessionTicketAsync(10.0);
    if (ticket == null)
    {
        Debug.LogError("SteamLoginAsync: Failed to Get Authentication ticket from Steam!");
        return;
    }

    var req = new SteamLoginRequestData
    {
        steam_auth_ticket = ticket.Data,
        player_handle = new PlayerHandle { steam_id = SteamClient.SteamId, name = SteamClient.Name },
        language = SteamUtils.Language,
        ip_country = SteamUtils.IpCountry
    };
    _front.Send(req);
}
```

Journal aussi observé :

```text
Waiting <n> seconds for Steam Login retry backoff...
Connection changed during steam authentication ticket request - cancel request.
```

---

## 3. Contrat du message

| Élément | Type | Contenu |
|---|---|---|
| `steam_login_request` | `FrontPb.SteamLoginRequestData` | handle + ticket + langue |
| `steam_auth_ticket` | `bytes` | blob Valve opaque |
| `player_handle.steam_id` | `fixed64` | `SteamId` 64 bits |
| réponse | `LoginResponse` | profil, progression, loadout, decks |

`LoginResponse` porte `ProfileData` (decks + `CosmeticLoadout` + progression) et
déclenche `AccountService.LoadProfileData` (voir
[`../cosmetiques/04_persistance_et_compte.md`](../cosmetiques/04_persistance_et_compte.md)
et [`../warpath/README.md`](../warpath/README.md)).

---

## 4. Contenu du ticket

Blob binaire opaque signé par Steam, lié à :

- l'App ID émetteur ;
- l'identité (`steamid`) et éventuellement le propriétaire (`ownersteamid`) ;
- une durée de validité.

Le client ne l'interprète pas : il le transmet.

### 4.1 Trois cas observés

| Cas | Identité | Ticket |
|---|---|---:|
| Steam réel, App ID `480` forcé (shim) | `76561198090297144` | 234 octets |
| Login debug | `76561198000000000` | absent |
| SmartSteamEmu | `76561200028960933` | 0 octet |

---

## 5. Validation côté serveur

```http
GET https://api.steampowered.com/ISteamUserAuth/AuthenticateUserTicket/v1/
    ?key=<publisher_key>&appid=<appid>&ticket=<hex_ticket>
```

Puis :

1. `appid` du ticket == appid attendu ;
2. `steamid` == `player_handle.steam_id` déclaré ;
3. refuser `vacbanned` / `publisherbanned` selon la politique ;
4. lier le ticket à la session (ne pas revalider par message).

**Un ticket émis pour `480` ne valide pas `2820350`.**

---

## 6. Émulation

### 6.1 Côté client (émulateur de DLL)

Un émulateur doit fournir au minimum, pour que le chemin **réel** s'active :

- `SteamAPI_Init`/`SteamAPI_InitSafe` retournant vrai :
- `ISteamUser::GetAuthSessionTicket` (ticket non vide) ;
- `SteamUtils` (langue, pays) ;
- `ISteamInventory` (définitions + items) ;
- `ISteamFriends` (amis, rich presence).

Sans `SteamClient.initialized`, le client prend le chemin debug.

### 6.2 Côté serveur (front)

```python
def handle_steam_login(req):
    # req.steam_auth_ticket, req.player_handle.steam_id, req.name
    assert req.steam_auth_ticket, "ticket manquant"
    # valider via la Web API (ou accepter en test)
    profile = load_profile(req.player_handle.steam_id)
    return LoginResponse(profile=profile)
```

- ne pas exiger `check_client_version` (le client ne l'envoie pas) ;
- accepter un ticket arbitraire en test et journaliser sa taille ;
- servir un `ProfileData` cohérent (decks + cosmétiques + progression).

Voir [`../../serveur/steam_emu/README_FR.md`](../../serveur/steam_emu/README_FR.md).

---

## 7. Pièges

| Piège | Réalité |
|---|---|
| attendre `check_client_version` | le client ne l'envoie pas |
| ticket 0 octet = succès | c'est un échec (SSE) |
| `480` = App ID du jeu | c'est un forçage de test |
| valider le ticket à chaque message | coût inutile, il est lié à la session |
| confondre identité et ticket | `SteamId`/`Name` viennent de `SteamClient`, pas du ticket |
| `SteamClient.initialized` faux | tout le login bascule en debug |

## 8. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E3CB70 0x183E3CEA0
Select-String -Path names_index.tsv -Pattern 'GetAuthSessionTicketAsync'
```

Voir aussi : [`../reseau_et_steam/06_steam_et_relais.md`](../reseau_et_steam/06_steam_et_relais.md).