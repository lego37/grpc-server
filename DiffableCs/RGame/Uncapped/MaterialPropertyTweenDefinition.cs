namespace Uncapped;

[CreateAssetMenu(fileName = "MaterialPropertyTweenDefinition", menuName = "Scriptable Objects/Material Property Tween Definition", order = 1)]
public class MaterialPropertyTweenDefinition : ScriptableObject
{
	[SerializeField]
	private IntKey<MaterialPropertyName> _name; //Field offset: 0x18
	[SerializeField]
	private AnimationCurve _curve; //Field offset: 0x20
	[SerializeReference]
	public IMaterialMetaValue Value; //Field offset: 0x28

	public AnimationCurve Curve
	{
		 get { } //Length: 5
	}

	public float FixedDuration
	{
		 get { } //Length: 220
	}

	public IntKey<MaterialPropertyName> PropertyName
	{
		 get { } //Length: 4
	}

	public MaterialPropertyTweenDefinition() { }

	public AnimationCurve get_Curve() { }

	public float get_FixedDuration() { }

	public IntKey<MaterialPropertyName> get_PropertyName() { }

	public float InterpolateValue(float progress) { }

}

