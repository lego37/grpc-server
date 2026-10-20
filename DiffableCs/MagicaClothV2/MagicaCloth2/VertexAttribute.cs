namespace MagicaCloth2;

public struct VertexAttribute : IEquatable<VertexAttribute>
{
	public const byte Flag_Fixed = 1; //Field offset: 0x0
	public const byte Flag_Move = 2; //Field offset: 0x0
	public const byte Flag_InvalidMotion = 8; //Field offset: 0x0
	public const byte Flag_Triangle = 128; //Field offset: 0x0
	public static readonly VertexAttribute Invalid; //Field offset: 0x0
	public static readonly VertexAttribute Fixed; //Field offset: 0x1
	public static readonly VertexAttribute Move; //Field offset: 0x2
	public byte Value; //Field offset: 0x0

	private static VertexAttribute() { }

	public VertexAttribute(byte initialValue = 0) { }

	public void Clear() { }

	public override bool Equals(VertexAttribute other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public bool IsDontMove() { }

	public bool IsFixed() { }

	public bool IsInvalid() { }

	public bool IsMotion() { }

	public bool IsMove() { }

	public bool IsSet(byte flag) { }

	public static VertexAttribute JoinAttribute(VertexAttribute attr1, VertexAttribute attr2) { }

	public static bool op_Equality(VertexAttribute lhs, VertexAttribute rhs) { }

	public static bool op_Inequality(VertexAttribute lhs, VertexAttribute rhs) { }

	public void SetFlag(byte flag, bool sw) { }

	public void SetFlag(VertexAttribute attr, bool sw) { }

}

