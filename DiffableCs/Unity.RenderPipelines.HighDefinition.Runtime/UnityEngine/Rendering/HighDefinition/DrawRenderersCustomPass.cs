namespace UnityEngine.Rendering.HighDefinition;

public class DrawRenderersCustomPass : CustomPass
{
	[CompilerGenerated]
	private sealed class <RegisterMaterialForInspector>d__34 : IEnumerable<Material>, IEnumerable, IEnumerator<Material>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Material <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public DrawRenderersCustomPass <>4__this; //Field offset: 0x28

		private override Material System.Collections.Generic.IEnumerator<UnityEngine.Material>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <RegisterMaterialForInspector>d__34(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Material> System.Collections.Generic.IEnumerable<UnityEngine.Material>.GetEnumerator() { }

		[DebuggerHidden]
		private override Material System.Collections.Generic.IEnumerator<UnityEngine.Material>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal enum OverrideMaterialMode
	{
		None = 0,
		Material = 1,
		Shader = 2,
	}

	internal enum ShaderPass
	{
		DepthPrepass = 1,
		Forward = 0,
	}

	private static ShaderTagId[] forwardShaderTags; //Field offset: 0x0
	private static ShaderTagId[] depthShaderTags; //Field offset: 0x8
	[SerializeField]
	internal bool filterFoldout; //Field offset: 0x90
	[SerializeField]
	internal bool rendererFoldout; //Field offset: 0x91
	public RenderQueueType renderQueueType; //Field offset: 0x94
	public LayerMask layerMask; //Field offset: 0x98
	public SortingCriteria sortingCriteria; //Field offset: 0x9C
	public OverrideMaterialMode overrideMode; //Field offset: 0xA0
	public Material overrideMaterial; //Field offset: 0xA8
	[SerializeField]
	private int overrideMaterialPassIndex; //Field offset: 0xB0
	public string overrideMaterialPassName; //Field offset: 0xB8
	public Shader overrideShader; //Field offset: 0xC0
	[SerializeField]
	private int overrideShaderPassIndex; //Field offset: 0xC8
	public string overrideShaderPassName; //Field offset: 0xD0
	public bool overrideDepthState; //Field offset: 0xD8
	public CompareFunction depthCompareFunction; //Field offset: 0xDC
	public bool depthWrite; //Field offset: 0xE0
	public bool overrideStencil; //Field offset: 0xE1
	public int stencilReferenceValue; //Field offset: 0xE4
	public int stencilWriteMask; //Field offset: 0xE8
	public int stencilReadMask; //Field offset: 0xEC
	public CompareFunction stencilCompareFunction; //Field offset: 0xF0
	public StencilOp stencilPassOperation; //Field offset: 0xF4
	public StencilOp stencilFailOperation; //Field offset: 0xF8
	public StencilOp stencilDepthFailOperation; //Field offset: 0xFC
	public ShaderPass shaderPass; //Field offset: 0x100
	private int fadeValueId; //Field offset: 0x104
	private ShaderTagId[] cachedShaderTagIDs; //Field offset: 0x108

	public DrawRenderersCustomPass() { }

	protected virtual void AggregateCullingParameters(ref ScriptableCullingParameters cullingParameters, HDCamera hdCamera) { }

	protected virtual void Execute(CustomPassContext ctx) { }

	private ShaderTagId[] GetShaderTagIds() { }

	[IteratorStateMachine(typeof(<RegisterMaterialForInspector>d__34))]
	public virtual IEnumerable<Material> RegisterMaterialForInspector() { }

	protected virtual void Setup(ScriptableRenderContext renderContext, CommandBuffer cmd) { }

}

