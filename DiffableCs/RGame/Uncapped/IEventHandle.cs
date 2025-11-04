namespace Uncapped;

public interface IEventHandle : IDisposable
{

	public void EndAndRelease(EventContext eventContext) { }

	public bool IsDone(EventContext eventContext) { }

	public void LateUpdate(EventContext eventContext) { }

	public void OwnerTransfer(EventContext newOwnerContext) { }

	public bool RepresentativeOnly() { }

	public void Start(EventContext eventContext) { }

	public void Update(EventContext eventContext) { }

	public void UpdateInterrupted(EventContext eventContext) { }

}

