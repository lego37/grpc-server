namespace MagicaCloth2;

public static class Define
{
	internal enum Result
	{
		None = 0,
		Empty = 1,
		Success = 2,
		Cancel = 3,
		Process = 4,
		Warning = 10000,
		RenderMesh_UnknownWarning = 10100,
		RenderMesh_VertexWeightIs5BonesOrMore = 10101,
		Error = 20000,
		Init_InvalidData = 20100,
		Init_InvalidPaintMap = 20101,
		Init_PaintMapNotReadable = 20102,
		RenderSetup_Exception = 20200,
		RenderSetup_UnknownError = 20201,
		RenderSetup_InvalidSource = 20202,
		RenderSetup_NoMeshOnRenderer = 20203,
		RenderSetup_InvalidType = 20204,
		RenderSetup_Unreadable = 20205,
		RenderSetup_Over65535vertices = 20206,
		VirtualMesh_UnknownError = 20300,
		VirtualMesh_InvalidSetup = 20301,
		VirtualMesh_InvalidRenderData = 20302,
		VirtualMesh_ImportError = 20303,
		VirtualMesh_SelectionException = 20304,
		VirtualMesh_SelectionUnknownError = 20305,
		VirtualMesh_InvalidSelection = 20306,
		CreateCloth_Exception = 20400,
		CreateCloth_UnknownError = 20401,
		CreateCloth_InvalidCloth = 20402,
		CreateCloth_InvalidSerializeData = 20403,
		CreateCloth_InvalidSetupList = 20404,
		CreateCloth_NoRenderer = 20405,
		CreateCloth_InvalidPaintMap = 20406,
		CreateCloth_PaintMapNotReadable = 20407,
		CreateCloth_PaintMapCountMismatch = 20408,
		Reduction_Exception = 20500,
		Reduction_UnknownError = 20501,
		Reduction_InitError = 20502,
		Reduction_SameDistanceException = 20503,
		Reduction_SimpleDistanceException = 20504,
		Reduction_ShapeDistanceException = 20505,
		Reduction_MaxSideLengthZero = 20506,
		Reduction_OrganizationError = 20507,
		Reduction_StoreVirtualMeshError = 20508,
		Reduction_CalcAverageException = 20509,
		Optimize_Exception = 20600,
		ProxyMesh_Exception = 20700,
		ProxyMesh_UnknownError = 20701,
		ProxyMesh_ApplySelectionError = 20702,
		ProxyMesh_ConvertError = 20703,
		ProxyMesh_Over32767Vertices = 20704,
		ProxyMesh_Over32767Edges = 20705,
		ProxyMesh_Over32767Triangles = 20706,
		MappingMesh_Exception = 20800,
		MappingMesh_UnknownError = 20801,
		MappingMesh_ProxyError = 20802,
		ClothInit_Exception = 22000,
		ClothInit_FailedAddRenderer = 22001,
		ClothProcess_Exception = 22100,
		ClothProcess_UnknownError = 22101,
		ClothProcess_Invalid = 22102,
		ClothProcess_InvalidRenderHandleList = 22103,
		ClothProcess_GenerateSelectionError = 22104,
		ClothProcess_OverflowTeamCount4096 = 22105,
		Constraint_Exception = 22200,
		Constraint_UnknownError = 22201,
		Constraint_CreateDistanceException = 22202,
		Constraint_CreateTriangleBendingException = 22203,
		Constraint_CreateInertiaException = 22204,
		Constraint_CreateSelfCollisionException = 22205,
		MagicaMesh_UnknownError = 22500,
		MagicaMesh_Invalid = 22501,
		MagicaMesh_InvalidRenderer = 22502,
		MagicaMesh_InvalidMeshFilter = 22503,
	}

	internal static class System
	{
		public const string DefineSymbol = "MAGICACLOTH2"; //Field offset: 0x0
		public const float DistanceVelocityAttenuation = 0,3; //Field offset: 0x0
		public const float DistanceVerticalStiffness = 1; //Field offset: 0x0
		public const float DistanceHorizontalStiffness = 0,5; //Field offset: 0x0
		public const float TriangleBendingMaxAngle = 120; //Field offset: 0x0
		public const float VolumeMinAngle = 90; //Field offset: 0x0
		public const float MaxAngleLimit = 179; //Field offset: 0x0
		public const int AngleLimitIteration = 3; //Field offset: 0x0
		public const float AngleLimitAttenuation = 0,9; //Field offset: 0x0
		public const float MaxMovementSpeedLimit = 10; //Field offset: 0x0
		public const float MaxRotationSpeedLimit = 1440; //Field offset: 0x0
		public const float MaxParticleSpeedLimit = 10; //Field offset: 0x0
		public const int ExpandedColliderCount = 8; //Field offset: 0x0
		public const float TetherStretchVelocityAttenuation = 0,7; //Field offset: 0x0
		public const float ColliderCollisionDynamicFrictionRatio = 1; //Field offset: 0x0
		public const float CustomSkinningAngularAttenuation = 1; //Field offset: 0x0
		public const float CustomSkinningDistanceReduction = 0,6; //Field offset: 0x0
		public const float CustomSkinningDistancePow = 2; //Field offset: 0x0
		public const int SelfCollisionSolverIteration = 4; //Field offset: 0x0
		public const float SelfCollisionFixedMass = 100; //Field offset: 0x0
		public const float SelfCollisionFrictionMass = 10; //Field offset: 0x0
		public const float SelfCollisionClothMass = 50; //Field offset: 0x0
		public const float SelfCollisionSCR = 2; //Field offset: 0x0
		public static readonly float SelfCollisionPointTriangleAngleCos; //Field offset: 0x0
		public const int SelfCollisionIntersectDiv = 8; //Field offset: 0x0
		public const float SelfCollisionThicknessMin = 0,001; //Field offset: 0x0
		public const float SelfCollisionThicknessMax = 0,05; //Field offset: 0x0
		public const float ColliderCollisionStaticFrictionRatio = 1; //Field offset: 0x0
		public const float TetherCompressionVelocityAttenuation = 0,7; //Field offset: 0x0
		public const float TetherStiffnessWidth = 0,3; //Field offset: 0x0
		public const float TetherStretchLimit = 0,03; //Field offset: 0x0
		public const float Epsilon = 1E-08; //Field offset: 0x0
		public const float MinimumGridSize = 1E-05; //Field offset: 0x0
		public const int MaximumTeamCount = 4096; //Field offset: 0x0
		public const int DefaultSimulationFrequency = 90; //Field offset: 0x0
		public const int SimulationFrequency_Low = 30; //Field offset: 0x0
		public const int SimulationFrequency_Hi = 150; //Field offset: 0x0
		public const int DefaultMaxSimulationCountPerFrame = 3; //Field offset: 0x0
		public const int MaxSimulationCountPerFrame_Low = 1; //Field offset: 0x0
		public const int MaxSimulationCountPerFrame_Hi = 5; //Field offset: 0x0
		public const float SameSurfaceAngle = 80; //Field offset: 0x0
		public const bool ReductionEnable = True; //Field offset: 0x0
		public const float ReductionSameDistance = 0,001; //Field offset: 0x0
		public const bool ReductionDontMakeLine = True; //Field offset: 0x0
		public const float ReductionJoinPositionAdjustment = 1; //Field offset: 0x0
		public const int ReductionMaxStep = 100; //Field offset: 0x0
		public const int MaxProxyMeshVertexCount = 32767; //Field offset: 0x0
		public const int MaxProxyMeshEdgeCount = 32767; //Field offset: 0x0
		public const int MaxProxyMeshTriangleCount = 32767; //Field offset: 0x0
		public const float ProxyMeshTrianglePairAngle = 20; //Field offset: 0x0
		public const float ProxyMeshBoneClothTriangleAngle = 120; //Field offset: 0x0
		public const float FrictionMass = 3; //Field offset: 0x0
		public const float DepthMass = 5; //Field offset: 0x0
		public const float FrictionDampingRate = 0,6; //Field offset: 0x0
		public const float PositionAverageExponent = 0,5; //Field offset: 0x0
		public const float MaxRealVelocity = 0,5; //Field offset: 0x0
		public const float TetherCompressionStiffness = 1; //Field offset: 0x0
		public const float TetherStretchStiffness = 1; //Field offset: 0x0
		public const float WindMaxTime = 10000; //Field offset: 0x0
		public const float WindBaseSpeed = 7,5; //Field offset: 0x0

		private static System() { }

	}


}

