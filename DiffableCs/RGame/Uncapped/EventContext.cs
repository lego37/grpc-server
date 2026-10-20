namespace Uncapped;

public class EventContext : IDisposable
{
	private List<IContextData> _customData; //Field offset: 0x10
	public Id EventOwnerId; //Field offset: 0x18
	public IGameDependenciesProvider Dependencies; //Field offset: 0x20
	public Nullable<Single> KnownDuration; //Field offset: 0x28
	public Nullable<Vector3> PositionOverride; //Field offset: 0x30
	public Nullable<Quaternion> RotationOverride; //Field offset: 0x40
	public Transform ParentTransformOverride; //Field offset: 0x58
	private List<IContextData> _sharedData; //Field offset: 0x60

	public IEventOwner EventOwner
	{
		 get { } //Length: 171
	}

	public IEventOwner TryGetEventOwner
	{
		 get { } //Length: 196
	}

	public EventContext() { }

	public void AddContextData(ref T customData) { }

	public override void Dispose() { }

	public T FindData() { }

	public IEventOwner get_EventOwner() { }

	public IEventOwner get_TryGetEventOwner() { }

	public void RemoveContextData() { }

	public void ShareData(EventContext receiver) { }

	private static bool TryFindData(List<IContextData> dataList, out T data) { }

}

