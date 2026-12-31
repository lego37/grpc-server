"""Teste la desassemblage DXBC via d3dcompiler_47.dll (ctypes)."""
import ctypes
import ctypes.wintypes as wt
import struct
import sys

DLL = ctypes.WinDLL("d3dcompiler_47.dll")


class ID3DBlob(ctypes.Structure):
    pass


ID3DBlob._fields_ = [("lpVtbl", ctypes.POINTER(ctypes.c_void_p))]


def blob_bytes(blob_ptr):
    vtbl = blob_ptr.contents.lpVtbl
    # 0 QueryInterface, 1 AddRef, 2 Release, 3 GetBufferPointer, 4 GetBufferSize
    GetBufferPointer = ctypes.WINFUNCTYPE(ctypes.c_void_p, ctypes.POINTER(ID3DBlob))(vtbl[3])
    GetBufferSize = ctypes.WINFUNCTYPE(ctypes.c_size_t, ctypes.POINTER(ID3DBlob))(vtbl[4])
    Release = ctypes.WINFUNCTYPE(ctypes.c_ulong, ctypes.POINTER(ID3DBlob))(vtbl[2])
    ptr = GetBufferPointer(blob_ptr)
    size = GetBufferSize(blob_ptr)
    data = ctypes.string_at(ptr, size)
    Release(blob_ptr)
    return data


def disassemble(dxbc):
    src = ctypes.create_string_buffer(dxbc, len(dxbc))
    out = ctypes.POINTER(ID3DBlob)()
    hr = DLL.D3DDisassemble(src, ctypes.c_size_t(len(dxbc)), ctypes.c_uint(0), None, ctypes.byref(out))
    if hr != 0:
        return None, hr
    try:
        return blob_bytes(out).decode("utf-8", "replace"), 0
    finally:
        pass


if __name__ == "__main__":
    path = sys.argv[1]
    off = int(sys.argv[2], 0)
    with open(path, "rb") as f:
        data = f.read()
    asm, hr = disassemble(data[off:])
    print("hr", hr)
    print((asm or "")[:4000])
