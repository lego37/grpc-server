namespace Vuplex.WebView;

public class StandaloneWebPlugin : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__12_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Start>b__12_0() { }

	}

	[CompilerGenerated]
	private readonly ICookieManager <CookieManager>k__BackingField; //Field offset: 0x20

	public override ICookieManager CookieManager
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public StandaloneWebPlugin() { }

	public override void ClearAllData() { }

	public override void CreateMaterial(Action<Material> callback) { }

	public override void EnableRemoteDebugging() { }

	[CompilerGenerated]
	public override ICookieManager get_CookieManager() { }

	public override void SetAutoplayEnabled(bool enabled) { }

	public override void SetCameraAndMicrophoneEnabled(bool enabled) { }

	public override void SetIgnoreCertificateErrors(bool ignore) { }

	public override void SetStorageEnabled(bool enabled) { }

	public override void SetUserAgent(bool mobile) { }

	public override void SetUserAgent(string userAgent) { }

	private void Start() { }

}

