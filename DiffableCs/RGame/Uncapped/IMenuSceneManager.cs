namespace Uncapped;

public interface IMenuSceneManager
{

	public Action CockpitActivated
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsCockpitLoaded
	{
		 get { } //Length: 0
	}

	public void EnableMenuSceneLighting(bool enable) { }

	public Action get_CockpitActivated() { }

	public bool get_IsCockpitLoaded() { }

	public IUIRoot GetWorldUIRoot(CanvasType canvas) { }

	public void HandleReset(ResetMode resetMode) { }

	public void HideAllPreviews() { }

	public void HidePreview(object context) { }

	public void RotatePreview(float rotateDegrees) { }

	public void set_CockpitActivated(Action value) { }

	public void ShowPreview(object context, UnitPreviewParameters previewParams) { }

	public void TryShowCockpitScene() { }

}

