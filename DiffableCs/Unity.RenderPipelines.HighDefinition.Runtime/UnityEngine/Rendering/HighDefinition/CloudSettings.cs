namespace UnityEngine.Rendering.HighDefinition;

public abstract class CloudSettings : VolumeComponent
{
	private static Dictionary<Type, Int32> cloudUniqueIDs; //Field offset: 0x0

	private static CloudSettings() { }

	protected CloudSettings() { }

	public abstract Type GetCloudRendererType() { }

	public override int GetHashCode(Camera camera) { }

	public static int GetUniqueID() { }

	public static int GetUniqueID(Type type) { }

}

