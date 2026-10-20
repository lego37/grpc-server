namespace UnityEngine.Rendering.HighDefinition;

public class MaterialDebugSettings
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ValueTuple`2<GUIContent, Int32>, String> <>9__16_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <FillWithProperties>b__16_0(ValueTuple<GUIContent, Int32> t) { }

	}

	public class MaterialItem
	{
		public string className; //Field offset: 0x10
		public Type surfaceDataType; //Field offset: 0x18
		public Type bsdfDataType; //Field offset: 0x20

		public MaterialItem() { }

	}

	private static bool isDebugViewMaterialInit; //Field offset: 0x0
	private const int kDebugViewMaterialBufferLength = 10; //Field offset: 0x0
	internal static GUIContent[] debugViewMaterialStrings; //Field offset: 0x8
	internal static Int32[] debugViewMaterialValues; //Field offset: 0x10
	internal static GUIContent[] debugViewEngineStrings; //Field offset: 0x18
	internal static Int32[] debugViewEngineValues; //Field offset: 0x20
	internal static GUIContent[] debugViewMaterialVaryingStrings; //Field offset: 0x28
	internal static Int32[] debugViewMaterialVaryingValues; //Field offset: 0x30
	internal static GUIContent[] debugViewMaterialPropertiesStrings; //Field offset: 0x38
	internal static Int32[] debugViewMaterialPropertiesValues; //Field offset: 0x40
	internal static GUIContent[] debugViewMaterialTextureStrings; //Field offset: 0x48
	internal static Int32[] debugViewMaterialTextureValues; //Field offset: 0x50
	public static GUIContent[] debugViewMaterialGBufferStrings; //Field offset: 0x58
	public static Int32[] debugViewMaterialGBufferValues; //Field offset: 0x60
	private static Dictionary<MaterialSharedProperty, Int32[]> s_MaterialPropertyMap; //Field offset: 0x68
	private static Single[] s_DebugViewMaterialOffsetedBuffer; //Field offset: 0x70
	public MaterialSharedProperty debugViewMaterialCommonValue; //Field offset: 0x10
	public Color materialValidateLowColor; //Field offset: 0x14
	public Color materialValidateHighColor; //Field offset: 0x24
	public Color materialValidateTrueMetalColor; //Field offset: 0x34
	public bool materialValidateTrueMetal; //Field offset: 0x44
	private Int32[] m_DebugViewMaterial; //Field offset: 0x48
	private int m_DebugViewEngine; //Field offset: 0x50
	private DebugViewVarying m_DebugViewVarying; //Field offset: 0x54
	private DebugViewProperties m_DebugViewProperties; //Field offset: 0x58
	private int m_DebugViewGBuffer; //Field offset: 0x5C
	internal int materialEnumIndex; //Field offset: 0x60

	public int debugViewEngine
	{
		 get { } //Length: 4
	}

	public int debugViewGBuffer
	{
		 get { } //Length: 4
	}

	public internal Int32[] debugViewMaterial
	{
		 get { } //Length: 5
		internal set { } //Length: 474
	}

	public DebugViewProperties debugViewProperties
	{
		 get { } //Length: 4
	}

	public DebugViewVarying debugViewVarying
	{
		 get { } //Length: 4
	}

	private static MaterialDebugSettings() { }

	public MaterialDebugSettings() { }

	private static void BuildDebugRepresentation() { }

	public void DisableMaterialDebug() { }

	private static void FillMaterialsInfos(List<MaterialItem> materialItems) { }

	private static void FillWithProperties(Type type, ref List<GUIContent>& debugViewMaterialStringsList, ref List<Int32>& debugViewMaterialValuesList, string className = "") { }

	private static void FillWithPropertiesEnum(Type type, ref List<GUIContent>& debugViewMaterialStringsList, ref List<Int32>& debugViewMaterialValuesList, string prefix) { }

	public int get_debugViewEngine() { }

	public int get_debugViewGBuffer() { }

	public Int32[] get_debugViewMaterial() { }

	public DebugViewProperties get_debugViewProperties() { }

	public DebugViewVarying get_debugViewVarying() { }

	private static List<MaterialItem> GetAllMaterialDatas() { }

	internal Single[] GetDebugMaterialIndexes() { }

	public bool IsDebugDisplayEnabled() { }

	public bool IsDebugGBufferEnabled() { }

	public bool IsDebugViewMaterialEnabled() { }

	internal void set_debugViewMaterial(Int32[] value) { }

	public void SetDebugViewCommonMaterialProperty(MaterialSharedProperty value) { }

	public void SetDebugViewEngine(int value) { }

	public void SetDebugViewGBuffer(int value) { }

	public void SetDebugViewMaterial(int value) { }

	public void SetDebugViewProperties(DebugViewProperties value) { }

	public void SetDebugViewVarying(DebugViewVarying value) { }

}

