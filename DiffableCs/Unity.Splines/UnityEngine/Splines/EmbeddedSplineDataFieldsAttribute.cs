namespace UnityEngine.Splines;

public class EmbeddedSplineDataFieldsAttribute : PropertyAttribute
{
	public readonly EmbeddedSplineDataField Fields; //Field offset: 0x10

	public EmbeddedSplineDataFieldsAttribute(EmbeddedSplineDataField fields) { }

}

