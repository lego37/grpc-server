namespace Uncapped;

public class CinematicControllerBakeIn : CinematicController
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__0_0; //Field offset: 0x8
		public static Action <>9__1_0; //Field offset: 0x10
		public static Action <>9__2_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void <CinematicFinished>b__2_0() { }

		internal void <OnSkipVideoPerformed>b__1_0() { }

		internal void <PlayIntroVideoStepSerializedCallback>b__0_0() { }

	}


	public CinematicControllerBakeIn() { }

	protected virtual void CinematicFinished(VideoPlayer _) { }

	protected virtual void OnSkipVideoPerformed(CallbackContext context) { }

	public void PlayIntroVideoStepSerializedCallback() { }

}

