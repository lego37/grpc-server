namespace UnityEngine;

[NativeClass("TextRenderingPrivate::TextMesh")]
[NativeHeader("Modules/TextRendering/Public/TextMesh.h")]
[RequireComponent(typeof(Transform), typeof(MeshRenderer))]
public sealed class TextMesh : Component
{

	public string text
	{
		 set { } //Length: 93
	}

	public void set_text(string value) { }

}

