namespace Uncapped;

public interface IAbilityCaster
{

	public AbilityGroup AbilityGroup
	{
		 get { } //Length: 0
	}

	public bool CanTargetUnits
	{
		 get { } //Length: 0
	}

	public bool ForcePreviewTargetGround
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsRepeatCast
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Perspective MapPerspective
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public AlertType MinimapAlertType
	{
		 get { } //Length: 284
	}

	public bool QueueCast
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public void Activate(bool queueCast, UnitSelectionSet selectionSet, bool contextual, Perspective mapPerspective) { }

	public void Deactivate() { }

	public AbilityGroup get_AbilityGroup() { }

	public bool get_CanTargetUnits() { }

	public bool get_ForcePreviewTargetGround() { }

	public bool get_IsRepeatCast() { }

	public Perspective get_MapPerspective() { }

	public AlertType get_MinimapAlertType() { }

	public bool get_QueueCast() { }

	public CasterInputResult ProcessMapInput(UnitSelectionSet selectionSet, Vector3 mapPosition, bool previewOnly) { }

	public CasterInputResult ProcessPointerInput(UnitSelectionSet selectionSet, Vector2 position, bool previewOnly) { }

	public void set_ForcePreviewTargetGround(bool value) { }

	public void set_IsRepeatCast(bool value) { }

	public void set_MapPerspective(Perspective value) { }

	public void set_QueueCast(bool value) { }

	public void Update() { }

}

