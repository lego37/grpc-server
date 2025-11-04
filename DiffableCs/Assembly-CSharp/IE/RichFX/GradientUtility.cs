namespace IE.RichFX;

public static class GradientUtility
{
	private static readonly GradientColorKey[] _defaultColorKeys; //Field offset: 0x0
	private static readonly GradientAlphaKey[] _defaultAlphaKeys; //Field offset: 0x8
	private static readonly Int32[] _colorKeyPropertyIDs; //Field offset: 0x10

	public static Gradient DefaultGradient
	{
		 get { } //Length: 200
	}

	private static GradientUtility() { }

	public static Gradient get_DefaultGradient() { }

	public static int GetColorKeyPropertyID(int index) { }

	public static void SetColorKeys(Material material, GradientColorKey[] colorKeys) { }

}

