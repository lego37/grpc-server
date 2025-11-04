namespace Vuplex.WebView.Internal;

public class ViewportMaterialView : MonoBehaviour
{

	public override Material Material
	{
		 get { } //Length: 140
		 set { } //Length: 155
	}

	public override Texture Texture
	{
		 get { } //Length: 154
		 set { } //Length: 170
	}

	private Vector4 _rectToVector(Rect rect) { }

	public ViewportMaterialView() { }

	protected void Awake() { }

	public override Material get_Material() { }

	public override Texture get_Texture() { }

	public override void set_Material(Material value) { }

	public override void set_Texture(Texture value) { }

	public override void SetCropRect(Rect rect) { }

	public override void SetCutoutRect(Rect rect) { }

}

