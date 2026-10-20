namespace Uncapped;

[PluginAttr("?aiprogramDllPathIdxStandAlone")]
public class AIProgram
{
	internal sealed class AIAddAIArmyIdDelegate : MulticastDelegate
	{

		public AIAddAIArmyIdDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, uint armyId, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, uint armyId) { }

	}

	internal sealed class AICreateWorldDelegate : MulticastDelegate
	{

		public AICreateWorldDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(out Byte[] buffer, uint bytes, ref ulong handle, in IntPtr mapFrame, uint mapFrameSize, AsyncCallback callback, object object) { }

		public override int EndInvoke(ref ulong handle, IAsyncResult result) { }

		public override int Invoke(out Byte[] buffer, uint bytes, ref ulong handle, in IntPtr mapFrame, uint mapFrameSize) { }

	}

	internal sealed class AIDestroyDelegate : MulticastDelegate
	{

		public AIDestroyDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke() { }

	}

	internal sealed class AIDestroyWorldDelegate : MulticastDelegate
	{

		public AIDestroyWorldDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(ulong worldHandle) { }

	}

	internal sealed class AIInitDelegate : MulticastDelegate
	{

		public AIInitDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(bool enableProfiling, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(bool enableProfiling) { }

	}

	internal sealed class AIRemoveAIArmyIdDelegate : MulticastDelegate
	{

		public AIRemoveAIArmyIdDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, uint armyId, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, uint armyId) { }

	}

	internal sealed class AISetLogCallBackDelegate : MulticastDelegate
	{

		public AISetLogCallBackDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(LogCallBack cb, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(LogCallBack cb) { }

	}

	internal sealed class AISetLogFlagsDelegate : MulticastDelegate
	{

		public AISetLogFlagsDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(uint flags, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(uint flags) { }

	}

	internal sealed class AISpyOnSimFrameDelegate : MulticastDelegate
	{

		public AISpyOnSimFrameDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, uint armyId, in IntPtr buffer, uint bufferSize, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, uint armyId, in IntPtr buffer, uint bufferSize) { }

	}

	internal sealed class AIStepDelegate : MulticastDelegate
	{

		public AIStepDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, int gameTimeMS, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, int gameTimeMS) { }

	}

	internal sealed class AIUpdateLabelDelegate : MulticastDelegate
	{

		public AIUpdateLabelDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, uint labelType, in IntPtr buffer, uint bufferSize, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, uint labelType, in IntPtr buffer, uint bufferSize) { }

	}

	internal sealed class AIUpdateRuleDelegate : MulticastDelegate
	{

		public AIUpdateRuleDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, uint armyId, in IntPtr buffer, uint bufferSize, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, uint armyId, in IntPtr buffer, uint bufferSize) { }

	}

	internal sealed class AIUpdateSimFrameDelegate : MulticastDelegate
	{

		public AIUpdateSimFrameDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, uint armyId, in IntPtr buffer, uint bufferSize, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, uint armyId, in IntPtr buffer, uint bufferSize) { }

	}

	internal sealed class GetAIInputActionDelegate : MulticastDelegate
	{

		public GetAIInputActionDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ulong worldHandle, uint armyId, in IntPtr buffer, uint bufferSize, AsyncCallback callback, object object) { }

		public override int EndInvoke(IAsyncResult result) { }

		public override int Invoke(ulong worldHandle, uint armyId, in IntPtr buffer, uint bufferSize) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	internal sealed class LogCallBack : MulticastDelegate
	{

		public LogCallBack(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(SimLogType type, string data, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(SimLogType type, string data) { }

	}

	private const string FozzyLogicDllIdx = "?aiprogramDllPathIdxStandAlone"; //Field offset: 0x0
	public static readonly String[] PluginOptions; //Field offset: 0x0
	public static int PluginIdx; //Field offset: 0x8
	[PluginFunctionAttr("AIInit")]
	public static AIInitDelegate AIInit; //Field offset: 0x10
	[PluginFunctionAttr("AIDestroy")]
	public static AIDestroyDelegate AIDestroy; //Field offset: 0x18
	[PluginFunctionAttr("AIStep")]
	public static AIStepDelegate AIStep; //Field offset: 0x20
	[PluginFunctionAttr("AIUpdateSimFrame")]
	public static AIUpdateSimFrameDelegate AIUpdateSimFrame; //Field offset: 0x28
	[PluginFunctionAttr("AISpyOnSimFrame")]
	public static AISpyOnSimFrameDelegate AISpyOnSimFrame; //Field offset: 0x30
	[PluginFunctionAttr("AIUpdateLabel")]
	public static AIUpdateLabelDelegate AIUpdateLabel; //Field offset: 0x38
	[PluginFunctionAttr("GetAIInputAction")]
	public static GetAIInputActionDelegate GetAIInputAction; //Field offset: 0x40
	[PluginFunctionAttr("AIUpdateRule")]
	public static AIUpdateRuleDelegate AIUpdateRule; //Field offset: 0x48
	[PluginFunctionAttr("AISetLogCallBack")]
	public static AISetLogCallBackDelegate AISetLogCallBack; //Field offset: 0x50
	[PluginFunctionAttr("AISetLogFlags")]
	public static AISetLogFlagsDelegate AISetLogFlags; //Field offset: 0x58
	[PluginFunctionAttr("AIAddAIArmyId")]
	public static AIAddAIArmyIdDelegate AIAddAIArmyId; //Field offset: 0x60
	[PluginFunctionAttr("AIRemoveAIArmyId")]
	public static AIRemoveAIArmyIdDelegate AIRemoveAIArmyId; //Field offset: 0x68
	[PluginFunctionAttr("AICreateWorld")]
	public static AICreateWorldDelegate AICreateWorld; //Field offset: 0x70
	[PluginFunctionAttr("AIDestroyWorld")]
	public static AIDestroyWorldDelegate AIDestroyWorld; //Field offset: 0x78

	private static AIProgram() { }

	public AIProgram() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void BeforeScene() { }

	public int SetFuzzyLogicDll(int setDllTo) { }

}

