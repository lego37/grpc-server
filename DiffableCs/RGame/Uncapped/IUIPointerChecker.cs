namespace Uncapped;

public interface IUIPointerChecker
{

	public bool IsPointerOutsideCameraViewport(Vector2 position) { }

	public bool IsPointerOverUI(Vector2 position) { }

	public bool IsPointerOverUIObject(Vector2 position, GameObject target) { }

}

