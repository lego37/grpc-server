namespace UnityEngine.Rendering.HighDefinition;

[AddComponentMenu(null)]
[DisallowMultipleComponent]
[RequireComponent(typeof(ReflectionProbe))]
public sealed class HDAdditionalReflectionData : HDProbe, IAdditionalData, IVersionable<ReflectionProbeVersion>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__21_0(HDAdditionalReflectionData t) { }

		internal void <.cctor>b__21_1(HDAdditionalReflectionData t) { }

		internal void <.cctor>b__21_2(HDAdditionalReflectionData t) { }

		internal void <.cctor>b__21_3(HDAdditionalReflectionData t) { }

		internal void <.cctor>b__21_4(HDAdditionalReflectionData t) { }

		internal void <.cctor>b__21_5(HDAdditionalReflectionData t) { }

		internal void <.cctor>b__21_6(HDAdditionalReflectionData t) { }

		internal void <.cctor>b__21_7(HDAdditionalReflectionData t) { }

	}

	private enum ReflectionProbeVersion
	{
		First = 0,
		RemoveUsageOfLegacyProbeParamsForStocking = 1,
		HDProbeChild = 2,
		UseInfluenceVolume = 3,
		MergeEditors = 4,
		AddCaptureSettingsAndFrameSettings = 5,
		ModeAndTextures = 6,
		ProbeSettings = 7,
		SeparatePassThrough = 8,
		UpgradeFrameSettingsToStruct = 9,
	}

	private static readonly MigrationDescription<ReflectionProbeVersion, HDAdditionalReflectionData> k_ReflectionProbeMigration; //Field offset: 0x0
	private ReflectionProbe m_LegacyProbe; //Field offset: 0x4C8
	[FormerlySerializedAs("version")]
	[FormerlySerializedAs("m_Version")]
	[SerializeField]
	private int m_ReflectionProbeVersion; //Field offset: 0x4D0
	[FormerlySerializedAs("influenceShape")]
	[Obsolete("influenceShape is deprecated, use influenceVolume parameters instead")]
	[SerializeField]
	private InfluenceShape m_ObsoleteInfluenceShape; //Field offset: 0x4D4
	[FormerlySerializedAs("influenceSphereRadius")]
	[Obsolete("influenceSphereRadius is deprecated, use influenceVolume parameters instead")]
	[SerializeField]
	private float m_ObsoleteInfluenceSphereRadius; //Field offset: 0x4D8
	[FormerlySerializedAs("blendDistancePositive")]
	[Obsolete("blendDistancePositive is deprecated, use influenceVolume parameters instead")]
	[SerializeField]
	private Vector3 m_ObsoleteBlendDistancePositive; //Field offset: 0x4DC
	[FormerlySerializedAs("blendDistanceNegative")]
	[Obsolete("blendDistanceNegative is deprecated, use influenceVolume parameters instead")]
	[SerializeField]
	private Vector3 m_ObsoleteBlendDistanceNegative; //Field offset: 0x4E8
	[FormerlySerializedAs("blendNormalDistancePositive")]
	[Obsolete("blendNormalDistancePositive is deprecated, use influenceVolume parameters instead")]
	[SerializeField]
	private Vector3 m_ObsoleteBlendNormalDistancePositive; //Field offset: 0x4F4
	[FormerlySerializedAs("blendNormalDistanceNegative")]
	[Obsolete("blendNormalDistanceNegative is deprecated, use influenceVolume parameters instead")]
	[SerializeField]
	private Vector3 m_ObsoleteBlendNormalDistanceNegative; //Field offset: 0x500
	[FormerlySerializedAs("boxSideFadePositive")]
	[Obsolete("boxSideFadePositive is deprecated, use influenceVolume parameters instead")]
	[SerializeField]
	private Vector3 m_ObsoleteBoxSideFadePositive; //Field offset: 0x50C
	[FormerlySerializedAs("boxSideFadeNegative")]
	[Obsolete("boxSideFadeNegative is deprecated, use influenceVolume parameters instead")]
	[SerializeField]
	private Vector3 m_ObsoleteBoxSideFadeNegative; //Field offset: 0x518

	private ReflectionProbe reflectionProbe
	{
		private get { } //Length: 381
	}

	private override ReflectionProbeVersion UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDAdditionalReflectionData.ReflectionProbeVersion>.version
	{
		private get { } //Length: 7
		private set { } //Length: 7
	}

	private static HDAdditionalReflectionData() { }

	public HDAdditionalReflectionData() { }

	private void Awake() { }

	private ReflectionProbe get_reflectionProbe() { }

	public virtual void PrepareCulling() { }

	internal bool ReflectionProbeIsEnabled() { }

	private override ReflectionProbeVersion UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDAdditionalReflectionData.ReflectionProbeVersion>.get_version() { }

	private override void UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDAdditionalReflectionData.ReflectionProbeVersion>.set_version(ReflectionProbeVersion value) { }

}

