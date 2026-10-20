namespace Uncapped;

public class DeathPrefabComponent : MonoBehaviour, ICreateHandler
{
	[SerializeField]
	private bool _isRagdoll; //Field offset: 0x20
	[SerializeField]
	private float _releaseRagdollTime; //Field offset: 0x24
	public IntKey<EventRequirementDataElement>[] Events; //Field offset: 0x28
	[SerializeField]
	[SerializeReference]
	private IUnitEventData[] _localEvents; //Field offset: 0x30
	[CompilerGenerated]
	private SkinnedMeshRenderer[] <SkinnedMeshComponents>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private CommonAnimationComponent <AnimationComponent>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private EventOwnerComponent <EventOwner>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Transform[] <Turrets>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Rigidbody[] <RigidBodies>k__BackingField; //Field offset: 0x58

	public private CommonAnimationComponent AnimationComponent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private EventOwnerComponent EventOwner
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public bool IsRagdoll
	{
		 get { } //Length: 5
	}

	public IUnitEventData[] LocalEvents
	{
		 get { } //Length: 5
	}

	public float ReleaseRagdollTime
	{
		 get { } //Length: 6
	}

	public private Rigidbody[] RigidBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private SkinnedMeshRenderer[] SkinnedMeshComponents
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private Transform[] Turrets
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public DeathPrefabComponent() { }

	public override void Create() { }

	[CompilerGenerated]
	public CommonAnimationComponent get_AnimationComponent() { }

	[CompilerGenerated]
	public EventOwnerComponent get_EventOwner() { }

	public bool get_IsRagdoll() { }

	public IUnitEventData[] get_LocalEvents() { }

	public float get_ReleaseRagdollTime() { }

	[CompilerGenerated]
	public Rigidbody[] get_RigidBodies() { }

	[CompilerGenerated]
	public SkinnedMeshRenderer[] get_SkinnedMeshComponents() { }

	[CompilerGenerated]
	public Transform[] get_Turrets() { }

	[CompilerGenerated]
	private void set_AnimationComponent(CommonAnimationComponent value) { }

	[CompilerGenerated]
	private void set_EventOwner(EventOwnerComponent value) { }

	[CompilerGenerated]
	private void set_RigidBodies(Rigidbody[] value) { }

	[CompilerGenerated]
	private void set_SkinnedMeshComponents(SkinnedMeshRenderer[] value) { }

	[CompilerGenerated]
	private void set_Turrets(Transform[] value) { }

}

