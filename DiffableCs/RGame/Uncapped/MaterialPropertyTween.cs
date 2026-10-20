namespace Uncapped;

public class MaterialPropertyTween : IntegerElement<MaterialPropertyTween, MaterialPropertyTweenTable>
{
	[SerializeField]
	private MaterialPropertyTweenDefinition _definition; //Field offset: 0x18

	public MaterialPropertyTweenDefinition Definition
	{
		 get { } //Length: 5
	}

	public MaterialPropertyTween() { }

	public MaterialPropertyTweenDefinition get_Definition() { }

	public virtual string GetName() { }

}

