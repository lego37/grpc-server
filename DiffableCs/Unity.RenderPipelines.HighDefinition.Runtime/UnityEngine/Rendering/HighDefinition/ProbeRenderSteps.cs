namespace UnityEngine.Rendering.HighDefinition;

[Flags]
public enum ProbeRenderSteps
{
	None = 0,
	CubeFace0 = 1,
	CubeFace1 = 2,
	CubeFace2 = 4,
	CubeFace3 = 8,
	CubeFace4 = 16,
	CubeFace5 = 32,
	Planar = 64,
	IncrementRenderCount = 128,
	ReflectionProbeMask = 191,
	PlanarProbeMask = 192,
}

