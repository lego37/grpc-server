namespace UnityEngine.VFX.Utility;

[ExecuteAlways]
[RequireComponent(typeof(VisualEffect))]
public abstract class VFXOutputEventAbstractHandler : MonoBehaviour
{
	public bool executeInEditor; //Field offset: 0x20
	public ExposedProperty outputEvent; //Field offset: 0x28
	[CompilerGenerated]
	private VisualEffect <m_VisualEffect>k__BackingField; //Field offset: 0x30

	public abstract bool canExecuteInEditor
	{
		 get { } //Length: 0
	}

	protected private VisualEffect m_VisualEffect
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	protected VFXOutputEventAbstractHandler() { }

	public abstract bool get_canExecuteInEditor() { }

	[CompilerGenerated]
	protected VisualEffect get_m_VisualEffect() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	private void OnOutputEventRecieved(VFXOutputEventArgs args) { }

	public abstract void OnVFXOutputEvent(VFXEventAttribute eventAttribute) { }

	[CompilerGenerated]
	private void set_m_VisualEffect(VisualEffect value) { }

}

