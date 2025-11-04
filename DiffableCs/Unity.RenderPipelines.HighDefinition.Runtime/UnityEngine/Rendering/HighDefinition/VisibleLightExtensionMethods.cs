namespace UnityEngine.Rendering.HighDefinition;

[Extension]
internal static class VisibleLightExtensionMethods
{
	internal struct VisibleLightAxisAndPosition
	{
		public Vector3 Position; //Field offset: 0x0
		public Vector3 Forward; //Field offset: 0xC
		public Vector3 Up; //Field offset: 0x18
		public Vector3 Right; //Field offset: 0x24

	}


	[Extension]
	public static VisibleLightAxisAndPosition GetAxisAndPosition(VisibleLight value) { }

	[Extension]
	public static Vector3 GetForward(VisibleLight value) { }

	[Extension]
	public static Vector3 GetPosition(VisibleLight value) { }

	[Extension]
	public static Vector3 GetRight(VisibleLight value) { }

	[Extension]
	public static Vector3 GetUp(VisibleLight value) { }

}

