namespace Uncapped;

public class ContextualAbilityCaster : CompositeAbilityCaster
{
	private UnitManager _unitManager; //Field offset: 0x30

	public ContextualAbilityCaster(IGameDependenciesProvider deps, AbilityCasterFactory factory, CursorManager cursorProvider) { }

	public virtual CursorElement GetHoverPreviewCursor() { }

}

