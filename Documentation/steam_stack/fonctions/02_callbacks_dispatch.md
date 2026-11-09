# 02 — Dispatch manuel des callbacks

**Côté proxy** : `SteamAPI_ManualDispatch_GetNextCallback` / `FreeLastCallback`
**Côté client** : `InstallEvents` + `b__3_0` / `b__3_1`

## Pourquoi

Le client n'importe **pas** `SteamAPI_RunCallbacks` : il pompe lui-même avec
`SteamAPI_ManualDispatch_GetNextCallback`. Sans callback, l'inventaire et les
définitions ne se chargent jamais.

## Machine à états du proxy

```text
g_synth_stage = 0
GetNextCallback :
  si stage == 0 et pending != 0 : payload = pending ; stage = 1
  si stage == 1 : emettre 4701 (4 o, payload) ; stage = 2 ; return true
  si stage == 2 : emettre 4702 (0 o)          ; stage = 0 ; return true
  sinon : ORIGINAL(GetNextCallback)
FreeLastCallback :
  si notre callback est le dernier servi : ne pas deleger ; sinon ORIGINAL
```

## Pseudo-code

```c
bool SteamAPI_ManualDispatch_GetNextCallback(int32_t pipe, void* msg)
{
    if (!msg) return false;
    if (g_synth_stage == 0) {
        LONG pending = InterlockedExchange(&g_pending_full_update, 0);
        if (pending) { g_payload = (int32_t)pending; g_synth_stage = 1; }
    }
    if (g_synth_stage == 1 || g_synth_stage == 2) {
        int32_t id   = (g_synth_stage == 1) ? 4701 : 4702;
        int32_t size = (g_synth_stage == 1) ? 4 : 0;
        memset(msg, 0, 24);
        ((int32_t*)msg)[0] = pipe;
        ((int32_t*)msg)[1] = id;
        *(void**)((char*)msg + 8) = &g_payload;
        *(int32_t*)((char*)msg + 16) = size;
        g_full_update_last = 1;
        g_synth_stage = (g_synth_stage == 1) ? 2 : 0;
        return true;
    }
    return ORIGINAL(GetNextCallback)(pipe, msg);
}
```

## Côté client

| Callback | Handler | Effet |
|---|---|---|
| 4701 `FullUpdate` | `InventoryUpdated` `0x180A5CD20` | `GetItems` → `InventoryCache` |
| 4702 `DefinitionUpdate` | `b__3_1` `0x180A5EFE0` → `LoadDefinitions` `0x180A5D370` | `EntitlementCache` |

## Limites

- Les deux callbacks sont **indissociables** : 4701 seul laisse la boutique
  vide ; 4702 seul ne débloque rien.
- Le payload de 4701 est un `int32` ; 4702 n'a pas de payload.
- Ne pas émettre 4700 (inutile) ni 4703 (inexistant).

## Preuves

`get_CallbackType` : `0x180AC2F90` (4701), `0x180AC3100` (4702) ;
journal proxy 2026-11-09 (`FullUpdate` puis `DefinitionUpdate`).