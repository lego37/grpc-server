namespace UnityEngine.VFX.Utility;

[AttributeUsage(AttributeTargets::Class (4))]
public class VFXBinderAttribute : PropertyAttribute
{
	public string MenuPath; //Field offset: 0x10

	public VFXBinderAttribute(string menuPath) { }

}

