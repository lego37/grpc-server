namespace UnityEngine.VFX.Utility;

public class ExposedProperty
{
	[SerializeField]
	private string m_Name; //Field offset: 0x10
	private int m_Id; //Field offset: 0x18

	public ExposedProperty() { }

	private ExposedProperty(string name) { }

	public static ExposedProperty op_Addition(ExposedProperty self, ExposedProperty other) { }

	public static string op_Explicit(ExposedProperty parameter) { }

	public static ExposedProperty op_Implicit(string name) { }

	public static int op_Implicit(ExposedProperty parameter) { }

	public virtual string ToString() { }

}

