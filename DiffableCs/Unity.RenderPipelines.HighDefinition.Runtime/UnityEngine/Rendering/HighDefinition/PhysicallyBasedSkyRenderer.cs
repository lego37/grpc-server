namespace UnityEngine.Rendering.HighDefinition;

internal class PhysicallyBasedSkyRenderer : SkyRenderer
{
	private class PrecomputationCache
	{
		private class RefCountedData
		{
			public int refCount; //Field offset: 0x10
			public PrecomputationData data; //Field offset: 0x18

			public RefCountedData() { }

		}

		private ObjectPool<RefCountedData> m_DataPool; //Field offset: 0x10
		private Dictionary<Int32, RefCountedData> m_CachedData; //Field offset: 0x18

		public PrecomputationCache() { }

		public PrecomputationData Get(BuiltinSkyParameters builtinParams, int hash) { }

		public void Release(int hash) { }

	}

	private class PrecomputationData
	{
		private RTHandle m_GroundIrradianceTable; //Field offset: 0x10
		private RTHandle m_MultiScatteringLut; //Field offset: 0x18
		private RTHandle[] m_InScatteredRadianceTables; //Field offset: 0x20

		public PrecomputationData() { }

		public void Allocate(BuiltinSkyParameters builtinParams) { }

		private RTHandle AllocateGroundIrradianceTable() { }

		private RTHandle AllocateInScatteredRadianceTable(int index) { }

		public void BindBuffers(MaterialPropertyBlock mpb) { }

		public void BindGlobalBuffers(CommandBuffer cmd) { }

		private void PrecomputeTables(CommandBuffer cmd) { }

		public void Release() { }

		private void RenderMultiScatteringLut(CommandBuffer cmd) { }

	}

	private static MaterialPropertyBlock s_PbrSkyMaterialProperties; //Field offset: 0x0
	private static PrecomputationCache s_PrecomputaionCache; //Field offset: 0x8
	private static GraphicsFormat s_ColorFormat; //Field offset: 0x10
	private static ComputeShader s_SkyLUTGenerator; //Field offset: 0x18
	private static int s_MultiScatteringKernel; //Field offset: 0x20
	private static ComputeShader s_GroundIrradiancePrecomputationCS; //Field offset: 0x28
	private static ComputeShader s_InScatteredRadiancePrecomputationCS; //Field offset: 0x30
	private int m_LastPrecomputationParamHash; //Field offset: 0x18
	private PrecomputationData m_PrecomputedData; //Field offset: 0x20
	private Material m_PbrSkyMaterial; //Field offset: 0x28
	private ShaderVariablesPhysicallyBasedSky m_ConstantBuffer; //Field offset: 0x30
	private int m_ShaderVariablesPhysicallyBasedSkyID; //Field offset: 0xF0

	private static PhysicallyBasedSkyRenderer() { }

	public PhysicallyBasedSkyRenderer() { }

	public virtual void Build() { }

	public virtual void Cleanup() { }

	private static Vector2 ComputeExponentialInterpolationParams(float k) { }

	private static float CornetteShanksPhasePartConstant(float anisotropy) { }

	public virtual void RenderSky(BuiltinSkyParameters builtinParams, bool renderForCubemap, bool renderSunDisk) { }

	public virtual void SetGlobalSkyData(CommandBuffer cmd, BuiltinSkyParameters builtinParams) { }

	protected virtual bool Update(BuiltinSkyParameters builtinParams) { }

	private void UpdateGlobalConstantBuffer(CommandBuffer cmd, BuiltinSkyParameters builtinParams) { }

}

