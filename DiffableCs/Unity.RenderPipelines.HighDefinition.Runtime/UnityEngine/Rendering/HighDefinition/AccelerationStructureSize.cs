namespace UnityEngine.Rendering.HighDefinition;

internal struct AccelerationStructureSize
{
	public ulong memUsage; //Field offset: 0x0
	public uint instCount; //Field offset: 0x8

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(AccelerationStructureSize lhs, AccelerationStructureSize rhs) { }

	public static bool op_Inequality(AccelerationStructureSize lhs, AccelerationStructureSize rhs) { }

}

