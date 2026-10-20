# @runtime PyGhidra
# @category IL2CPP
#
# Dump des références vers les chaînes liées à la connexion Steam / au mode local.
#
# Pour chaque adresse cible (emplacement d'une chaîne littérale IL2CPP, ou fonction),
# le script liste qui la référence, puis décompile les fonctions concernées et écrit
# le tout dans OUT_PATH. Il ne modifie pas le programme ouvert dans Ghidra.
#
# À lancer depuis le Script Manager de Ghidra (lancé avec PyGhidra, comme il2cpp.py),
# avec GameAssembly.dll ouvert et analysé. Idéalement après il2cpp.py : les fonctions
# et les chaînes portent alors leurs noms d'origine.

import os

from java.lang import Long

# Le script tourne dans Ghidra : on ecrit dans le profil utilisateur par
# defaut pour ne dependre d'aucun chemin du depot (surchargeable par BA_OUT).
OUT_PATH = os.environ.get(
    "BA_OUT", os.path.join(os.path.expanduser("~"), "ghidra_login_dump.txt"))
DECOMPILE_TIMEOUT_S = 180
MAX_FUNCTIONS = 30
MAX_CHARS_PER_FUNCTION = 40000

# Emplacements de chaînes littérales (adresses issues de steam_extract.txt).
STRING_SLOTS = [
    (0x186AD67B0, "Steam not initialized! Cannot login ... using debug pathway."),
    (0x186ACB070, "gameconfig-localuser.toml"),
    (0x186ADE5F8, "SteamLoginAsync: Failed to Get Authentication ticket from Steam!"),
    (0x186ADE5E8, "Connection changed during steam authentication ticket request - cancel request."),
    (0x186AD6B30, "Steam command line arguments: "),
    (0x186ACDBC8, "Steam Failed To Initialize: "),
    (0x186ACE530, "SteamLoginRequest"),
    (0x186AE1F60, "localhost"),
    (0x186AE1F68, "localhost-front"),
    (0x186AE1F90, "127.0.0.1"),
    (0x186AD55E8, "There's no place like 127.0.0.1"),
]

# Fonctions Facepunch.Steamworks qui demandent le ticket d'authentification.
FUNCTIONS = [
    (0x180A85590, "SteamUser.GetAuthSessionTicketAsync(Double)"),
    (0x180A85250, "SteamUser.GetAuthSessionTicket()"),
]


def to_address(value):
    return toAddr(Long(value))


def references_to(address):
    result = []
    iterator = currentProgram.getReferenceManager().getReferencesTo(address)
    while iterator.hasNext():
        result.append(iterator.next())
    return result


def containing_function(address):
    return currentProgram.getFunctionManager().getFunctionContaining(address)


def symbol_name(address):
    symbol = currentProgram.getSymbolTable().getPrimarySymbol(address)
    return str(symbol.getName(True)) if symbol is not None else "(sans nom)"


def describe_function(function):
    return "%s @ %s" % (function.getName(True), function.getEntryPoint())


def callers_of(function):
    seen = []
    for ref in references_to(function.getEntryPoint()):
        if not ref.getReferenceType().isCall():
            continue
        caller = containing_function(ref.getFromAddress())
        if caller is not None and caller not in seen:
            seen.append(caller)
    return seen


def main():
    from ghidra.app.decompiler import DecompInterface

    index_lines = []
    functions = []  # ordre d'apparition, sans doublon

    def register(function):
        if function is not None and function not in functions:
            functions.append(function)

    index_lines.append("## REFERENCES VERS LES CHAINES")
    for value, label in STRING_SLOTS:
        address = to_address(value)
        index_lines.append("")
        index_lines.append("[chaîne] %s" % label)
        index_lines.append("  emplacement : %s | nom Ghidra : %s" % (address, symbol_name(address)))
        refs = references_to(address)
        if not refs:
            index_lines.append("  aucune référence trouvée (analyse incomplète ou adresse différente)")
        for ref in refs:
            function = containing_function(ref.getFromAddress())
            where = describe_function(function) if function is not None else "(hors fonction)"
            index_lines.append("  référencée depuis %s dans %s" % (ref.getFromAddress(), where))
            register(function)

    index_lines.append("")
    index_lines.append("## APPELANTS DES FONCTIONS DE TICKET STEAM")
    for value, label in FUNCTIONS:
        address = to_address(value)
        function = currentProgram.getFunctionManager().getFunctionAt(address)
        index_lines.append("")
        index_lines.append("[fonction] %s @ %s" % (label, address))
        if function is None:
            index_lines.append("  aucune fonction définie à cette adresse")
            continue
        callers = callers_of(function)
        if not callers:
            index_lines.append("  aucun appelant direct trouvé")
        for caller in callers:
            index_lines.append("  appelée par %s" % describe_function(caller))
            register(caller)

    index_lines.append("")
    index_lines.append("## FONCTIONS A DECOMPILER (%d, limite %d)" % (len(functions), MAX_FUNCTIONS))
    for function in functions[:MAX_FUNCTIONS]:
        callers = callers_of(function)
        names = ", ".join(describe_function(c) for c in callers[:8]) or "aucun appelant direct"
        index_lines.append("  %s | appelants : %s" % (describe_function(function), names))

    decompiler = DecompInterface()
    decompiler.openProgram(currentProgram)

    bodies = []
    for function in functions[:MAX_FUNCTIONS]:
        header = "// ===== %s =====" % describe_function(function)
        result = decompiler.decompileFunction(function, DECOMPILE_TIMEOUT_S, monitor)
        if result is None or not result.decompileCompleted():
            message = result.getErrorMessage() if result is not None else "résultat vide"
            bodies.append("%s\n// échec de la décompilation : %s\n" % (header, message))
            continue
        code = str(result.getDecompiledFunction().getC())
        if len(code) > MAX_CHARS_PER_FUNCTION:
            code = code[:MAX_CHARS_PER_FUNCTION] + "\n// ... tronqué ...\n"
        bodies.append("%s\n%s\n" % (header, code))

    with open(OUT_PATH, "w", encoding="utf-8") as out:
        out.write("\n".join(index_lines))
        out.write("\n\n## CODE DECOMPILE\n\n")
        out.write("\n".join(bodies))

    println("Terminé : %d fonctions décompilées -> %s" % (len(bodies), OUT_PATH))


main()
