namespace UnityEngine.Rendering.HighDefinition;

[DefaultMember("Item")]
public sealed class DiffusionProfileSettings : ScriptableObject, IVersionable<Version>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__34_0(DiffusionProfileSettings d) { }

		internal void <.cctor>b__34_1(DiffusionProfileSettings d) { }

	}

	private enum Version
	{
		Initial = 0,
		DiffusionProfileRework = 1,
		SplitScatteringDistance = 2,
	}

	private static readonly MigrationDescription<Version, DiffusionProfileSettings> k_Migration; //Field offset: 0x0
	[SerializeField]
	internal DiffusionProfile profile; //Field offset: 0x18
	internal Vector4 worldScaleAndFilterRadiusAndThicknessRemap; //Field offset: 0x20
	internal Vector4 shapeParamAndMaxScatterDist; //Field offset: 0x30
	internal Vector4 transmissionTintAndFresnel0; //Field offset: 0x40
	internal Vector4 disabledTransmissionTintAndFresnel0; //Field offset: 0x50
	internal int updateCount; //Field offset: 0x60
	[SerializeField]
	private Version m_Version; //Field offset: 0x64
	[Obsolete("Profiles are obsolete, only one diffusion profile per asset is allowed.")]
	internal DiffusionProfile[] profiles; //Field offset: 0x68

	public float indexOfRefraction
	{
		 get { } //Length: 28
		 set { } //Length: 50
	}

	[Obsolete("Profiles are obsolete, only one diffusion profile per asset is allowed.")]
	internal DiffusionProfile Item
	{
		internal get { } //Length: 5
	}

	public float maximumRadius
	{
		 get { } //Length: 28
	}

	public Color scatteringDistance
	{
		 get { } //Length: 103
		 set { } //Length: 320
	}

	public Color transmissionTint
	{
		 get { } //Length: 33
		 set { } //Length: 61
	}

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.DiffusionProfileSettings.Version>.version
	{
		private get { } //Length: 4
		private set { } //Length: 4
	}

	public float worldScale
	{
		 get { } //Length: 28
		 set { } //Length: 50
	}

	private static DiffusionProfileSettings() { }

	public DiffusionProfileSettings() { }

	public float get_indexOfRefraction() { }

	internal DiffusionProfile get_Item(int index) { }

	public float get_maximumRadius() { }

	public Color get_scatteringDistance() { }

	public Color get_transmissionTint() { }

	public float get_worldScale() { }

	internal bool HasChanged(int update) { }

	private void OnEnable() { }

	public void set_indexOfRefraction(float value) { }

	public void set_scatteringDistance(Color value) { }

	public void set_transmissionTint(Color value) { }

	public void set_worldScale(float value) { }

	internal void SetDefaultParams() { }

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.DiffusionProfileSettings.Version>.get_version() { }

	private override void UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.DiffusionProfileSettings.Version>.set_version(Version value) { }

	internal void UpdateCache() { }

}

