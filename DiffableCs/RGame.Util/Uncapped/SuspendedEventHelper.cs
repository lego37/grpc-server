namespace Uncapped;

public abstract class SuspendedEventHelper : IDisposable
{
	[CompilerGenerated]
	private bool <IsSuspended>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <AutoRaise>k__BackingField; //Field offset: 0x11
	private bool _fireEventOnEnd; //Field offset: 0x12
	protected bool _playerInitiatedChange; //Field offset: 0x13

	public bool AutoRaise
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private bool IsSuspended
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	protected SuspendedEventHelper(bool autoRaise) { }

	public IDisposable BeginSuspend(bool playerInitiated) { }

	public override void Dispose() { }

	public void EndSuspend() { }

	[CompilerGenerated]
	public bool get_AutoRaise() { }

	[CompilerGenerated]
	public bool get_IsSuspended() { }

	public void MarkForFire() { }

	protected override void OnBeginSuspension() { }

	protected override void OnEndSuspension() { }

	protected abstract void OnRaiseEvent() { }

	[CompilerGenerated]
	public void set_AutoRaise(bool value) { }

	[CompilerGenerated]
	private void set_IsSuspended(bool value) { }

}

