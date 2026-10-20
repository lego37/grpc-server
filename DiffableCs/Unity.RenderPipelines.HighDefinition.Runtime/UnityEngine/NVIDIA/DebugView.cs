namespace UnityEngine.NVIDIA;

internal class DebugView
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Object> <>9__17_5; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal object <InternalCreateWidget>b__17_5() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public Container<DLSSDebugFeatureInfos> c; //Field offset: 0x10

		public <>c__DisplayClass17_0() { }

		internal object <InternalCreateWidget>b__10() { }

		internal bool <InternalCreateWidget>b__6() { }

		internal object <InternalCreateWidget>b__7() { }

		internal object <InternalCreateWidget>b__8() { }

		internal object <InternalCreateWidget>b__9() { }

	}

	private class Container
	{
		public T data; //Field offset: 0x0

		public Container`1() { }

	}

	private class Data
	{
		public DeviceState deviceState; //Field offset: 0x10
		public bool dlssSupported; //Field offset: 0x14
		public Container<DLSSDebugFeatureInfos>[] dlssFeatureInfos; //Field offset: 0x18

		public Data() { }

	}

	private enum DeviceState
	{
		Unknown = 0,
		MissingPluginDLL = 1,
		DeviceCreationFailed = 2,
		Active = 3,
	}

	private const int MaxDebugRows = 4; //Field offset: 0x0
	private GraphicsDeviceDebugView m_DebugView; //Field offset: 0x10
	private Data m_Data; //Field offset: 0x18
	private Container m_DebugWidget; //Field offset: 0x20
	private Row[] m_DlssViewStateTableRows; //Field offset: 0x28
	private Container m_DlssViewStateTableHeader; //Field offset: 0x30
	private Table m_DlssViewStateTable; //Field offset: 0x38

	public DebugView() { }

	[CompilerGenerated]
	private object <InternalCreateWidget>b__17_1() { }

	[CompilerGenerated]
	private object <InternalCreateWidget>b__17_2() { }

	[CompilerGenerated]
	private object <InternalCreateWidget>b__17_3() { }

	[CompilerGenerated]
	private object <InternalCreateWidget>b__17_4() { }

	[CompilerGenerated]
	internal static string <InternalCreateWidget>g__resToString|17_0(uint a, uint b) { }

	private static void ClearFeatureStateContainer(Container<DLSSDebugFeatureInfos>[] containerArray) { }

	internal Widget CreateWidget() { }

	private Widget InternalCreateWidget() { }

	private void InternalReset() { }

	private void InternalUpdate() { }

	internal void Reset() { }

	private static void TranslateDlssFeatureArray(Container<DLSSDebugFeatureInfos>[] containerArray, in GraphicsDeviceDebugView debugView) { }

	internal void Update() { }

	private void UpdateDebugUITable() { }

}

