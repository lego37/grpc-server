namespace UnityEngine.VFX.Utility;

[AttributeUsage(AttributeTargets::Field (256))]
public class VFXPropertyBindingAttribute : PropertyAttribute
{
	public String[] EditorTypes; //Field offset: 0x10

	public VFXPropertyBindingAttribute(String[] editorTypes) { }

}

