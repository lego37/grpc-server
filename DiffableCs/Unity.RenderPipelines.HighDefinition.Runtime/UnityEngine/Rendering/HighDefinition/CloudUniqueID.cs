namespace UnityEngine.Rendering.HighDefinition;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = False)]
public sealed class CloudUniqueID : Attribute
{
	internal readonly int uniqueID; //Field offset: 0x10

	public CloudUniqueID(int uniqueID) { }

}

