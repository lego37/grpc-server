# -*- coding: utf-8 -*-
"""Test hors-ligne du proxy steam_api64 (LOT-25 achat/consommation, LOT-26 rarete).

Charge la DLL construite (`relay/shim/build/steam_api64.dll`) par ctypes et
appelle les exports plats de l'inventaire. Aucun Steam ni jeu requis : les
overrides sont autonomes et `inventory_ensure()` lit `steam_inventory.txt`.

Usage :
    python -u smoke_steam_inventory.py [chemin_steam_inventory.txt]
"""
import ctypes
import os
import sys

DLL = r"E:\Battle Aces (Beta)\relay\shim\build\steam_api64.dll"
ARGS = [a for a in sys.argv[1:] if not a.startswith("--")]
EXPECT_RARITY = "--expect-rarity" in sys.argv
INV = (ARGS[0] if ARGS else
       r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data"
       r"\Plugins\x86_64\steam_inventory.txt")


class ItemDetails(ctypes.Structure):
    _fields_ = [("itemId", ctypes.c_uint64),
                ("definition", ctypes.c_int32),
                ("quantity", ctypes.c_uint16),
                ("flags", ctypes.c_uint16)]


def bind(lib):
    lib.SteamAPI_ISteamInventory_GetAllItems.argtypes = [
        ctypes.c_void_p, ctypes.POINTER(ctypes.c_int32)]
    lib.SteamAPI_ISteamInventory_GetAllItems.restype = ctypes.c_bool
    lib.SteamAPI_ISteamInventory_GetResultStatus.argtypes = [
        ctypes.c_void_p, ctypes.c_int32]
    lib.SteamAPI_ISteamInventory_GetResultStatus.restype = ctypes.c_int
    lib.SteamAPI_ISteamInventory_GetResultItems.argtypes = [
        ctypes.c_void_p, ctypes.c_int32, ctypes.c_void_p,
        ctypes.POINTER(ctypes.c_uint32)]
    lib.SteamAPI_ISteamInventory_GetResultItems.restype = ctypes.c_bool
    lib.SteamAPI_ISteamInventory_StartPurchase.argtypes = [
        ctypes.c_void_p, ctypes.POINTER(ctypes.c_int32),
        ctypes.POINTER(ctypes.c_uint32), ctypes.c_uint32,
        ctypes.POINTER(ctypes.c_int32)]
    lib.SteamAPI_ISteamInventory_StartPurchase.restype = ctypes.c_bool
    lib.SteamAPI_ISteamInventory_ConsumeItem.argtypes = [
        ctypes.c_void_p, ctypes.POINTER(ctypes.c_int32),
        ctypes.c_uint64, ctypes.c_uint32]
    lib.SteamAPI_ISteamInventory_ConsumeItem.restype = ctypes.c_bool
    lib.SteamAPI_ISteamInventory_GetItemDefinitionProperty.argtypes = [
        ctypes.c_void_p, ctypes.c_int32, ctypes.c_char_p,
        ctypes.c_char_p, ctypes.POINTER(ctypes.c_uint32)]
    lib.SteamAPI_ISteamInventory_GetItemDefinitionProperty.restype = \
        ctypes.c_bool


def snapshot(lib):
    """Retourne {definition: quantity} de l'inventaire courant."""
    handle = ctypes.c_int32(0)
    assert lib.SteamAPI_ISteamInventory_GetAllItems(None, ctypes.byref(handle))
    assert lib.SteamAPI_ISteamInventory_GetResultStatus(None, handle.value) == 1
    count = ctypes.c_uint32(0)
    assert lib.SteamAPI_ISteamInventory_GetResultItems(
        None, handle.value, None, ctypes.byref(count))
    arr = (ItemDetails * count.value)()
    n = ctypes.c_uint32(count.value)
    assert lib.SteamAPI_ISteamInventory_GetResultItems(
        None, handle.value, arr, ctypes.byref(n))
    return {arr[i].definition: (arr[i].quantity, arr[i].itemId)
            for i in range(n.value)}


def prop(lib, definition, name):
    size = ctypes.c_uint32(0)
    lib.SteamAPI_ISteamInventory_GetItemDefinitionProperty(
        None, definition, name.encode(), None, ctypes.byref(size))
    buf = ctypes.create_string_buffer(size.value)
    size2 = ctypes.c_uint32(size.value)
    ok = lib.SteamAPI_ISteamInventory_GetItemDefinitionProperty(
        None, definition, name.encode(), buf, ctypes.byref(size2))
    return buf.value.decode("utf-8", "replace") if ok else None


def main():
    if not os.path.isfile(DLL):
        print("ABSENT:", DLL)
        return 2
    os.environ["BA_RELAY_INVENTORY"] = INV
    lib = ctypes.CDLL(DLL)
    bind(lib)
    print("inventaire :", INV)

    before = snapshot(lib)
    print("items avant :", len(before))
    assert before, "inventaire vide"

    # LOT-26 : mécanisme de rareté (token `rarity` + nom de RarityType).
    sample_defs = sorted(before)[:30]
    tags_map = {d: prop(lib, d, "tags") for d in sample_defs}
    print("tags(exemples) =", list(tags_map.items())[:3])
    if EXPECT_RARITY:
        with_rarity = [d for d, t in tags_map.items()
                       if t and "rarity" in t.lower()]
        assert with_rarity, "aucun token 'rarity' dans les 30 premiers defs"
        d = with_rarity[0]
        t = tags_map[d]
        assert any(n.lower() in t.lower()
                   for n in ("common", "rare", "epic", "legendary")), \
            "nom de RarityType absent des tags"
        print("LOT-26 : token rarity present et valide (def %d -> %r)" % (d, t))
    else:
        with_rarity = [d for d, t in tags_map.items()
                       if t and "rarity" in t.lower()]
        assert not with_rarity, \
            "token rarity inattendu (defaut = None pour preserver l'ordre)"
        print("LOT-26 : aucun token rarity (defaut = None, ordre preserve)")

    # LOT-25 : achat d'un itemdef absent (12 = MockShop_12), puis consommation.
    buy = 12
    assert buy not in before, "l'item de test est deja possede"
    h = ctypes.c_int32(0)
    defs = (ctypes.c_int32 * 1)(buy)
    qtys = (ctypes.c_uint32 * 1)(1)
    assert lib.SteamAPI_ISteamInventory_StartPurchase(
        None, defs, qtys, 1, ctypes.byref(h))
    after_buy = snapshot(lib)
    print("apres achat :", len(after_buy), "def 12 ->",
          after_buy.get(buy))
    assert buy in after_buy, "StartPurchase n'a pas ajoute l'item"
    assert len(after_buy) == len(before) + 1

    inst = after_buy[buy][1]
    assert lib.SteamAPI_ISteamInventory_ConsumeItem(
        None, ctypes.byref(h), ctypes.c_uint64(inst), 1)
    after_consume = snapshot(lib)
    print("apres consommation :", len(after_consume), "def 12 ->",
          after_consume.get(buy))
    assert buy not in after_consume, "ConsumeItem n'a pas retire l'item"
    assert len(after_consume) == len(before)

    print("OK : LOT-25 (achat/consommation) + LOT-26 (tags rarity) verifies")
    return 0


if __name__ == "__main__":
    sys.exit(main())