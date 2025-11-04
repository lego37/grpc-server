namespace Uncapped;

public class CompositeAbilityCaster : IAbilityCaster
{
	protected Stack<IAbilityCaster> _abilityCasterStack; //Field offset: 0x10
	protected List<CasterInputResult> _cachedCasterInputResults; //Field offset: 0x18
	private bool _queueCast; //Field offset: 0x20
	private bool _isRepeatCast; //Field offset: 0x21
	private Perspective _mapPerspective; //Field offset: 0x24
	[CompilerGenerated]
	private bool <ForcePreviewTargetGround>k__BackingField; //Field offset: 0x28

	public override AbilityGroup AbilityGroup
	{
		 get { } //Length: 947
	}

	public override bool CanTargetUnits
	{
		 get { } //Length: 449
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
		 get { } //Length: 5
		 set { } //Length: 589
	}

	public override Perspective MapPerspective
	{
		 get { } //Length: 4
		 set { } //Length: 587
	}

	public override AlertType MinimapAlertType
	{
		 get { } //Length: 647
	}

	public override bool QueueCast
	{
		 get { } //Length: 5
		 set { } //Length: 589
	}

	public CompositeAbilityCaster(int capacity = 2) { }

	public override void Activate(bool queueCast, UnitSelectionSet selectionSet, bool contextual, Perspective mapPerspective) { }

	public void AddToStack(IAbilityCaster caster) { }

	public override void Deactivate() { }

	public override AbilityGroup get_AbilityGroup() { }

	public override bool get_CanTargetUnits() { }

	[CompilerGenerated]
	public override bool get_ForcePreviewTargetGround() { }

	public override bool get_IsRepeatCast() { }

	public override Perspective get_MapPerspective() { }

	public override AlertType get_MinimapAlertType() { }

	public override bool get_QueueCast() { }

	protected CursorElement GetHoverPreviewCursor(bool fallbackToOverriddenCursor) { }

	public override CursorElement GetHoverPreviewCursor() { }

	public override CasterInputResult ProcessMapInput(UnitSelectionSet selectionSet, Vector3 mapPosition, bool previewOnly) { }

	public override CasterInputResult ProcessPointerInput(UnitSelectionSet selectionSet, Vector2 position, bool previewOnly) { }

	[CompilerGenerated]
	public override void set_ForcePreviewTargetGround(bool value) { }

	public override void set_IsRepeatCast(bool value) { }

	public override void set_MapPerspective(Perspective value) { }

	public override void set_QueueCast(bool value) { }

	public override void Update() { }

}

