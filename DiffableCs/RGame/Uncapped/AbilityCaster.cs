namespace Uncapped;

public abstract class AbilityCaster : IAbilityCaster
{
	[CompilerGenerated]
	private readonly AbilityGroup <AbilityGroup>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsRepeatCast>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <QueueCast>k__BackingField; //Field offset: 0x19
	[CompilerGenerated]
	private Perspective <MapPerspective>k__BackingField; //Field offset: 0x1C
	public bool ContextualCasting; //Field offset: 0x20
	protected CursorManager _cursorProvider; //Field offset: 0x28
	[CompilerGenerated]
	private bool <ForcePreviewTargetGround>k__BackingField; //Field offset: 0x30

	public override AbilityGroup AbilityGroup
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public abstract bool CanTargetUnits
	{
		 get { } //Length: 0
	}

	public override bool ForcePreviewTargetGround
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override bool IsRepeatCast
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override Perspective MapPerspective
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override bool QueueCast
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected AbilityCaster(AbilityGroup group, CursorManager cursorProvider) { }

	public override void Activate(bool queueCast, UnitSelectionSet _, bool contextual, Perspective mapPerspective) { }

	public override void Deactivate() { }

	[CompilerGenerated]
	public override AbilityGroup get_AbilityGroup() { }

	public abstract bool get_CanTargetUnits() { }

	[CompilerGenerated]
	public override bool get_ForcePreviewTargetGround() { }

	[CompilerGenerated]
	public override bool get_IsRepeatCast() { }

	[CompilerGenerated]
	public override Perspective get_MapPerspective() { }

	[CompilerGenerated]
	public override bool get_QueueCast() { }

	public abstract CasterInputResult ProcessMapInput(UnitSelectionSet selectionSet, Vector3 position, bool previewOnly) { }

	public abstract CasterInputResult ProcessPointerInput(UnitSelectionSet selectionSet, Vector2 position, bool previewOnly) { }

	[CompilerGenerated]
	public override void set_ForcePreviewTargetGround(bool value) { }

	[CompilerGenerated]
	public override void set_IsRepeatCast(bool value) { }

	[CompilerGenerated]
	public override void set_MapPerspective(Perspective value) { }

	[CompilerGenerated]
	public override void set_QueueCast(bool value) { }

	public override void Update() { }

}

