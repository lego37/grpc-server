namespace UnityEngine.Rendering.HighDefinition;

internal struct CameraData
{
	public uint width; //Field offset: 0x0
	public uint height; //Field offset: 0x4
	public bool skyEnabled; //Field offset: 0x8
	public bool fogEnabled; //Field offset: 0x9
	public AccelerationStructureSize accelSize; //Field offset: 0x10
	public float accumulatedWeight; //Field offset: 0x20
	public uint currentIteration; //Field offset: 0x24

	public void ResetIteration() { }

}

