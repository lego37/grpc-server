"""Genere `steam_inventory.txt` pour le proxy Steam (LOT-22/steam).

Sources :
  - **itemdefs reels** : `_steam_itemdefs_real.json`, extrait du **cache Steam**
    (`userdata/<id>/inventorymsgcache/*.cachedmsg`, app **2820350**). Chaque
    itemdef porte `name`, `type`, `tags` (`rarity:<common|rare|epic|legendary>`),
    `price_category`, `exchange`, `bundle`. Source **retail** (serveur Valve).
  - cosmetiques : `_ent_cosmetics.tsv` (`CosmeticDefinition.EntitlementKey`,
    export 2026, valeurs revérifiées dans les bundles retail) ;
  - unites : `UnitDefinition.EntitlementKey` (offset 0x140), lu dans l'export
    2026. Prouve par desassemblage de
    `UnitType.Uncapped.IEntitlementEnforced.GetEntitlement` (`0x183E93ED0` :
    `mov eax, [rax + 0x140]`) et de `AccountService.GetUnitUnlockedFlags`
    (`0x183E2E320` : `SteamInventory.IsOwned([UnitDefinition + 0x140])`).
  - monnaie : `SteamDigitalCurrencyTypeExtensions.ToEntitlement`
    (`0x183E7AC60`, identite) -> `HardCurrency = 2`, `SoftCurrency = 3`.

Format (lu par `relay/shim/src/proxy.c`) :

    # battle-aces-steam-inventory 1
    def <itemdefid> type=item tags=<tags> price_category=<pc> [exchange=<ex>] name=<nom>
    item <itemdefid> <quantite>

Rareté (LOT-26, **mécanisme prouvé** par `EntitlementConfig(InventoryDef)`,
`0x183E74AF0`) : le constructeur lit la propriété `tags` ; il ne décode la
rareté que si `tags` contient la sous-chaîne `rarity` (IndexOfOrdinal
ignoreCase), puis il cherche le nom d'une valeur de `RarityType`
(`None/Common/Rare/Epic/Legendary`) dans `tags`. La propriété `rarity`
elle-même est lue puis ignorée.

**Ordre du menu** : `SelectCosmeticItemComparer` trie par `Owned`, puis
`Rarity`, puis id. Comme les raretés **reelles** sont connues, on sert les
`tags` retail (`rarity:epic`, ...) : le menu est donc groupé par rareté comme en
retail. `RARITY_OVERRIDE` (ou `--rarity-all`) reste disponible en secours.

Usage :
    python -u _steam_inventory_gen.py                 # sur stdout
    python -u _steam_inventory_gen.py --out FILE      # ecrit le fichier
        (UTF-8 sans BOM, fins de ligne LF : le proxy lit des octets ASCII ;
         une redirection PowerShell `>` produirait de l'UTF-16 et le proxy
         chargerait 0 item.)
"""
import glob
import os
import re
import sys

A = os.path.dirname(os.path.abspath(__file__))
TSV = os.path.join(A, "_ent_cosmetics.tsv")
UNITS_TSV = os.path.join(A, "_ent_units.tsv")
UNIT_ROOT = (
    r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject"
    r"\Assets\RGame\ScriptableObject\UnitDefinitions")
YAML_ROOT = (r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject"
             r"\Assets\RGame\ScriptableObject\CosmeticDefinitions")

# entite -> libelle de tag (informatif ; le jeu lit "tags")
TAG = {
    1: "army_color",
    2: "portrait",
    6: "announcer_ingame",
    12: "announcer_menu",
    74: "hq_skin",
    77: "banner",
    78: "emote",
    79: "fatality",
    80: "spray",
    83: "worker_skin",
    42: "army_color",
}

# `EntitlementConfig(InventoryDef)` (0x183E74AF0) derive la rarete en cherchant
# le NOM d'un `RarityType` DANS la propriete `tags` (IndexOfOrdinal ignoreCase) ;
# la propriete `rarity` est lue puis loguee " ignored." et n'est PAS utilisee.
# Preuve (desassemblage) : 0x183E74E60 GetProperty("tags") ; 0x183E74F1E
# IndexOfOrdinal(tags, "rarity") ; 0x183E75143 IndexOfOrdinal(tags, enumName) ;
# 0x183E75153 `mov [r13+0x38], r14d` (ecrit `_rarity`).
RARITY_NAME = {0: "None", 1: "Common", 2: "Rare", 3: "Epic", 4: "Legendary"}

# Valeurs retail des itemdefs Valve : **non livrees** (limite externe). La table
# ci-dessous permet de distinguer des items sans changer le mecanisme. Vide =
# **aucun token `rarity`** -> `_rarity = 0` (None), ce qui preserve l'ordre du
# menu (`SelectCosmeticItemComparer` trie par Owned, puis Rarity, puis id).
RARITY_OVERRIDE = {
    # 137: 4, 139: 4, 146: 3, 152: 3,
}

# `--rarity-all` : force `Common` pour tous (demonstration du mecanisme ; cela
# REORDONNE le menu, puisque le comparateur trie par rarete).
RARITY_ALL = False

# Unites ACHETABLES (reconstruction explicite) : la boutique du deck utilise
# `PurchaseUnitVM` -> `ShopPurchaseItemVM` SC (currency 3) et HC (currency 2),
# donc le MEME chemin `CraftItems` -> `ExchangeItems` que la boutique.
# Preuve du contrat : `PurchaseUnitVM.RefreshViewModel` (0x183D40C80) lit
# `UnitDefinition.EntitlementKey` (+0x140) et pose
# `ItemPurchaseModel(entitlement, currency, 1)` sur `_scPurchaseVM` (+0x60,
# currency 3) et `_hcPurchaseVM` (+0x68, currency 2).
# Les prix retail ne sont pas livres : valeurs de reconstruction.
# entitlement -> (prix Steam, exchange SC/HC)
PURCHASABLE_UNITS = {
    78: ("1;VLV25", "2x25;3x500"),       # Gunbot
    84: ("1;VLV100", "2x120;3x2500"),    # Shocker
    87: ("1;VLV75", "2x75;3x1500"),      # Artillery (deja dans MockShopData)
    114: ("1;VLV50", "2x50;3x1000"),     # MissileBot
    118: ("1;VLV50", "2x40;3x750"),      # Wasp
}

# Entitlements de monnaie (ToEntitlement est l'identite) : montant symbolique.
CURRENCY = {2: 100000, 3: 100000}

# Entitlements references par `MockShopData.asset` (boutique mock du build) mais
# absents de tout asset (ni cosmetique ni unite). Sans def, `EntitlementVM`
# (0x183B6DA70) prend la branche "config introuvable" et vide la carte.
#
# Pour que l'ecran soit UTILISABLE on les sert comme `type=Bundle` :
#   - `RewardItemVM.RefreshViewModel` (0x183D415C0) teste `EntitlementType`
#     (`EntitlementConfig+0x3c`) : `1 == Bundle` -> `HandleBundleType`
#     (0x183D41EF0), qui assigne un `BundlePreviewModel` et affiche le contenu.
#     La branche `type=Item` exigerait un `CosmeticItemModel`/`UnitModel`
#     (switch sur `EntitlementItemType`, 0x183D41D0B) qu'un id absent des
#     assets ne peut pas fournir : la carte restait vide.
#   - contenu = monnaie REELLE (2 = Ace Points/HC, 3 = War Credits/SC),
#     resolue par `EntitlementConfig` et rendue par `CurrencyPreviewModel`.
#   - `exchange` = recette SC/HC : alimente `EntitlementConfig` (+0x30 SC,
#     +0x34 HC) lu par `EntitlementVM`, et `ShopPurchaseItemVM` ->
#     `SteamInventory.CraftItems` (0x183E84D10) -> `ExchangeItems` du proxy.
#   - `price_category` = prix Steam (argent reel -> `StartPurchase`).
#
# Reconstruction EXPLICITE (ces ids n'ont aucune valeur retail) ; le mecanisme,
# lui, est prouve par desassemblage. Format : (nom, contenu, exchange, prix, tags).
MOCK_SHOP = {
    12: ("Ace Points - Starter", "2x50", "3x2000", "1;VLV100", "rarity:rare"),
    13: ("Ace Points - Standard", "2x150", "3x6000", "1;VLV250", "rarity:epic"),
    14: ("Ace Points - Premium", "2x400", "3x15000", "1;VLV500",
         "rarity:legendary"),
    25: ("War Credits Cache", "3x5000", "2x50", "1;VLV50", "rarity:common"),
}

# --- itemdefs reels (cache Steam, app 2820350) ----------------------------
REAL_JSON = os.path.join(A, "_steam_itemdefs_real.json")

# itemdefs `bundle` reels a servir (resolubles, non possedes).
REAL_BUNDLES = ("8", "9", "10", "11", "126", "127", "128",
                "129", "130", "157", "158", "159")


def load_real():
    import json
    try:
        with open(REAL_JSON, encoding="utf-8") as f:
            return json.load(f)["itemdefs"]
    except (OSError, ValueError, KeyError):
        return {}


REAL = load_real()


def sanitize(value):
    """Rend une valeur d'itemdef compatible avec le parseur `cle=valeur`."""
    if not value:
        return ""
    return re.sub(r"\s+", "_", str(value).strip())


def real(ent):
    return REAL.get(str(ent)) or {}


def render_def(ent, kind, tags, r, name):
    """Ligne `def` avec proprietes reelles (price_category, exchange, bundle)."""
    parts = ["def", str(ent), "type=%s" % kind, "tags=%s" % (tags or kind)]
    pc = r.get("price_category")
    parts.append("price_category=%s" % (pc if pc else "None"))
    ex = r.get("exchange")
    if ex:
        parts.append("exchange=%s" % sanitize(ex))
    bd = r.get("bundle")
    if bd:
        parts.append("bundle=%s" % sanitize(bd))
    parts.append("name=%s" % (sanitize(name) or ("Item_%s" % ent)))
    return " ".join(parts)


def rarity_of(dev_name):
    """Lit `ExplicitRarity` dans l'export 2026 (fallback 1)."""
    for dirpath, _dn, fn in os.walk(YAML_ROOT):
        for f in fn:
            if not f.endswith(".asset"):
                continue
            p = os.path.join(dirpath, f)
            t = open(p, encoding="utf-8", errors="replace").read()
            m = re.search(r"_devName:\s*(.*)", t)
            if m and m.group(1).strip() == dev_name:
                r = re.search(r"<ExplicitRarity>k__BackingField:\s*(-?\d+)", t)
                return int(r.group(1)) if r else 1
    return 1


def unit_rows(root=UNIT_ROOT):
    """(nom, entitlement, unitType) des `UnitDefinition`."""
    rows = []
    for p in sorted(glob.glob(os.path.join(root, "**", "*.asset"),
                              recursive=True)):
        t = open(p, encoding="utf-8", errors="replace").read()
        ent = re.search(r"EntitlementKey:\s*\n\s*_id:\s*(-?\d+)", t)
        ut = re.search(r"UnitType:\s*\n\s*_id:\s*(-?\d+)", t)
        name = re.search(r"m_Name:\s*(.*)", t)
        rows.append((name.group(1).strip() if name else os.path.basename(p),
                     int(ent.group(1)) if ent else 0,
                     int(ut.group(1)) if ut else 0))
    return rows


def render():
    """Retourne le contenu complet du fichier d'inventaire."""
    lines = []
    seen = set()

    # ---- cosmetiques ------------------------------------------------------
    for l in open(TSV, encoding="utf-8"):
        if l.startswith("#"):
            continue
        p = l.rstrip().split("\t")
        if len(p) != 4:
            continue
        path, dev, label, ent = p
        if ent in ("None", "0") or int(ent) in seen:
            continue
        ent = int(ent)
        seen.add(ent)
        r = real(ent)
        rank = RARITY_OVERRIDE.get(ent)
        if RARITY_ALL and rank is None:
            rank = 1
        rar_tag = ("rarity_%s" % RARITY_NAME[rank]) if (
            rank is not None and 0 <= rank <= 4) else None
        tags = r.get("tags") or rar_tag or TAG.get(int(label), "cosmetic")
        name = r.get("name") or dev
        lines.append(render_def(ent, "item", tags, r, name))
        lines.append("item %d 1" % ent)

    # ---- unites ----------------------------------------------------------
    units = unit_rows()
    nz_units = [(n, e, u) for (n, e, u) in units if e != 0]
    with open(UNITS_TSV, "w", encoding="utf-8", newline="\n") as f:
        f.write("# UnitDefinition\tUnitType\tEntitlementKey\n")
        for n, e, u in units:
            f.write("%s\t%d\t%d\n" % (n, u, e))
    for name, ent, _ut in nz_units:
        if ent in seen:
            continue
        seen.add(ent)
        r = real(ent)
        purchasable = PURCHASABLE_UNITS.get(ent)
        if purchasable:
            price, exchange = purchasable
            r = dict(r)
            r["price_category"] = price
            r["exchange"] = exchange
            lines.append(render_def(ent, "item", r.get("tags") or "unit", r,
                                    r.get("name") or name))
            # PAS de ligne `item` : l'unite s'achete (SC/HC) dans l'editeur.
        else:
            lines.append(render_def(ent, "item", r.get("tags") or "unit", r,
                                    r.get("name") or name))
            lines.append("item %d 1" % ent)

    # ---- monnaie ---------------------------------------------------------
    for ent, qty in sorted(CURRENCY.items()):
        if ent in seen:
            continue
        seen.add(ent)
        r = real(ent)
        lines.append(render_def(ent, "item", r.get("tags") or "currency", r,
                                r.get("name") or ("Currency_%d" % ent)))
        lines.append("item %d %d" % (ent, qty))

    # ---- boutique mock (bundles de monnaie : def seule, non possedes) -----
    for ent, (name, bundle, exchange, price, tags) in sorted(
            MOCK_SHOP.items()):
        if ent in seen:
            continue
        seen.add(ent)
        r = {"name": name, "bundle": bundle, "exchange": exchange,
             "price_category": price, "tags": tags}
        lines.append(render_def(ent, "bundle", tags, r, name))

    # ---- bundles reels (def seule : resolubles, non possedes) -------------
    for bid in REAL_BUNDLES:
        if bid in seen:
            continue
        r = real(bid)
        if not r:
            continue
        seen.add(bid)
        lines.append(render_def(bid, "bundle", r.get("tags") or "bundle",
                                r, r.get("name")))

    out = ["# battle-aces-steam-inventory 1"]
    out.append("# sources : itemdefs reels (cache Steam app 2820350) + "
               "EntitlementKey assets -> %d itemdef(s)" % len(seen))
    out.extend(lines)
    out.append("# %d itemdef(s)" % len(seen))
    return "\n".join(out) + "\n"


def main():
    global RARITY_ALL
    if "--rarity-all" in sys.argv:
        RARITY_ALL = True
    out_path = None
    if "--out" in sys.argv:
        out_path = sys.argv[sys.argv.index("--out") + 1]
    text = render()
    if out_path:
        with open(out_path, "w", encoding="utf-8", newline="\n") as f:
            f.write(text)
        sys.stderr.write("wrote %s (%d octets)\n" % (out_path, len(text)))
    else:
        sys.stdout.write(text)


if __name__ == "__main__":
    main()
