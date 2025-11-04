namespace UnityEngine.Rendering;

[Extension]
internal static class BC6HExtensions
{

	[Extension]
	public static void BC6HEncodeFastCubemap(CommandBuffer cmb, RenderTargetIdentifier source, int sourceSize, RenderTargetIdentifier target, int fromMip, int toMip, int targetArrayIndex = 0) { }

}

