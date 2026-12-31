"""Patche relay/shim/src/proxy.c + overrides.txt pour le pont ISteamInventory.

Ajoute :
  - l'etat `g_inventory_path` + le bloc de config (env/INI/defaut) ;
  - la section "Steam inventory" (parsing + resultats + itemdefs) ;
  - les overrides `SteamAPI_ISteamInventory_*`.

Usage : python -u _shim_inventory_patch.py [--revert]
"""
import os
import sys

SHIM = r"E:\Battle Aces (Beta)\relay\shim"
PROXY = os.path.join(SHIM, "src", "proxy.c")
OVR = os.path.join(SHIM, "src", "overrides.txt")

MARK = "/* @@INVENTORY-SECTION@@ */"

SECTION = MARK + """
/* ------------------------------------------------------------------------- */
/* Steam inventory                                                           */
/* ------------------------------------------------------------------------- */

#define INVENTORY_MAX_ITEMS  1024
#define INVENTORY_MAX_DEFS   1024
#define INVENTORY_MAX_PROPS  12
#define INVENTORY_MAX_HANDLE 256

typedef struct {
    uint64_t instance;
    int32_t definition;
    uint16_t quantity;
    uint16_t flags;
} inventory_item_t;

typedef struct {
    char key[48];
    char value[192];
} inventory_prop_t;

typedef struct {
    int32_t definition;
    inventory_prop_t props[INVENTORY_MAX_PROPS];
    int prop_count;
} inventory_def_t;

/* ABI layout of SteamItemDetails_t (part of the Steamworks ABI). */
typedef struct {
    uint64_t itemId;
    int32_t definition;
    uint16_t quantity;
    uint16_t flags;
} inventory_item_details_t;

typedef char proxy_item_details_size_check[
    (sizeof(inventory_item_details_t) == 16) ? 1 : -1];

static SRWLOCK g_inventory_lock = SRWLOCK_INIT;
static inventory_item_t g_inventory_items[INVENTORY_MAX_ITEMS];
static int g_inventory_item_count;
static inventory_def_t g_inventory_defs[INVENTORY_MAX_DEFS];
static int g_inventory_def_count;
static LONG g_inventory_handles[INVENTORY_MAX_HANDLE];
static int g_inventory_handle_next;
static LONG g_inventory_serial = 1;
static int g_inventory_loaded;
static int g_inventory_status_logs;
static int g_inventory_prop_logs;
static LONG g_pending_full_update;   /* handle a annoncer par callback */
static int g_full_update_last;       /* notre callback est le dernier servi */
static int g_synth_stage;            /* 0 rien, 1 full update, 2 def update */
static int32_t g_full_update_payload[2];

static int inv_parse_i32(const char** cursor, int32_t* out)
{
    const char* p = *cursor;
    long value = 0;
    int digits = 0;
    int negative = 0;

    while (*p == ' ' || *p == '\\t')
        p++;
    if (*p == '-') {
        negative = 1;
        p++;
    }
    while (*p >= '0' && *p <= '9') {
        value = value * 10 + (*p - '0');
        digits++;
        p++;
        if (digits > 9)
            break;
    }
    if (digits == 0)
        return 0;
    *out = (int32_t)(negative ? -value : value);
    *cursor = p;
    return 1;
}

static void inv_copy(char* destination, size_t capacity, const char* source,
                     size_t length)
{
    if (capacity == 0)
        return;
    if (length >= capacity)
        length = capacity - 1;
    memcpy(destination, source, length);
    destination[length] = '\\0';
}

static inventory_def_t* inv_ensure_def(int32_t definition)
{
    int index;

    for (index = 0; index < g_inventory_def_count; index++) {
        if (g_inventory_defs[index].definition == definition)
            return &g_inventory_defs[index];
    }
    if (g_inventory_def_count >= INVENTORY_MAX_DEFS)
        return NULL;
    index = g_inventory_def_count++;
    memset(&g_inventory_defs[index], 0, sizeof(g_inventory_defs[index]));
    g_inventory_defs[index].definition = definition;
    return &g_inventory_defs[index];
}

static void inv_add_prop(inventory_def_t* def, const char* key, size_t klen,
                         const char* value, size_t vlen)
{
    int slot;

    if (def == NULL || def->prop_count >= INVENTORY_MAX_PROPS)
        return;
    slot = def->prop_count++;
    inv_copy(def->props[slot].key, sizeof(def->props[slot].key), key, klen);
    inv_copy(def->props[slot].value, sizeof(def->props[slot].value), value, vlen);
}

static const char* inv_find_prop(const inventory_def_t* def, const char* key)
{
    int slot;

    if (def == NULL)
        return NULL;
    for (slot = 0; slot < def->prop_count; slot++) {
        if (_stricmp(def->props[slot].key, key) == 0)
            return def->props[slot].value;
    }
    return NULL;
}

static const inventory_def_t* inv_find_def(int32_t definition)
{
    int index;

    for (index = 0; index < g_inventory_def_count; index++) {
        if (g_inventory_defs[index].definition == definition)
            return &g_inventory_defs[index];
    }
    return NULL;
}

/* Analyse une ligne `def <id> cle=valeur ...` ou `item <id> <quantite>`. */
static void inv_parse_line(char* line)
{
    const char* cursor = line;

    if (strncmp(line, "def ", 4) == 0) {
        int32_t definition = 0;
        inventory_def_t* def;

        cursor = line + 4;
        if (!inv_parse_i32(&cursor, &definition))
            return;
        def = inv_ensure_def(definition);
        for (;;) {
            const char* key;
            const char* value;
            size_t klen;
            size_t vlen;

            while (*cursor == ' ' || *cursor == '\\t')
                cursor++;
            if (*cursor == '\\0')
                break;
            key = cursor;
            while (*cursor != '\\0' && *cursor != '=' && *cursor != ' ' &&
                   *cursor != '\\t')
                cursor++;
            klen = (size_t)(cursor - key);
            if (*cursor != '=') {
                while (*cursor != '\\0' && *cursor != ' ' && *cursor != '\\t')
                    cursor++;
                continue;
            }
            cursor++;
            value = cursor;
            while (*cursor != '\\0' && *cursor != ' ' && *cursor != '\\t')
                cursor++;
            vlen = (size_t)(cursor - value);
            inv_add_prop(def, key, klen, value, vlen);
            if (*cursor == '\\0')
                break;
        }
        return;
    }

    if (strncmp(line, "item ", 5) == 0) {
        int32_t definition = 0;
        int32_t quantity = 1;

        cursor = line + 5;
        if (!inv_parse_i32(&cursor, &definition))
            return;
        inv_parse_i32(&cursor, &quantity);
        if (quantity <= 0)
            quantity = 1;
        if (quantity > 0xFFFF)
            quantity = 0xFFFF;
        if (g_inventory_item_count < INVENTORY_MAX_ITEMS) {
            inventory_item_t* item = &g_inventory_items[g_inventory_item_count++];
            memset(item, 0, sizeof(*item));
            item->instance = 0xBA00000000000000ull | (uint64_t)(uint32_t)definition;
            item->definition = definition;
            item->quantity = (uint16_t)quantity;
        }
        return;
    }
}

static void inventory_load(void)
{
    DWORD size = 0;
    char* data;
    char* cursor;

    AcquireSRWLockExclusive(&g_inventory_lock);
    g_inventory_item_count = 0;
    g_inventory_def_count = 0;
    g_inventory_handle_next = 0;
    memset(g_inventory_handles, 0, sizeof(g_inventory_handles));
    g_inventory_loaded = 1;

    data = read_file_bytes(g_inventory_path, &size);
    if (data == NULL) {
        ReleaseSRWLockExclusive(&g_inventory_lock);
        log_message(LOG_INFO, "inventory file absent; empty (%ls)",
                    g_inventory_path);
        return;
    }

    cursor = data;
    if ((unsigned char)cursor[0] == 0xEF && (unsigned char)cursor[1] == 0xBB &&
        (unsigned char)cursor[2] == 0xBF)
        cursor += 3;

    while (*cursor != '\\0') {
        char* line = cursor;
        char* newline = strchr(cursor, '\\n');
        size_t length;

        if (newline != NULL) {
            *newline = '\\0';
            cursor = newline + 1;
        } else {
            cursor += strlen(cursor);
        }
        length = strlen(line);
        if (length > 0 && line[length - 1] == '\\r')
            line[length - 1] = '\\0';
        if (line[0] == '\\0' || line[0] == '#')
            continue;
        inv_parse_line(line);
    }
    HeapFree(GetProcessHeap(), 0, data);

    log_message(LOG_INFO, "inventory loaded: %d item(s), %d itemdef(s) (%ls)",
                g_inventory_item_count, g_inventory_def_count,
                g_inventory_path);
    ReleaseSRWLockExclusive(&g_inventory_lock);
}

static void inventory_ensure(void)
{
    if (!g_inventory_loaded)
        inventory_load();
}

/* Alloue un handle de resultat valide. */
static int32_t inventory_new_handle(void)
{
    int32_t handle = (int32_t)InterlockedIncrement(&g_inventory_serial);

    g_inventory_handles[g_inventory_handle_next] = handle;
    g_inventory_handle_next =
        (g_inventory_handle_next + 1) % INVENTORY_MAX_HANDLE;
    return handle;
}

static int inventory_handle_valid(int32_t handle)
{
    int index;

    for (index = 0; index < INVENTORY_MAX_HANDLE; index++) {
        if (g_inventory_handles[index] == handle)
            return 1;
    }
    return 0;
}

static void inventory_destroy_handle(int32_t handle)
{
    int index;

    for (index = 0; index < INVENTORY_MAX_HANDLE; index++) {
        if (g_inventory_handles[index] == handle)
            g_inventory_handles[index] = 0;
    }
}

/* ------------------------------------------------------------------------- */
/* LOT-25 : mutation de l'inventaire (achat / craft / generate)              */
/* ------------------------------------------------------------------------- */

/* Ajoute `quantity` de `definition` (fusionne avec l'item existant).
 * Retourne l'instance id, 0 si plein. Le verrou exclusif doit etre tenu. */
static uint64_t inventory_add_item_locked(int32_t definition,
                                          uint16_t quantity)
{
    int index;
    inventory_item_t* item;

    if (quantity == 0)
        quantity = 1;
    for (index = 0; index < g_inventory_item_count; index++) {
        if (g_inventory_items[index].definition == definition) {
            uint32_t total = (uint32_t)g_inventory_items[index].quantity +
                             (uint32_t)quantity;
            if (total > 0xFFFF)
                total = 0xFFFF;
            g_inventory_items[index].quantity = (uint16_t)total;
            return g_inventory_items[index].instance;
        }
    }
    if (g_inventory_item_count >= INVENTORY_MAX_ITEMS)
        return 0;
    item = &g_inventory_items[g_inventory_item_count];
    memset(item, 0, sizeof(*item));
    item->instance = 0xBA00000000000000ull |
                     ((uint64_t)(uint32_t)definition << 16) |
                     (uint64_t)(uint16_t)(g_inventory_item_count + 1);
    item->definition = definition;
    item->quantity = quantity;
    g_inventory_item_count++;
    return item->instance;
}

/* Retire `quantity` d'une instance ; retourne 1 si trouvee. */
static int inventory_consume_instance_locked(uint64_t instance,
                                             uint32_t quantity)
{
    int index;

    for (index = 0; index < g_inventory_item_count; index++) {
        if (g_inventory_items[index].instance != instance)
            continue;
        if (quantity == 0 || quantity >= g_inventory_items[index].quantity) {
            g_inventory_item_count--;
            g_inventory_items[index] = g_inventory_items[g_inventory_item_count];
        } else {
            g_inventory_items[index].quantity =
                (uint16_t)(g_inventory_items[index].quantity - quantity);
        }
        return 1;
    }
    return 0;
}

/* Accorde une liste (def, qty) : achat, generate, promo, drop. */
static void inventory_grant(const int32_t* definitions,
                            const uint32_t* quantities, uint32_t count)
{
    uint32_t i;

    inventory_ensure();
    AcquireSRWLockExclusive(&g_inventory_lock);
    for (i = 0; i < count; i++) {
        int32_t definition = definitions != NULL ? definitions[i] : 0;
        uint32_t quantity = quantities != NULL ? quantities[i] : 1;
        if (definition <= 0 || quantity == 0)
            continue;
        if (quantity > 0xFFFF)
            quantity = 0xFFFF;
        inv_ensure_def(definition);   /* pour EntitlementCache (4702) */
        inventory_add_item_locked(definition, (uint16_t)quantity);
    }
    ReleaseSRWLockExclusive(&g_inventory_lock);
}

/* Nouveau handle + armement du callback 4701/4702. */
static int32_t inventory_arm_refresh(void)
{
    int32_t handle = inventory_new_handle();

    InterlockedExchange(&g_pending_full_update, (LONG)handle);
    return handle;
}
"""

OVERRIDES_IMPL = """
/* ------------------------------------------------------------------------- */
/* ISteamInventory overrides                                                 */
/* ------------------------------------------------------------------------- */
/*
 * The client reads its owned items and their definitions from Steam. App ID
 * 480 has no Battle Aces itemdefs, so `SteamInventory.IsOwned` would always be
 * false and every unit/cosmetic would stay locked.  These overrides serve a
 * local inventory (steam_inventory.txt) whose itemdef ids are the game's
 * IntKey<Entitlement> values (proved: EntitlementConfig.get_Key, 0x183E76280).
 *
 * Facepunch.Steamworks polls GetResultStatus (see InventoryResult.GetAsync,
 * 0x180A98DF0), so a result that is immediately OK is enough: no callback
 * dispatch is required.
 */

#define INV_ERESULT_OK 1
#define INV_ERESULT_FAIL 2

bool SteamAPI_ISteamInventory_GetAllItems(void* self, int32_t* result_handle)
{
    inventory_ensure();
    (void)self;
    if (result_handle == NULL)
        return false;
    *result_handle = inventory_new_handle();
    InterlockedExchange(&g_pending_full_update, *result_handle);
    log_message(LOG_INFO,
                "inventory GetAllItems -> handle %d (%d item(s)) ; "
                "full-update callback arme",
                *result_handle, g_inventory_item_count);
    return true;
}

bool SteamAPI_ISteamInventory_GetItemsByID(void* self, int32_t* result_handle,
                                           const uint64_t* instance_ids,
                                           uint32_t count)
{
    (void)self;
    (void)instance_ids;
    (void)count;
    return SteamAPI_ISteamInventory_GetAllItems(self, result_handle);
}

int SteamAPI_ISteamInventory_GetResultStatus(void* self, int32_t handle)
{
    int valid;

    (void)self;
    inventory_ensure();
    AcquireSRWLockShared(&g_inventory_lock);
    valid = inventory_handle_valid(handle);
    ReleaseSRWLockShared(&g_inventory_lock);
    if (g_inventory_status_logs < 12) {
        g_inventory_status_logs++;
        log_message(LOG_INFO, "inventory GetResultStatus(%d) -> %d", handle,
                    valid ? INV_ERESULT_OK : INV_ERESULT_FAIL);
    }
    return valid ? INV_ERESULT_OK : INV_ERESULT_FAIL;
}

uint32_t SteamAPI_ISteamInventory_GetResultTimestamp(void* self, int32_t handle)
{
    FILETIME file_time;
    ULARGE_INTEGER value;

    (void)self;
    (void)handle;
    GetSystemTimeAsFileTime(&file_time);
    value.LowPart = file_time.dwLowDateTime;
    value.HighPart = file_time.dwHighDateTime;
    return (uint32_t)((value.QuadPart - 116444736000000000ull) / 10000000ull);
}

bool SteamAPI_ISteamInventory_CheckResultSteamID(void* self, int32_t handle,
                                                 uint64_t steam_id)
{
    (void)self;
    (void)handle;
    (void)steam_id;
    return true;
}

bool SteamAPI_ISteamInventory_GetResultItems(void* self, int32_t handle,
                                             void* out_items,
                                             uint32_t* out_count)
{
    inventory_item_details_t* destination;
    uint32_t required;
    uint32_t index;

    (void)self;
    inventory_ensure();
    if (out_count == NULL)
        return false;
    log_message(LOG_DEBUG, "inventory GetResultItems(%d) size=%u out=%p",
                handle, out_count != NULL ? *out_count : 0, out_items);

    AcquireSRWLockShared(&g_inventory_lock);
    if (!inventory_handle_valid(handle)) {
        ReleaseSRWLockShared(&g_inventory_lock);
        return false;
    }
    required = (uint32_t)g_inventory_item_count;
    if (out_items == NULL) {
        /* Facepunch (InventoryResult.get_ItemCount, 0x180A98600) lit la taille
         * uniquement si l'appel renvoie true : renvoyer false donnerait 0. */
        *out_count = required;
        ReleaseSRWLockShared(&g_inventory_lock);
        log_message(LOG_INFO, "inventory GetResultItems(%d) count-query -> %u",
                    handle, required);
        return true;
    }
    if (*out_count < required) {
        *out_count = required;
        ReleaseSRWLockShared(&g_inventory_lock);
        return false;
    }
    destination = (inventory_item_details_t*)out_items;
    for (index = 0; index < required; index++) {
        destination[index].itemId = g_inventory_items[index].instance;
        destination[index].definition = g_inventory_items[index].definition;
        destination[index].quantity = g_inventory_items[index].quantity;
        destination[index].flags = g_inventory_items[index].flags;
    }
    *out_count = required;
    ReleaseSRWLockShared(&g_inventory_lock);
    return true;
}

void SteamAPI_ISteamInventory_DestroyResult(void* self, int32_t handle)
{
    (void)self;
    AcquireSRWLockExclusive(&g_inventory_lock);
    inventory_destroy_handle(handle);
    ReleaseSRWLockExclusive(&g_inventory_lock);
}

bool SteamAPI_ISteamInventory_SerializeResult(void* self, int32_t handle,
                                              void* buffer, uint32_t* size)
{
    (void)self;
    (void)handle;
    if (size != NULL)
        *size = 0;
    (void)buffer;
    return false;
}

/* pchPropertyName == NULL : liste des NOMS, chaque nom termine par \0,
 * le tout termine par un \0 supplementaire (format SDK Steamworks). */
bool SteamAPI_ISteamInventory_GetItemDefinitionProperty(void* self,
                                                        int32_t definition,
                                                        const char* name,
                                                        char* buffer,
                                                        uint32_t* size)
{
    const inventory_def_t* def;
    uint32_t needed;
    int slot;

    (void)self;
    inventory_ensure();
    if (size == NULL)
        return false;
    if (g_inventory_prop_logs < 30) {
        g_inventory_prop_logs++;
        log_message(LOG_INFO, "inventory GetItemDefinitionProperty(def=%d, name=%s)",
                    definition, name != NULL ? name : "(all)");
    }

    AcquireSRWLockShared(&g_inventory_lock);
    def = inv_find_def(definition);
    if (def == NULL) {
        ReleaseSRWLockShared(&g_inventory_lock);
        *size = 0;
        return false;
    }
    if (name != NULL && _stricmp(name, "tags") == 0)
        log_message(LOG_INFO, "inventory tags(def=%d) = [%s]", definition,
                    inv_find_prop(def, "tags") != NULL
                        ? inv_find_prop(def, "tags") : "(null)");

    if (name == NULL) {
        needed = 1;
        for (slot = 0; slot < def->prop_count; slot++)
            needed += (uint32_t)strlen(def->props[slot].key) + 1;
    } else {
        const char* value = inv_find_prop(def, name);
        needed = (uint32_t)(value != NULL ? strlen(value) : 0) + 1;
    }

    if (buffer == NULL || *size < needed) {
        *size = needed;
        ReleaseSRWLockShared(&g_inventory_lock);
        return false;
    }

    if (name == NULL) {
        uint32_t written = 0;
        for (slot = 0; slot < def->prop_count; slot++) {
            size_t klen = strlen(def->props[slot].key);
            memcpy(buffer + written, def->props[slot].key, klen);
            written += (uint32_t)klen;
            buffer[written++] = '\\0';
        }
        buffer[written] = '\\0';
    } else {
        const char* value = inv_find_prop(def, name);
        size_t vlen = value != NULL ? strlen(value) : 0;
        if (vlen != 0)
            memcpy(buffer, value, vlen);
        buffer[vlen] = '\\0';
    }
    *size = needed;
    ReleaseSRWLockShared(&g_inventory_lock);
    return true;
}

bool SteamAPI_ISteamInventory_GetItemDefinitionIDs(void* self,
                                                   int32_t* definitions,
                                                   uint32_t* count)
{
    uint32_t required;
    uint32_t index;

    (void)self;
    inventory_ensure();
    if (count == NULL)
        return false;

    AcquireSRWLockShared(&g_inventory_lock);
    required = (uint32_t)g_inventory_def_count;
    if (definitions == NULL) {
        /* Requete de taille : Facepunch exige `true` (meme regle que
         * GetResultItems(NULL) ; sinon GetDefinitions() renvoie vide). */
        *count = required;
        ReleaseSRWLockShared(&g_inventory_lock);
        log_message(LOG_INFO, "inventory GetItemDefinitionIDs count-query -> %u",
                    required);
        return true;
    }
    if (*count < required) {
        *count = required;
        ReleaseSRWLockShared(&g_inventory_lock);
        return false;
    }
    for (index = 0; index < required; index++)
        definitions[index] = g_inventory_defs[index].definition;
    *count = required;
    ReleaseSRWLockShared(&g_inventory_lock);
    return true;
}

bool SteamAPI_ISteamInventory_RequestPrices(void* self, int32_t* handle)
{
    (void)self;
    if (handle == NULL)
        return false;
    *handle = inventory_new_handle();
    return true;
}

bool SteamAPI_ISteamInventory_StartPurchase(void* self,
                                            const int32_t* definitions,
                                            const uint32_t* quantities,
                                            uint32_t count,
                                            int32_t* handle)
{
    (void)self;
    if (handle == NULL)
        return false;
    inventory_grant(definitions, quantities, count);
    *handle = inventory_arm_refresh();
    log_message(LOG_INFO,
                "inventory StartPurchase grant %u def(s) -> handle %d "
                "(%d item(s))", count, (int)*handle, g_inventory_item_count);
    return true;
}

bool SteamAPI_ISteamInventory_GenerateItems(void* self, int32_t* handle,
                                            const int32_t* definitions,
                                            const uint32_t* quantities,
                                            uint32_t count)
{
    (void)self;
    if (handle == NULL)
        return false;
    inventory_grant(definitions, quantities, count);
    *handle = inventory_arm_refresh();
    log_message(LOG_INFO,
                "inventory GenerateItems grant %u def(s) -> handle %d "
                "(%d item(s))", count, (int)*handle, g_inventory_item_count);
    return true;
}

bool SteamAPI_ISteamInventory_ConsumeItem(void* self, int32_t* handle,
                                          uint64_t instance_id, uint32_t qty)
{
    int found;

    (void)self;
    if (handle == NULL)
        return false;
    inventory_ensure();
    AcquireSRWLockExclusive(&g_inventory_lock);
    found = inventory_consume_instance_locked(instance_id, qty);
    ReleaseSRWLockExclusive(&g_inventory_lock);
    *handle = inventory_arm_refresh();
    log_message(LOG_INFO,
                "inventory ConsumeItem(instance=%llu qty=%u) -> %s ; handle %d "
                "(%d item(s))", (unsigned long long)instance_id, qty,
                found ? "ok" : "not found", (int)*handle,
                g_inventory_item_count);
    return true;
}

bool SteamAPI_ISteamInventory_AddPromoItem(void* self, int32_t* handle,
                                           int32_t definition)
{
    (void)self;
    if (handle == NULL)
        return false;
    inventory_grant(&definition, NULL, 1);
    *handle = inventory_arm_refresh();
    log_message(LOG_INFO, "inventory AddPromoItem(%d) -> handle %d (%d item(s))",
                definition, (int)*handle, g_inventory_item_count);
    return true;
}

bool SteamAPI_ISteamInventory_GrantPromoItems(void* self, int32_t* handle)
{
    (void)self;
    if (handle == NULL)
        return false;
    *handle = inventory_arm_refresh();
    return true;
}

bool SteamAPI_ISteamInventory_TriggerItemDrop(void* self, int32_t* handle,
                                              int32_t definition)
{
    (void)self;
    if (handle == NULL)
        return false;
    inventory_grant(&definition, NULL, 1);
    *handle = inventory_arm_refresh();
    log_message(LOG_INFO, "inventory TriggerItemDrop(%d) -> handle %d "
                "(%d item(s))", definition, (int)*handle,
                g_inventory_item_count);
    return true;
}

"""

CALLBACK_IMPL = """
/*
 * Callbacks : le client utilise le dispatch MANUEL (SteamAPI_ManualDispatch_* ;
 * aucun SteamAPI_RunCallbacks importe). Deux callbacks sont necessaires :
 *
 *   4701 SteamInventoryFullUpdate_t       -> Facepunch InventoryUpdated ->
 *        GetItems (cache des items possedes)
 *        (prouve : get_CallbackType 0x180AC2F90, `mov eax,0x125d`)
 *   4702 SteamInventoryDefinitionUpdate_t -> LoadDefinitions, puis
 *        OnDefinitionsUpdated -> Uncapped.OnSteamDefinitionsUpdated qui
 *        construit les EntitlementConfig (boutique, collection, craft)
 *        (prouve : get_CallbackType 0x180AC3100, `mov eax,0x125e` ;
 *         InstallEvents b__3_1 = jmp LoadDefinitions 0x180A5D370)
 *
 * 4700 (ResultReady) n'est pas necessaire ; 4703 n'existe pas.
 */

typedef bool (*fn_manual_next_t)(int32_t pipe, void* msg);
typedef void (*fn_manual_free_t)(int32_t pipe);

bool SteamAPI_ManualDispatch_GetNextCallback(int32_t pipe, void* message)
{
    if (message == NULL)
        return false;

    if (g_synth_stage == 0) {
        LONG pending = InterlockedExchange(&g_pending_full_update, 0);
        if (pending != 0) {
            g_full_update_payload[0] = (int32_t)pending;
            g_full_update_payload[1] = 0;
            g_synth_stage = 1;
        }
    }

    if (g_synth_stage == 1 || g_synth_stage == 2) {
        unsigned char* bytes = (unsigned char*)message;
        int32_t id = (g_synth_stage == 1) ? 4701 : 4702;
        int32_t size = (g_synth_stage == 1) ? 4 : 0;

        memset(bytes, 0, 24);
        *(int32_t*)(bytes + 0) = pipe;              /* m_hSteamUser   */
        *(int32_t*)(bytes + 4) = id;                /* m_iCallback    */
        *(void**)(bytes + 8) = g_full_update_payload;
        *(int32_t*)(bytes + 16) = size;             /* m_cubCallback  */
        g_full_update_last = 1;
        if (id == 4701)
            log_message(LOG_INFO,
                        "inventory SteamInventoryFullUpdate_t callback "
                        "(handle %d)", (int)g_full_update_payload[0]);
        else
            log_message(LOG_INFO,
                        "inventory SteamInventoryDefinitionUpdate_t callback");
        g_synth_stage = (g_synth_stage == 1) ? 2 : 0;
        return true;
    }
    {
        fn_manual_next_t original =
            ORIGINAL(fn_manual_next_t, SteamAPI_ManualDispatch_GetNextCallback);
        if (original == NULL)
            return false;
        return original(pipe, message);
    }
}

void SteamAPI_ManualDispatch_FreeLastCallback(int32_t pipe)
{
    if (g_full_update_last) {
        g_full_update_last = 0;
        return;
    }
    {
        fn_manual_free_t original =
            ORIGINAL(fn_manual_free_t, SteamAPI_ManualDispatch_FreeLastCallback);
        if (original != NULL)
            original(pipe);
    }
}

"""

NEW_OVERRIDE_NAMES = [
    "SteamAPI_ISteamInventory_GetAllItems",
    "SteamAPI_ISteamInventory_GetItemsByID",
    "SteamAPI_ISteamInventory_GetResultStatus",
    "SteamAPI_ISteamInventory_GetResultTimestamp",
    "SteamAPI_ISteamInventory_CheckResultSteamID",
    "SteamAPI_ISteamInventory_GetResultItems",
    "SteamAPI_ISteamInventory_DestroyResult",
    "SteamAPI_ISteamInventory_SerializeResult",
    "SteamAPI_ISteamInventory_GetItemDefinitionProperty",
    "SteamAPI_ISteamInventory_GetItemDefinitionIDs",
    "SteamAPI_ISteamInventory_RequestPrices",
    "SteamAPI_ISteamInventory_StartPurchase",
    "SteamAPI_ISteamInventory_GenerateItems",
    "SteamAPI_ISteamInventory_ConsumeItem",
    "SteamAPI_ISteamInventory_AddPromoItem",
    "SteamAPI_ISteamInventory_GrantPromoItems",
    "SteamAPI_ISteamInventory_TriggerItemDrop",
    "SteamAPI_ManualDispatch_GetNextCallback",
    "SteamAPI_ManualDispatch_FreeLastCallback",
]


def patch():
    t = open(PROXY, encoding="utf-8").read()

    # 1) etat
    if "g_inventory_path" not in t:
        anchor = "static wchar_t g_friends_path[PROXY_MAX_PATH];"
        t = t.replace(anchor, anchor +
                      "\nstatic wchar_t g_inventory_path[PROXY_MAX_PATH];", 1)

    # 2) config
    if "BA_RELAY_INVENTORY" not in t:
        anchor = ("    /* log_file: env > INI > "
                  "%LOCALAPPDATA%\\BattleAcesRelay\\steam_api64_relay.log */")
        block = (
            "    /* inventory_file: env > INI > <dll dir>\\steam_inventory.txt */\n"
            "    g_inventory_path[0] = L'\\0';\n"
            "    if (get_environment(L\"BA_RELAY_INVENTORY\", environment,\n"
            "                         PROXY_MAX_PATH)) {\n"
            "        resolve_path(environment, g_inventory_path, PROXY_MAX_PATH);\n"
            "    } else {\n"
            "        ini_string(L\"relay\", L\"inventory_file\", L\"\", value,\n"
            "                   PROXY_MAX_PATH);\n"
            "        if (value[0] != L'\\0')\n"
            "            resolve_path(value, g_inventory_path, PROXY_MAX_PATH);\n"
            "        else {\n"
            "            copy_w(g_inventory_path, PROXY_MAX_PATH, g_dll_dir);\n"
            "            append_w(g_inventory_path, PROXY_MAX_PATH,\n"
            "                     L\"\\\\steam_inventory.txt\");\n"
            "        }\n"
            "    }\n\n")
        t = t.replace(anchor, block + anchor, 1)

    # 3) section inventaire
    if MARK not in t:
        anchor = ("/* ------------------------------------------------------------------------- */\n"
                  "/* Original function signatures (x64 Steamworks flat API)                    */")
        t = t.replace(anchor, SECTION + "\n" + anchor, 1)

    # 4) overrides
    if "ISteamInventory overrides" not in t:
        anchor = ("/* ------------------------------------------------------------------------- */\n"
                  "/* DLL lifecycle                                                             */")
        t = t.replace(anchor, OVERRIDES_IMPL + CALLBACK_IMPL + anchor, 1)

    # 5) chargement initial
    if "inventory_load();" not in t.split("DLLPROCESSATTACH")[-1][:4000]:
        pass

    open(PROXY, "w", encoding="utf-8", newline="\n").write(t)

    # 6) overrides.txt
    o = open(OVR, encoding="utf-8").read()
    lines = o.rstrip("\n").splitlines()
    for name in NEW_OVERRIDE_NAMES:
        if name not in lines:
            lines.append(name)
    open(OVR, "w", encoding="utf-8", newline="\n").write("\n".join(lines) + "\n")
    print("patched")


def revert():
    t = open(PROXY, encoding="utf-8").read()
    t = t.replace("\nstatic wchar_t g_inventory_path[PROXY_MAX_PATH];", "")
    i = t.find(MARK)
    if i >= 0:
        j = t.index("typedef bool (*fn_init_t)(void);")
        t = t[:i] + t[j:]
    k = t.find("/* ISteamInventory overrides */")
    if k >= 0:
        k = t.rfind("/* ------------------------------------------------------------------------- */", 0, k)
        j = t.index("/* ------------------------------------------------------------------------- */\n/* DLL lifecycle")
        t = t[:k] + t[j:]
    open(PROXY, "w", encoding="utf-8", newline="\n").write(t)
    print("reverted")


if __name__ == "__main__":
    if "--revert" in sys.argv:
        revert()
    else:
        patch()