namespace UnityEngine.Rendering.HighDefinition;

public class CustomPassAOVBuffers
{
	internal enum OutputType
	{
		CustomPassBuffer = 0,
		Camera = 1,
	}

	public CustomPassInjectionPoint injectionPoint; //Field offset: 0x10
	public OutputType outputType; //Field offset: 0x14

	public CustomPassAOVBuffers(CustomPassInjectionPoint injectionPoint, OutputType outputType) { }

}

