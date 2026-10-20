namespace UltEvents;

public interface IUltEventBase
{

	public PersistentCall AddPersistentCall(Delegate method) { }

	public void RemovePersistentCall(Delegate method) { }

}

