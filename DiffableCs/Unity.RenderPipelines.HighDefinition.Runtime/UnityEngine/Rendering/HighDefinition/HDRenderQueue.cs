namespace UnityEngine.Rendering.HighDefinition;

[Extension]
internal static class HDRenderQueue
{
	internal enum OpaqueRenderQueue
	{
		Default = 0,
		AfterPostProcessing = 1,
	}

	internal enum Priority
	{
		Background = 1000,
		Opaque = 2000,
		OpaqueDecal = 2225,
		OpaqueAlphaTest = 2450,
		OpaqueDecalAlphaTest = 2475,
		OpaqueLast = 2500,
		AfterPostprocessOpaque = 2501,
		AfterPostprocessOpaqueAlphaTest = 2510,
		PreRefractionFirst = 2650,
		PreRefraction = 2750,
		PreRefractionLast = 2850,
		TransparentFirst = 2900,
		Transparent = 3000,
		TransparentLast = 3100,
		LowTransparentFirst = 3300,
		LowTransparent = 3400,
		LowTransparentLast = 3500,
		AfterPostprocessTransparentFirst = 3600,
		AfterPostprocessTransparent = 3700,
		AfterPostprocessTransparentLast = 3800,
		Overlay = 4000,
	}

	internal enum RenderQueueType
	{
		Background = 0,
		Opaque = 1,
		AfterPostProcessOpaque = 2,
		PreRefraction = 3,
		Transparent = 4,
		LowTransparent = 5,
		AfterPostprocessTransparent = 6,
		Overlay = 7,
		Unknown = 8,
	}

	internal enum TransparentRenderQueue
	{
		BeforeRefraction = 0,
		Default = 1,
		LowResolution = 2,
		AfterPostProcessing = 3,
	}

	private const int k_TransparentPriorityQueueRangeStep = 100; //Field offset: 0x0
	public const int sortingPriorityRange = 50; //Field offset: 0x0
	public const int meshDecalPriorityRange = 50; //Field offset: 0x0
	public static readonly RenderQueueRange k_RenderQueue_OpaqueNoAlphaTest; //Field offset: 0x0
	public static readonly RenderQueueRange k_RenderQueue_OpaqueAlphaTest; //Field offset: 0x8
	public static readonly RenderQueueRange k_RenderQueue_OpaqueDecalAndAlphaTest; //Field offset: 0x10
	public static readonly RenderQueueRange k_RenderQueue_AllOpaque; //Field offset: 0x18
	public static readonly RenderQueueRange k_RenderQueue_AfterPostProcessOpaque; //Field offset: 0x20
	public static readonly RenderQueueRange k_RenderQueue_PreRefraction; //Field offset: 0x28
	public static readonly RenderQueueRange k_RenderQueue_Transparent; //Field offset: 0x30
	public static readonly RenderQueueRange k_RenderQueue_TransparentWithLowRes; //Field offset: 0x38
	public static readonly RenderQueueRange k_RenderQueue_LowTransparent; //Field offset: 0x40
	public static readonly RenderQueueRange k_RenderQueue_AllTransparent; //Field offset: 0x48
	public static readonly RenderQueueRange k_RenderQueue_AllTransparentWithLowRes; //Field offset: 0x50
	public static readonly RenderQueueRange k_RenderQueue_AfterPostProcessTransparent; //Field offset: 0x58
	public static readonly RenderQueueRange k_RenderQueue_Overlay; //Field offset: 0x60
	public static readonly RenderQueueRange k_RenderQueue_All; //Field offset: 0x68

	private static HDRenderQueue() { }

	public static int ChangeType(RenderQueueType targetType, int offset = 0, bool alphaTest = false, bool receiveDecal = false) { }

	[Extension]
	public static int Clamps(RenderQueueRange range, int value) { }

	public static int ClampsTransparentRangePriority(int value) { }

	[Extension]
	public static bool Contains(RenderQueueRange range, int value) { }

	public static RenderQueueType ConvertFromOpaqueRenderQueue(OpaqueRenderQueue opaqueRenderQueue) { }

	public static RenderQueueType ConvertFromTransparentRenderQueue(TransparentRenderQueue transparentRenderqueue) { }

	public static OpaqueRenderQueue ConvertToOpaqueRenderQueue(RenderQueueType renderQueue) { }

	public static TransparentRenderQueue ConvertToTransparentRenderQueue(RenderQueueType renderQueue) { }

	public static RenderQueueType GetOpaqueEquivalent(RenderQueueType type) { }

	public static string GetShaderTagValue(int index) { }

	public static RenderQueueType GetTransparentEquivalent(RenderQueueType type) { }

	public static RenderQueueType GetTypeByRenderQueueValue(int renderQueue) { }

	internal static RenderQueueType MigrateRenderQueueToHDRP10(RenderQueueType renderQueue) { }

}

