namespace UnityEngine.Rendering.HighDefinition;

[AddComponentMenu("Rendering/Planar Reflection Probe")]
[ExecuteAlways]
public sealed class PlanarReflectionProbe : HDProbe, IVersionable<PlanarProbeVersion>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__18_0(PlanarReflectionProbe p) { }

		internal void <.cctor>b__18_1(PlanarReflectionProbe p) { }

		internal void <.cctor>b__18_2(PlanarReflectionProbe t) { }

		internal void <.cctor>b__18_3(PlanarReflectionProbe t) { }

		internal void <.cctor>b__18_4(PlanarReflectionProbe p) { }

	}

	private enum PlanarProbeVersion
	{
		Initial = 0,
		First = 2,
		CaptureSettings = 3,
		ProbeSettings = 4,
		SeparatePassThrough = 5,
		UpgradeFrameSettingsToStruct = 6,
		PlanarResolutionScalability = 7,
	}

	private static readonly MigrationDescription<PlanarProbeVersion, PlanarReflectionProbe> k_PlanarProbeMigration; //Field offset: 0x0
	[SerializeField]
	private Vector3 m_LocalReferencePosition; //Field offset: 0x4C8
	[FormerlySerializedAs("m_Version")]
	[FormerlySerializedAs("version")]
	[SerializeField]
	private int m_PlanarProbeVersion; //Field offset: 0x4D4
	[FormerlySerializedAs("m_CaptureNearPlane")]
	[Obsolete("For data migration")]
	[SerializeField]
	private float m_ObsoleteCaptureNearPlane; //Field offset: 0x4D8
	[FormerlySerializedAs("m_CaptureFarPlane")]
	[Obsolete("For data migration")]
	[SerializeField]
	private float m_ObsoleteCaptureFarPlane; //Field offset: 0x4DC
	[FormerlySerializedAs("m_OverrideFieldOfView")]
	[Obsolete("For data migration")]
	[SerializeField]
	private bool m_ObsoleteOverrideFieldOfView; //Field offset: 0x4E0
	[FormerlySerializedAs("m_FieldOfViewOverride")]
	[Obsolete("For data migration")]
	[SerializeField]
	private float m_ObsoleteFieldOfViewOverride; //Field offset: 0x4E4

	public Vector3 localReferencePosition
	{
		 get { } //Length: 25
		 set { } //Length: 22
	}

	public Vector3 referencePosition
	{
		 get { } //Length: 247
	}

	private override PlanarProbeVersion UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.PlanarReflectionProbe.PlanarProbeVersion>.version
	{
		private get { } //Length: 7
		private set { } //Length: 7
	}

	private static PlanarReflectionProbe() { }

	public PlanarReflectionProbe() { }

	private void Awake() { }

	public Vector3 get_localReferencePosition() { }

	public Vector3 get_referencePosition() { }

	public void set_localReferencePosition(Vector3 value) { }

	private override PlanarProbeVersion UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.PlanarReflectionProbe.PlanarProbeVersion>.get_version() { }

	private override void UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.PlanarReflectionProbe.PlanarProbeVersion>.set_version(PlanarProbeVersion value) { }

}

