namespace Uncapped;

public class SignalRouter
{
	private class HandlerCollection : IHandlerCollection
	{
		[IsReadOnly]
		private struct CollectionChange
		{
			internal enum ChangeType
			{
				Add = 0,
				Remove = 1,
			}

			[CompilerGenerated]
			private readonly ChangeType<TSignal> <Type>k__BackingField; //Field offset: 0x0
			[CompilerGenerated]
			private readonly Action<TSignal> <Handler>k__BackingField; //Field offset: 0x0

			public Action<TSignal> Handler
			{
				[CompilerGenerated]
				 get { } //Length: 5
			}

			public ChangeType<TSignal> Type
			{
				[CompilerGenerated]
				 get { } //Length: 3
			}

			public CollectionChange(ChangeType<TSignal> type, Action<TSignal> handler) { }

			[CompilerGenerated]
			public Action<TSignal> get_Handler() { }

			[CompilerGenerated]
			public ChangeType<TSignal> get_Type() { }

		}

		private List<Action`1<TSignal>> _handlers; //Field offset: 0x0
		private List<CollectionChange<TSignal>> _pendingCollectionChanges; //Field offset: 0x0
		private int _handlingCount; //Field offset: 0x0

		public HandlerCollection`1() { }

		public void Add(Action<TSignal> handler) { }

		public void Handle(TSignal signal) { }

		private void HandlePendingCollectionChanges() { }

		public void Remove(Action<TSignal> handler) { }

		public virtual string ToString() { }

		private override void Uncapped.SignalRouter.IHandlerCollection.Handle(object signal) { }

	}

	private interface IHandlerCollection
	{

		public void Handle(object signal) { }

	}

	private Dictionary<Type, Int32> _typeLookup; //Field offset: 0x10
	private List<IHandlerCollection> _handlerCollections; //Field offset: 0x18

	public SignalRouter() { }

	public void AddSignalReceiver(Action<TSignal> action) { }

	public void PostSignal(TSignal signal) { }

	public void PostSignal(object signal) { }

	public void RemoveSignalReceiver(Action<TSignal> action) { }

}

