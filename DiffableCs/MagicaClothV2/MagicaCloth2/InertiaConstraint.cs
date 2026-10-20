namespace MagicaCloth2;

public class InertiaConstraint : IDisposable
{
	internal struct CenterData
	{
		public int centerTransformIndex; //Field offset: 0x0
		public float3 componentWorldPosition; //Field offset: 0x4
		public quaternion componentWorldRotation; //Field offset: 0x10
		public float3 oldComponentWorldPosition; //Field offset: 0x20
		public quaternion oldComponentWorldRotation; //Field offset: 0x2C
		public float3 frameComponentShiftVector; //Field offset: 0x3C
		public quaternion frameComponentShiftRotation; //Field offset: 0x48
		public float frameMovingSpeed; //Field offset: 0x58
		public float3 frameMovingDirection; //Field offset: 0x5C
		public float3 frameWorldPosition; //Field offset: 0x68
		public quaternion frameWorldRotation; //Field offset: 0x74
		public float3 frameWorldScale; //Field offset: 0x84
		public float3 frameLocalPosition; //Field offset: 0x90
		public float3 oldFrameWorldPosition; //Field offset: 0x9C
		public quaternion oldFrameWorldRotation; //Field offset: 0xA8
		public float3 oldFrameWorldScale; //Field offset: 0xB8
		public float3 nowWorldPosition; //Field offset: 0xC4
		public quaternion nowWorldRotation; //Field offset: 0xD0
		public float3 nowWorldScale; //Field offset: 0xE0
		public float3 oldWorldPosition; //Field offset: 0xEC
		public quaternion oldWorldRotation; //Field offset: 0xF8
		public float stepMoveInertiaRatio; //Field offset: 0x108
		public float stepRotationInertiaRatio; //Field offset: 0x10C
		public float3 stepVector; //Field offset: 0x110
		public quaternion stepRotation; //Field offset: 0x11C
		public float3 inertiaVector; //Field offset: 0x12C
		public quaternion inertiaRotation; //Field offset: 0x138
		public float stepMovingSpeed; //Field offset: 0x148
		public float3 stepMovingDirection; //Field offset: 0x14C
		public float angularVelocity; //Field offset: 0x158
		public float3 rotationAxis; //Field offset: 0x15C
		public float3 initLocalGravityDirection; //Field offset: 0x168

		internal void Initialize() { }

	}

	internal class ConstraintData
	{
		public ResultCode result; //Field offset: 0x10
		public CenterData centerData; //Field offset: 0x18
		public float3 initLocalGravityDirection; //Field offset: 0x18C

		public ConstraintData() { }

	}

	internal struct InertiaConstraintParams
	{
		public float worldInertia; //Field offset: 0x0
		public float movementSpeedLimit; //Field offset: 0x4
		public float rotationSpeedLimit; //Field offset: 0x8
		public float localInertia; //Field offset: 0xC
		public float depthInertia; //Field offset: 0x10
		public float centrifualAcceleration; //Field offset: 0x14
		public float particleSpeedLimit; //Field offset: 0x18
		public TeleportMode teleportMode; //Field offset: 0x1C
		public float teleportDistance; //Field offset: 0x20
		public float teleportRotation; //Field offset: 0x24

		public void Convert(SerializeData sdata) { }

	}

	internal class SerializeData : IDataValidate
	{
		[FormerlySerializedAs("movementInertia")]
		[Range(0, 1)]
		public float worldInertia; //Field offset: 0x10
		public CheckSliderSerializeData movementSpeedLimit; //Field offset: 0x18
		public CheckSliderSerializeData rotationSpeedLimit; //Field offset: 0x20
		[Range(0, 1)]
		public float localInertia; //Field offset: 0x28
		[Range(0, 1)]
		public float depthInertia; //Field offset: 0x2C
		[Range(0, 1)]
		public float centrifualAcceleration; //Field offset: 0x30
		public CheckSliderSerializeData particleSpeedLimit; //Field offset: 0x38
		public TeleportMode teleportMode; //Field offset: 0x40
		public float teleportDistance; //Field offset: 0x44
		public float teleportRotation; //Field offset: 0x48

		public SerializeData() { }

		public SerializeData Clone() { }

		public override void DataValidate() { }

	}

	internal enum TeleportMode
	{
		None = 0,
		Reset = 1,
		Keep = 2,
	}

	internal ExNativeArray<UInt16> fixedArray; //Field offset: 0x10

	public InertiaConstraint() { }

	internal static ConstraintData CreateData(VirtualMesh proxyMesh, in ClothParameters parameters) { }

	public override void Dispose() { }

	internal void Exit(ClothProcess cprocess) { }

	internal void Register(ClothProcess cprocess) { }

	public virtual string ToString() { }

}

