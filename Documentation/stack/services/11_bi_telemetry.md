# 11 — BI / télémétrie

## Rôle

Émettre les événements de télémétrie (wallet, boutique, options, cosmétiques,
deck, FTUE) vers le front, qui les relaie au backend BI.

## Cartographie

| Élément | VA |
|---|---|
| `SendBISampleClientTelemetry` | `0x183E320C0` |
| `SendBIClientWalletTelemetry` | `0x183E32250` / `0x183E324A0` |
| `BuildNewBIClientWalletTelemetryMessage` | `0x183E32860` |
| `SendBIClientFTUEEventTelemetry` | `0x183E32A10` |
| `DispatchBIClientTelemetryFromReward` | `0x183E32BB0` |
| `SendBIClientWalletBalanceTelemetry` | `0x183E32D00` |
| `SendBIClientErrorEventTelemetry` | `0x183E32F30` |
| `SendBIClientShopErrorEventTelemetry` | `0x183E330D0` |
| `SendBIClientOptionToggleTelemetry` | `0x183E33320` |
| `SendBIClientCosmeticsModifiedTelemetry` | `0x183E33540` |
| `SendBIClientDeckModifiedTelemetry` | `0x183E33A90` |
| `TelemetryDataProvider.Inject` | `0x183E94470` |

Messages : `bi_client_telemetry_pb` (`BusinessIntelligencePb`), enveloppe
`FrontServerConsumer.bi_client_telemetry_notification`.

## Flux

```text
action joueur (achat, option, deck, cosmétique, FTUE)
  -> SendBIClient* (FrontServerIntegration)
     -> bi_client_telemetry_notification  (front)
        -> backend BI
```

Journal réel : `<<< bi_client_telemetry_notification { client_wallet_balance_telemetry {} }`
au login.

## Dépendances

- `TelemetryDataProvider` (injecté au `ServiceManager`).
- `FrontServerIntegration` (canal).
- `BusinessIntelligencePb` (schéma).

## Points d'entrée

| Objectif | Où |
|---|---|
| Voir les événements | `tap_messages.jsonl` (type `bi_client_telemetry_notification`) |
| Les bloquer | `tap_rules.json` (`action: "drop"`) |
| Les modifier | `tap_rules.json` (`merge`) |

## Contraintes

- Envoi **fire-and-forget** : une erreur ne bloque pas le jeu.
- Les messages peuvent être volumineux (wallet + items).
- Aucun accusé de réception n'est attendu.

## Exemples techniques

```text
FrontServerConsumer {
  message_context {}
  bi_client_telemetry_notification { client_wallet_balance_telemetry {} }
}
```

## Recette

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\frontemu'
Get-Content tap_messages.jsonl | Select-String 'bi_client_telemetry_notification' | Select-Object -Last 5
```

## Limites

Le backend BI n'est pas livré ; FrontEmu se contente de journaliser.