namespace Uncapped;

[CreateAssetMenu(fileName = "MaterialPropertyTweenTable", menuName = "Scriptable Objects/Tables/Material Property Tween Table", order = 1)]
public class MaterialPropertyTweenTable : IntTable<MaterialPropertyTween, MaterialPropertyTweenTable>
{
	private const string UndefinedMaterialPropertyTween = "0 - UNDEFINED"; //Field offset: 0x0

	public virtual string FirstElementName
	{
		 get { } //Length: 49
	}

	public MaterialPropertyTweenTable() { }

	public virtual string get_FirstElementName() { }

}

