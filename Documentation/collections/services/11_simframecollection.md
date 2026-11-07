# 11 — `SimFrameCollection` (+ `IReadOnlySimFrameCollection`)

**Identité** : `Uncapped.Collections.ComponentBuffers.SimFrameCollection`,
`RGame.Collections`,
`DiffableCs/RGame.Collections/Uncapped/Collections/ComponentBuffers/SimFrameCollection.cs`.
**Niveau** : **prouvé**.

**Adresses** : ctor `0x183789170`, `get_Current` `0x183789110`,
`get_Previous` `0x183789090`, `get_Count` `0x1837892D0`,
`PushFrame` `0x1837896B0`, `PopFrame` `0x183789540`,
`TryPopFrame` `0x183789590`, `DisposeFrames` `0x183789330`.
`RingBuffer<T>.Pop` (appelé) `0x1804CB580`.

**État** : **complet**.

---

## 1. Rôle et frontière

`SimFrameCollection` est l'**historique borné** des
`SimFrameComponentBuffers` : un `RingBuffer<SimFrameComponentBuffers>` de
capacité `frameCount`. Il expose `Current` (frame la plus récente) et
`Previous` (frame précédente), sans les retirer.

Il **possède** : `_frames` (`RingBuffer<SimFrameComponentBuffers>`).
Il **ne possède pas** : le contenu des frames (`SimFrameComponentBuffers`), ni
la production (`Simulation`).

`IReadOnlySimFrameCollection` expose `Current` et `Previous` en lecture
seule.

---

## 2. Cartographie

| Offset | Champ | Type | Source |
|---:|---|---|---|
| `+0x10` | `_frames` | `RingBuffer<SimFrameComponentBuffers>` | ctor `0x183789170` |

`RingBuffer<T>` (cf. [14_generiques](14_generiques.md)) :

| Offset | Champ |
|---:|---|
| `+0x10` | `_head` |
| `+0x14` | `_tail` |
| `+0x18` | `_mostRecent` |
| `+0x20` | `_buffer` (`T[]`) |
| `+0x28` | `Count` |
| `+0x2C` | `WillOverwrite` |

---

## 3. Flux d'exécution

### 3.1 Constructeur — prouvé `0x183789170`

```text
SimFrameCollection(int frameCount, bool overwrite):
    _frames = new RingBuffer<SimFrameComponentBuffers>(frameCount, overwrite)
```

Le désassemblage montre `TypeInfo:RingBuffer<SimFrameComponentBuffers>`,
allocation, `_buffer = new SimFrameComponentBuffers[frameCount]` (à `+0x20`),
`WillOverwrite = overwrite` (à `+0x2C`), puis `_frames` stocké à
`[this+0x10]`.

### 3.2 `Current` — prouvé `0x183789110`

```text
frames  = _frames                 // +0x10
buffer  = frames._buffer          // +0x20
mostRecent = frames._mostRecent   // +0x18
return buffer[mostRecent]
```

### 3.3 `Previous` — prouvé `0x183789090`

```text
frames = _frames
buffer = frames._buffer
i = frames._mostRecent
if i > 0: i = i - 1
else:     i = buffer.Length - 1
return buffer[i]
```

Donc `Previous` est la frame à `(_mostRecent - 1) mod capacity`.

### 3.4 `Count` — prouvé `0x1837892D0`

`return _frames.Count` (`+0x28`).

### 3.5 `PushFrame` — prouvé `0x1837896B0`

```text
_frames.Push(frame)      // dispatch virtuel RingBuffer.Push
```

Le désassemblage fait `mov rcx,[this+0x10]` puis `jmp [vtable+0x1f8]`
(l'implémentation de `Push` met à jour `_tail`, `_mostRecent`, `Count`, et
écrase si `WillOverwrite`).

### 3.6 `PopFrame` — prouvé `0x183789540`

```text
if _frames == null: throw NullReferenceException
return _frames.Pop()
```

`RingBuffer<T>.Pop` (`0x1804CB580`) :

```text
if Count == 0: throw InvalidOperationException("Ring buffer is empty!")
value = _buffer[_head]
_head = (_head + 1) % _buffer.Length
Count--
return value
```

### 3.7 `TryPopFrame(out frame)` — prouvé `0x183789590`

```text
if _frames.Count == 0:
    frame = null
    return false
frame = _frames.Pop()
return true
```

### 3.8 `DisposeFrames()` — `0x183789330`

Itère sur les frames présentes et appelle `Dispose()` sur chacune, puis vide
l'anneau.

---

## 4. Dépendances

`RingBuffer<T>` (stockage), `SimFrameComponentBuffers` (élément),
`IReadOnlySimFrameCollection` (interface).

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| ajouter une frame | `PushFrame` |
| retirer la plus ancienne | `PopFrame` / `TryPopFrame` |
| lire la courante | `Current` |
| lire la précédente | `Previous` |
| libérer | `DisposeFrames` |
| compter | `Count` |

---

## 6. Contraintes

- `PopFrame` sur anneau vide lève `InvalidOperationException("Ring buffer is
  empty!")` ; préférer `TryPopFrame`.
- `Current` et `Previous` ne retirent **pas** la frame.
- `frameCount` fixe la profondeur ; `overwrite` décide si `Push` écrase la plus
  ancienne quand l'anneau est plein.
- pas de thread-safety.

---

## 7. Exemples techniques

```csharp
var frames = new SimFrameCollection(frameCount: 8, overwrite: true);
frames.PushFrame(simFrame);

IReadOnlySimFrameComponentBuffers cur  = frames.Current;
IReadOnlySimFrameComponentBuffers prev = frames.Previous;

if (frames.TryPopFrame(out SimFrameComponentBuffers f)) { f.Dispose(); }

int depth = frames.Count;
frames.DisposeFrames();
```

---

## 8. Recettes

**Observer** : `python -u il2cpp_disasm.py 0x183789170 0x183789110 0x183789090 0x183789590 0x1804CB580`.

**Vérifier l'anneau vide** : `python -u il2cpp_disasm.py 0x1804CB580` →
chaîne `"Ring buffer is empty!"`.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `_frames@0x10` | prouvé | ctor `0x183789170` |
| `Current`/`Previous` via `_mostRecent` | prouvé | `0x183789110`, `0x183789090` |
| `PushFrame` → `Push` | prouvé | `0x1837896B0` |
| `PopFrame` → `RingBuffer.Pop` | prouvé | `0x183789540` → `0x1804CB580` |
| `TryPopFrame` non destructif si vide | prouvé | `0x183789590` |
| `DisposeFrames` | prouvé | `0x183789330` |

**État** : complet.

---

## 10. Réimplémentation (code propre)

```csharp
public class SimFrameCollection : IReadOnlySimFrameCollection, IDisposable
{
    private RingBuffer<SimFrameComponentBuffers> _frames;   // +0x10

    public SimFrameCollection(int frameCount, bool overwrite)
    {
        _frames = new RingBuffer<SimFrameComponentBuffers>(frameCount, overwrite);
    }

    public int Count => _frames.Count;

    public SimFrameComponentBuffers Current  => _frames._buffer[_frames._mostRecent];
    public SimFrameComponentBuffers Previous
    {
        get
        {
            int i = _frames._mostRecent;
            if (i > 0) i -= 1;
            else       i = _frames._buffer.Length - 1;
            return _frames._buffer[i];
        }
    }

    IReadOnlySimFrameComponentBuffers IReadOnlySimFrameCollection.Current  => Current;
    IReadOnlySimFrameComponentBuffers IReadOnlySimFrameCollection.Previous => Previous;

    public void PushFrame(SimFrameComponentBuffers frame) => _frames.Push(frame);

    public SimFrameComponentBuffers PopFrame() => _frames.Pop();

    public bool TryPopFrame(out SimFrameComponentBuffers frame)
    {
        if (_frames.Count == 0) { frame = null; return false; }
        frame = _frames.Pop();
        return true;
    }

    public void DisposeFrames()
    {
        // parcourt l'anneau et libère chaque frame ; vide ensuite l'anneau
        for (int i = 0; i < _frames.Count; i++)
            _frames._buffer[(_frames._head + i) % _frames._buffer.Length]?.Dispose();
        _frames.Clear();
    }
}
```

Preuves : ctor `0x183789170` (`_frames @+0x10`, `_buffer = new
SimFrameComponentBuffers[frameCount]`), `get_Current` `0x183789110`,
`get_Previous` `0x183789090`, `get_Count` `0x1837892D0`, `PushFrame`
`0x1837896B0`, `PopFrame` `0x183789540` → `RingBuffer.Pop` (`0x1804CB580`),
`TryPopFrame` `0x183789590`, `DisposeFrames` `0x183789330`.