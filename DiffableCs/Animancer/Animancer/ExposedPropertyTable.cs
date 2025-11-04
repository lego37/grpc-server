namespace Animancer;

[AddComponentMenu("Animancer/Exposed Property Table")]
[DefaultExecutionOrder(-10000)]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/ExposedPropertyTable")]
public class ExposedPropertyTable : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer; //Field offset: 0x20
	[SerializeField]
	private PlayableDirector _Director; //Field offset: 0x28

	public ExposedPropertyTable() { }

	protected override void Awake() { }

	protected override void OnValidate() { }

	protected override void Reset() { }

}

