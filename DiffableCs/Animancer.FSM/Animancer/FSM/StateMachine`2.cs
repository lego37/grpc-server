namespace Animancer.FSM;

[DefaultMember("Item")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.FSM/StateMachine_2")]
public class StateMachine : StateMachine<TState>, IKeyedStateMachine<TKey>, IDictionary<TKey, TState>, ICollection<KeyValuePair`2<TKey, TState>>, IEnumerable<KeyValuePair`2<TKey, TState>>, IEnumerable
{
	internal class InputBuffer : InputBuffer<TState, StateMachine`2<TKey, TState>>
	{
		[CompilerGenerated]
		private TKey <Key>k__BackingField; //Field offset: 0x0

		public TKey Key
		{
			[CompilerGenerated]
			 get { } //Length: 161
			[CompilerGenerated]
			 set { } //Length: 181
		}

		public InputBuffer() { }

		public InputBuffer(StateMachine<TKey, TState> stateMachine) { }

		public bool Buffer(TKey key, float timeOut) { }

		public void Buffer(TKey key, TState state, float timeOut) { }

		public virtual void Clear() { }

		[CompilerGenerated]
		public TKey get_Key() { }

		[CompilerGenerated]
		public void set_Key(TKey value) { }

		protected virtual bool TryEnterState() { }

	}

	internal class WithDefault : StateMachine<TKey, TState>
	{
		[SerializeField]
		private TKey _DefaultKey; //Field offset: 0x0
		public readonly Action ForceSetDefaultState; //Field offset: 0x0

		public TKey DefaultKey
		{
			 get { } //Length: 161
			 set { } //Length: 392
		}

		public WithDefault() { }

		public WithDefault(TKey defaultKey) { }

		[CompilerGenerated]
		private void <.ctor>b__5_0() { }

		public TKey get_DefaultKey() { }

		public virtual void InitializeAfterDeserialize() { }

		public void set_DefaultKey(TKey value) { }

		public TState TryResetDefaultState() { }

		public TState TrySetDefaultState() { }

	}

	[CompilerGenerated]
	private IDictionary<TKey, TState> <Dictionary>k__BackingField; //Field offset: 0x0
	[SerializeField]
	private TKey _CurrentKey; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 107
	}

	public override TKey CurrentKey
	{
		 get { } //Length: 161
	}

	public IDictionary<TKey, TState> Dictionary
	{
		[CompilerGenerated]
		 get { } //Length: 48
		[CompilerGenerated]
		 set { } //Length: 116
	}

	public override TState Item
	{
		 get { } //Length: 357
		 set { } //Length: 259
	}

	public override ICollection<TKey> Keys
	{
		 get { } //Length: 107
	}

	public override TKey NextKey
	{
		 get { } //Length: 143
	}

	public override TKey PreviousKey
	{
		 get { } //Length: 143
	}

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TState>>.IsReadOnly
	{
		private get { } //Length: 110
	}

	public override ICollection<TState> Values
	{
		 get { } //Length: 107
	}

	public StateMachine`2() { }

	public StateMachine`2(IDictionary<TKey, TState> dictionary) { }

	public StateMachine`2(TKey defaultKey, TState defaultState) { }

	public StateMachine`2(IDictionary<TKey, TState> dictionary, TKey defaultKey, TState defaultState) { }

	public override void Add(TKey key, TState state) { }

	public override void Add(KeyValuePair<TKey, TState> item) { }

	public void AddRange(TKey[] keys, TState[] states) { }

	private override object Animancer.FSM.IKeyedStateMachine<TKey>.ForceSetState(TKey key) { }

	private override object Animancer.FSM.IKeyedStateMachine<TKey>.TryResetState(TKey key) { }

	private override object Animancer.FSM.IKeyedStateMachine<TKey>.TrySetState(TKey key) { }

	public override void Clear() { }

	public override bool Contains(KeyValuePair<TKey, TState> item) { }

	public override bool ContainsKey(TKey key) { }

	public override void CopyTo(KeyValuePair<TKey, TState>[] array, int arrayIndex) { }

	public void ForceSetState(TKey key, TState state) { }

	public TState ForceSetState(TKey key) { }

	public override int get_Count() { }

	public override TKey get_CurrentKey() { }

	[CompilerGenerated]
	public IDictionary<TKey, TState> get_Dictionary() { }

	public override TState get_Item(TKey key) { }

	public override ICollection<TKey> get_Keys() { }

	public override TKey get_NextKey() { }

	public override TKey get_PreviousKey() { }

	public override ICollection<TState> get_Values() { }

	public override IEnumerator<KeyValuePair`2<TKey, TState>> GetEnumerator() { }

	public TState GetState(TKey key) { }

	public virtual void InitializeAfterDeserialize() { }

	public override bool Remove(TKey key) { }

	public override bool Remove(KeyValuePair<TKey, TState> item) { }

	[CompilerGenerated]
	public void set_Dictionary(IDictionary<TKey, TState> value) { }

	public override void set_Item(TKey key, TState value) { }

	public void SetFakeKey(TKey key) { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TState>>.get_IsReadOnly() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public virtual string ToString() { }

	public override bool TryGetValue(TKey key, out TState state) { }

	public bool TryResetState(TKey key, TState state) { }

	public TState TryResetState(TKey key) { }

	public TState TrySetState(TKey key) { }

	public bool TrySetState(TKey key, TState state) { }

}

