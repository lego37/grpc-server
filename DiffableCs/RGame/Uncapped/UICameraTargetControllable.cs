namespace Uncapped;

[DisallowMultipleComponent]
[RequireComponent(typeof(HDCameraUI))]
public class UICameraTargetControllable : Controllable<UICameraTargetControlContext>, ICreateHandler
{
	private HDCameraUI _hdCameraUI; //Field offset: 0x30

	public UICameraTargetControllable() { }

	protected virtual void RefreshContext(UICameraTargetControlContext context) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

}

