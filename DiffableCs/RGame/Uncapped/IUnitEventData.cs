namespace Uncapped;

public interface IUnitEventData : IEvent
{

	public bool IsValid
	{
		 get { } //Length: 0
	}

	public IEnumerable<IUnitEventData> EnumerateAll() { }

	public bool get_IsValid() { }

	public void GetAll(List<TUnitEventData> output) { }

	public bool HasProperty() { }

	public bool TryGetFirst(out TUnitEventData eventData, Predicate<TUnitEventData> predicate = null) { }

}

