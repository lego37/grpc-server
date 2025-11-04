namespace UnityEngine;

[NativeHeader("Runtime/Graphics/LineRenderer.h")]
[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
public sealed class LineRenderer : Renderer
{

	public Color endColor
	{
		 set { } //Length: 93
	}

	public Color startColor
	{
		 set { } //Length: 93
	}

	public void set_endColor(Color value) { }

	private void set_endColor_Injected(ref Color value) { }

	public void set_startColor(Color value) { }

	private void set_startColor_Injected(ref Color value) { }

	[Obsolete("Use startColor, endColor or colorGradient instead.", False)]
	public void SetColors(Color start, Color end) { }

}

