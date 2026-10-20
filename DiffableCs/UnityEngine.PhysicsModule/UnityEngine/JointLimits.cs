namespace UnityEngine;

public struct JointLimits
{
	private float m_Min; //Field offset: 0x0
	private float m_Max; //Field offset: 0x4
	private float m_Bounciness; //Field offset: 0x8
	private float m_BounceMinVelocity; //Field offset: 0xC
	private float m_ContactDistance; //Field offset: 0x10
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("minBounce and maxBounce are replaced by a single JointLimits.bounciness for both limit ends.", True)]
	public float minBounce; //Field offset: 0x14
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("minBounce and maxBounce are replaced by a single JointLimits.bounciness for both limit ends.", True)]
	public float maxBounce; //Field offset: 0x18

}

