namespace MagicaCloth2;

public struct ClothParameters
{
	public float gravity; //Field offset: 0x0
	public float3 gravityDirection; //Field offset: 0x4
	public float gravityFalloff; //Field offset: 0x10
	public float stablizationTimeAfterReset; //Field offset: 0x14
	public float blendWeight; //Field offset: 0x18
	public float4x4 dampingCurveData; //Field offset: 0x1C
	public float4x4 radiusCurveData; //Field offset: 0x5C
	public ClothNormalAxis normalAxis; //Field offset: 0x9C
	public float rotationalInterpolation; //Field offset: 0xA0
	public float rootRotation; //Field offset: 0xA4
	public InertiaConstraintParams inertiaConstraint; //Field offset: 0xA8
	public TetherConstraintParams tetherConstraint; //Field offset: 0xD0
	public DistanceConstraintParams distanceConstraint; //Field offset: 0xD8
	public TriangleBendingConstraintParams triangleBendingConstraint; //Field offset: 0x11C
	public AngleConstraintParams angleConstraint; //Field offset: 0x124
	public MotionConstraintParams motionConstraint; //Field offset: 0x1B8
	public ColliderCollisionConstraintParams colliderCollisionConstraint; //Field offset: 0x248
	public SelfCollisionConstraintParams selfCollisionConstraint; //Field offset: 0x254
	public WindParams wind; //Field offset: 0x2A0

}

