namespace Uncapped;

[ExecuteAlways]
public class ApplyBlurRT : MonoBehaviour
{
	private static readonly int BlurRTId; //Field offset: 0x0
	private static readonly int RTScaleId; //Field offset: 0x4
	[SerializeField]
	private List<Material> _materialsWithBlur; //Field offset: 0x20
	[SerializeField]
	private CustomPassVolume _cpVolume; //Field offset: 0x28
	[SerializeField]
	private int _blurIndex; //Field offset: 0x30
	private BlurCustomPass _blurCustomPass; //Field offset: 0x38

	private static ApplyBlurRT() { }

	public ApplyBlurRT() { }

	[CompilerGenerated]
	private void <Start>b__6_0(object _, EventArgs _) { }

	[CompilerGenerated]
	private void <Start>b__6_1(object _, EventArgs _) { }

	private void AssignBlurSRVAndHandleScale() { }

	protected void Start() { }

}

