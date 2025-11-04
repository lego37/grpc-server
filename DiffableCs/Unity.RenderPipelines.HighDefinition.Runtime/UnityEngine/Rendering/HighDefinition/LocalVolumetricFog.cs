namespace UnityEngine.Rendering.HighDefinition;

[AddComponentMenu("Rendering/Local Volumetric Fog")]
[ExecuteAlways]
public class LocalVolumetricFog : MonoBehaviour, IVersionable<Version>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__15_0(LocalVolumetricFog data) { }

		internal void <.cctor>b__15_1(LocalVolumetricFog data) { }

	}

	private enum Version
	{
		First = 0,
		ScaleIndependent = 1,
		FixUniformBlendDistanceToBeMetric = 2,
	}

	private static readonly MigrationDescription<Version, LocalVolumetricFog> k_Migration; //Field offset: 0x0
	public LocalVolumetricFogArtistParameters parameters; //Field offset: 0x20
	public Action OnTextureUpdated; //Field offset: 0xD0
	[SerializeField]
	private Version m_Version; //Field offset: 0xD8

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.LocalVolumetricFog.Version>.version
	{
		private get { } //Length: 7
		private set { } //Length: 7
	}

	private static LocalVolumetricFog() { }

	public LocalVolumetricFog() { }

	private void Awake() { }

	private void NotifyUpdatedTexure() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnValidate() { }

	internal void PrepareParameters(float time) { }

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.LocalVolumetricFog.Version>.get_version() { }

	private override void UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.LocalVolumetricFog.Version>.set_version(Version value) { }

}

