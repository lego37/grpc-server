namespace Uncapped;

public struct VisualEffectHitEventProperty : IVisualEffectEventProperty, IEventProperty
{
	private const int ExpectedMaxRaycastHits = 8; //Field offset: 0x0
	private static RaycastHit[] WorkingRaycastHits; //Field offset: 0x0
	private static readonly float AttackPitch; //Field offset: 0x8
	[Tooltip("Check this field if the HitByEvent should play at the ground level, and without a rotation (ex. mortar splash)")]
	public bool IsHitByEventGrounded; //Field offset: 0x0
	[Tooltip("Check this field if the HitByEvent should parent to the transform of the collider the hit is detected at (or the root of the target if no collider)")]
	public bool AttachOnHit; //Field offset: 0x1
	[Tooltip("if True use melee collider for hit, if false use Range collider")]
	public bool UseMeleeColliders; //Field offset: 0x2

	private static VisualEffectHitEventProperty() { }

	private static Vector3 CalculateReasonableAttackOrigin(BoundingSphere defenderBounds, BoundingSphere attackerBounds, AttackConfig attackConfig) { }

	private static bool FindHitLocationFromRaycast(Vector3 position, Vector3 direction, IList<Collider> hitVfxColliders, out Vector3 hitLocation, out Transform hitTransform) { }

	private static Vector3 FindHitLocationOnClosestCollider(Vector3 attackOrigin, Vector3 hitLocation, IEnumerable<Collider> hitVfxColliders, out Transform hitTransform) { }

	private override void Uncapped.IVisualEffectEventProperty.PostSpawnApply(EventContext eventContext, VisualEffect ve) { }

	private override void Uncapped.IVisualEffectEventProperty.PreSpawnApply(EventContext eventContext) { }

}

