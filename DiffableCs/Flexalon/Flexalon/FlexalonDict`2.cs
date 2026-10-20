namespace Flexalon;

internal class FlexalonDict : ISerializationCallbackReceiver
{
	private Dictionary<K, V> _dict; //Field offset: 0x0
	[SerializeField]
	private List<K> _keys; //Field offset: 0x0
	[SerializeField]
	private List<V> _values; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 29
	}

	public FlexalonDict`2() { }

	public void Add(K key, V value) { }

	public void Clear() { }

	public int get_Count() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public bool TryGetValue(K key, out V value) { }

}

