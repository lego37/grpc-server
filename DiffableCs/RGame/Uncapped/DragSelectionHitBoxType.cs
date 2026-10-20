namespace Uncapped;

public enum DragSelectionHitBoxType
{
	None = 0,
	BoundingSphere_UnitRadius = 1,
	AxisAlignedBoundingBox_UnitRadius = 2,
	IndividualColliders = 3,
	BoundingSphere_CompositeCollider = 4,
	AxisAlignedBoundingBox_CompositeCollider = 5,
	BoundingSphere_IndividualMeshes = 6,
	AxisAlignedBoundingBox_IndividualMeshes = 7,
	BoundingSphere_CompositeMesh = 8,
	AxisAlignedBoundingBox_CompositeMesh = 9,
}

