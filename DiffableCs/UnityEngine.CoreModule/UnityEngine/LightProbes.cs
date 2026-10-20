namespace UnityEngine;

[NativeHeader("Runtime/Export/Graphics/Graphics.bindings.h")]
public sealed class LightProbes : object
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action lightProbesUpdated; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action tetrahedralizationCompleted; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action needsRetetrahedralization; //Field offset: 0x10

	public static event Action lightProbesUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 266
		[CompilerGenerated]
		 remove { } //Length: 266
	}

	public static event Action needsRetetrahedralization
	{
		[CompilerGenerated]
		 add { } //Length: 266
		[CompilerGenerated]
		 remove { } //Length: 266
	}

	public static event Action tetrahedralizationCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 266
		[CompilerGenerated]
		 remove { } //Length: 266
	}

	public SphericalHarmonicsL2[] bakedProbes
	{
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("GetBakedCoefficients")]
		 get { } //Length: 78
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("SetBakedCoefficients")]
		 set { } //Length: 93
	}

	public int cellCount
	{
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("GetTetrahedraSize")]
		 get { } //Length: 78
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("Use bakedProbes instead.", True)]
	public Single[] coefficients
	{
		 get { } //Length: 55
		 set { } //Length: 3
	}

	public int count
	{
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("GetLightProbeCount")]
		 get { } //Length: 78
	}

	public Vector3[] positions
	{
		[FreeFunction(HasExplicitThis = True)]
		[NativeName("GetLightProbePositions")]
		 get { } //Length: 78
	}

	private LightProbes() { }

	[CompilerGenerated]
	public static void add_lightProbesUpdated(Action value) { }

	[CompilerGenerated]
	public static void add_needsRetetrahedralization(Action value) { }

	[CompilerGenerated]
	public static void add_tetrahedralizationCompleted(Action value) { }

	[FreeFunction]
	internal static bool AreLightProbesAllowed(Renderer renderer) { }

	public static void CalculateInterpolatedLightAndOcclusionProbes(List<Vector3> positions, List<SphericalHarmonicsL2> lightProbes, List<Vector4> occlusionProbes) { }

	public static void CalculateInterpolatedLightAndOcclusionProbes(Vector3[] positions, SphericalHarmonicsL2[] lightProbes, Vector4[] occlusionProbes) { }

	[FreeFunction]
	[NativeName("CalculateInterpolatedLightAndOcclusionProbes")]
	internal static void CalculateInterpolatedLightAndOcclusionProbes_Internal(Vector3[] positions, int positionsCount, SphericalHarmonicsL2[] lightProbes, Vector4[] occlusionProbes) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("GetBakedCoefficients")]
	public SphericalHarmonicsL2[] get_bakedProbes() { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("GetTetrahedraSize")]
	public int get_cellCount() { }

	public Single[] get_coefficients() { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("GetLightProbeCount")]
	public int get_count() { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("GetLightProbePositions")]
	public Vector3[] get_positions() { }

	[FreeFunction]
	[NativeName("GetLightProbeCount")]
	internal static int GetCount() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("Use GetInterpolatedProbe instead.", True)]
	public void GetInterpolatedLightProbe(Vector3 position, Renderer renderer, Single[] coefficients) { }

	[FreeFunction]
	public static void GetInterpolatedProbe(Vector3 position, Renderer renderer, out SphericalHarmonicsL2 probe) { }

	private static void GetInterpolatedProbe_Injected(ref Vector3 position, Renderer renderer, out SphericalHarmonicsL2 probe) { }

	[RequiredByNativeCode]
	private static void Internal_CallLightProbesUpdatedFunction() { }

	[RequiredByNativeCode]
	private static void Internal_CallNeedsRetetrahedralizationFunction() { }

	[RequiredByNativeCode]
	private static void Internal_CallTetrahedralizationCompletedFunction() { }

	[CompilerGenerated]
	public static void remove_lightProbesUpdated(Action value) { }

	[CompilerGenerated]
	public static void remove_needsRetetrahedralization(Action value) { }

	[CompilerGenerated]
	public static void remove_tetrahedralizationCompleted(Action value) { }

	[FreeFunction(HasExplicitThis = True)]
	[NativeName("SetBakedCoefficients")]
	public void set_bakedProbes(SphericalHarmonicsL2[] value) { }

	public void set_coefficients(Single[] value) { }

	[FreeFunction]
	public static void Tetrahedralize() { }

	[FreeFunction]
	public static void TetrahedralizeAsync() { }

}

