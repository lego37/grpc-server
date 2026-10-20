namespace UnityEngine;

[NativeHeader("Modules/Audio/Public/ScriptBindings/Audio.bindings.h")]
[StaticAccessor("GetAudioManager()", StaticAccessorType::Dot (0))]
public sealed class AudioSettings
{
	internal sealed class AudioConfigurationChangeHandler : MulticastDelegate
	{

		public AudioConfigurationChangeHandler(object object, IntPtr method) { }

		public override void Invoke(bool deviceWasChanged) { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static AudioConfigurationChangeHandler OnAudioConfigurationChanged; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action OnAudioSystemShuttingDown; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action OnAudioSystemStartedUp; //Field offset: 0x10

	public static double dspTime
	{
		[NativeMethod(Name = "GetDSPTime", IsThreadSafe = True)]
		 get { } //Length: 69
	}

	[NativeMethod(Name = "GetDSPTime", IsThreadSafe = True)]
	public static double get_dspTime() { }

	public static AudioConfiguration GetConfiguration() { }

	private static void GetConfiguration_Injected(out AudioConfiguration ret) { }

	[RequiredByNativeCode]
	internal static void InvokeOnAudioConfigurationChanged(bool deviceWasChanged) { }

	[RequiredByNativeCode]
	internal static void InvokeOnAudioSystemShuttingDown() { }

	[RequiredByNativeCode]
	internal static void InvokeOnAudioSystemStartedUp() { }

	public static bool Reset(AudioConfiguration config) { }

	[NativeMethod(Name = "AudioSettings::SetConfiguration", IsFreeFunction = True)]
	[NativeThrows]
	private static bool SetConfiguration(AudioConfiguration config) { }

	private static bool SetConfiguration_Injected(ref AudioConfiguration config) { }

}

