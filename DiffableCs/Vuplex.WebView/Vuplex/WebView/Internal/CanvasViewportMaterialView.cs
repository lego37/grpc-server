namespace Vuplex.WebView.Internal;

public class CanvasViewportMaterialView : ViewportMaterialView
{

	public virtual Material Material
	{
		 get { } //Length: 95
		 set { } //Length: 349
	}

	public virtual Texture Texture
	{
		 get { } //Length: 110
		 set { } //Length: 160
	}

	private Vector4 _rectToVector(Rect rect) { }

	private void _setShaderProperty(string propertyName, Vector4 value) { }

	public CanvasViewportMaterialView() { }

	public virtual Material get_Material() { }

	public virtual Texture get_Texture() { }

	public virtual void set_Material(Material value) { }

	public virtual void set_Texture(Texture value) { }

	public virtual void SetCropRect(Rect rect) { }

	public virtual void SetCutoutRect(Rect rect) { }

}

