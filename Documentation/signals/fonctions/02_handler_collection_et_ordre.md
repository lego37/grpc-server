# fonctions/02 — `HandlerCollection<T>` et ordre de distribution

**Rôle** : prouver l'**ordre** (point autrefois « inféré »), la réentrance, et
donner la réimplémentation exacte.

**État** : **complet**.

---

## 1. `Handle(TSignal)` — `0x1817E67A0`

```asm
mov  r11,rsp
mov  [r11+8],rcx              ; this
mov  [r11+0x18],r8            ; contexte générique
mov  rbx,rdx                  ; signal
inc  dword ptr [rcx+0x20]     ; _handlingCount++
mov  r9,[rax+0x10]            ; _handlers
test r9,r9 ; je throw NRE
mov  eax,[r9+0x1c]            ; List._version
…                             ; construit List<T>.Enumerator
loop:
call 0x182E77FC0              ; List<T>.Enumerator.MoveNext
test al,al ; je done
mov  rcx,[rsp+0x60]           ; Action<TSignal> courante
mov  rax,[rcx+0x18]           ; delegate.Method
mov  r8,[rcx+0x28]            ; delegate.Target
mov  rdx,rbx                  ; signal
mov  rcx,[rcx+0x40]           ; delegate._target
call rax                      ; handler(signal)
jmp  loop
done:
dec  dword ptr [rcx+0x20]     ; _handlingCount--
call 0x1817E6BC0              ; HandlePendingCollectionChanges
```

**Conclusion prouvée** : l'itération suit `_handlers` (une `List<T>`), de
l'indice 0 à `Count-1`. **L'ordre de distribution est l'ordre d'abonnement.**
Aucun tri, aucune priorité, aucune clé de type au-delà du choix de la
collection.

---

## 2. `Add` — `0x1817E63F0` / `Remove` — `0x1817E65F0`

```asm
cmp  dword ptr [rcx+0x20],0   ; _handlingCount
je   direct
; différé
cmp  qword ptr [rcx+0x18],0   ; _pendingCollectionChanges
lea  rdi,[rcx+0x18]
jne  have_list
… new List<CollectionChange<TSignal>> ; stocke à +0x18
have_list:
… new CollectionChange(type, handler)
call 0x1800F8800              ; List<CollectionChange>.Add
ret
direct:
… List<Action<TSignal>>.Add / Remove
```

`Add` met `Type = 0` ; `Remove` met `Type = 1`.

---

## 3. `HandlePendingCollectionChanges` — `0x1817E6BC0`

```asm
cmp  dword ptr [rcx+0x20],0
jne  return                    ; encore en distribution -> ne rien appliquer
mov  r9,[rcx+0x18]
test r9,r9 ; je return         ; aucune file
loop:
… List<CollectionChange>.Enumerator.MoveNext
mov  eax,[rsp+0x70]            ; change.Type
test eax,eax
jne  is_remove
call 0x1817E63F0               ; Add
jmp  loop
is_remove:
cmp  eax,1
jne  loop
call 0x1817E65F0               ; Remove
jmp  loop
done:
… List<CollectionChange>.Clear
```

---

## 4. Ordre — preuve et conséquences

| Question | Réponse prouvée |
|---|---|
| ordre de distribution | ordre d'ajout dans `_handlers` |
| l'ordre dépend-il de la déclaration ? | non |
| l'ordre dépend-il du type ? | non (une collection par type, ordre interne) |
| un handler ajouté pendant `Handle` reçoit-il le signal courant ? | non (mis en file) |
| un handler retiré pendant `Handle` reçoit-il le signal courant ? | oui (déjà dans l'itération) |
| que se passe-t-il si un handler lève ? | les suivants sont sautés ; le compteur est décrémenté ; la file est appliquée |

Test reproductible : [`../06_recettes.md`](../06_recettes.md) §2.

---

## 5. Réimplémentation

Voir [`../services/02_handler_collection.md`](../services/02_handler_collection.md) §8.
Version minimale (sans file) pour comprendre l'ordre :

```csharp
public void Handle(TSignal signal)
{
    _handlingCount++;
    try
    {
        for (int i = 0; i < _handlers.Count; i++)   // ordre d'ajout
            _handlers[i].Invoke(signal);
    }
    finally
    {
        _handlingCount--;
        HandlePendingCollectionChanges();
    }
}
```

> Le retail utilise `List<T>.Enumerator` (vérification de version), pas un
> `for`. Utiliser un `for` **sans** différer les Add/Remove provoquerait un
> comportement différent (nouveaux handlers appelés, indices décalés). Le code
> complet avec file est la seule réimplémentation fidèle.

---

## 6. Pièges prouvés

- Ne pas modifier `_handlers` directement : toujours passer par `Add`/`Remove`
  (sinon on contourne la file et on risque `InvalidOperationException`).
- Un handler qui se désabonne lui-même sera **quand même** appelé jusqu'à la fin
  du tour (le retrait est différé).
- Un handler qui s'abonne pendant son propre appel ne sera **pas** rappelé pour
  le signal courant.

---

## 7. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| ordre d'abonnement | prouvé | `0x1817E67A0` (itération `List<T>`) |
| Add/Remove différés | prouvé | `cmp [rcx+0x20],0` |
| application après `Handle` | prouvé | `0x1817E6BC0` |
| `CollectionChange` Add=0/Remove=1 | prouvé | `cmp eax,1` |

État : **complet**.

---

## 8. Voir aussi

- [`01_signalrouter_core.md`](01_signalrouter_core.md)
- [`../services/02_handler_collection.md`](../services/02_handler_collection.md)
- [`../02_flux_execution.md`](../02_flux_execution.md)