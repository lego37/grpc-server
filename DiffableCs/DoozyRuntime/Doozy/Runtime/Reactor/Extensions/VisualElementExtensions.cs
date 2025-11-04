namespace Doozy.Runtime.Reactor.Extensions;

[Extension]
public static class VisualElementExtensions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public VisualElement target; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal void <GetTexture2DReaction>b__0(Texture2D value) { }

	}


	[Extension]
	public static ColorReaction GetColorReaction(VisualElement target, PropertySetter<Color> setter) { }

	[Extension]
	public static FloatReaction GetFloatReaction(VisualElement target, PropertySetter<Single> setter) { }

	[Extension]
	public static IntReaction GetIntReaction(VisualElement target, PropertySetter<Int32> setter) { }

	[Extension]
	public static Texture2DReaction GetTexture2DReaction(VisualElement target, IEnumerable<Texture2D> textures = null) { }

	[Extension]
	public static Vector2Reaction GetVector2Reaction(VisualElement target, PropertySetter<Vector2> setter) { }

	[Extension]
	public static Vector3Reaction GetVector3Reaction(VisualElement target, PropertySetter<Vector3> setter) { }

}

