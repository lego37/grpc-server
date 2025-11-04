namespace UnityEngine.UI.Extensions;

public abstract class FancyCellGroup : FancyCell<TItemData[], TContext>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TItemData, TContext> <>9; //Field offset: 0x0
		public static Func<GameObject, FancyCell`2<TItemData, TContext>> <>9__4_1; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal FancyCell<TItemData, TContext> <InstantiateCells>b__4_1(GameObject x) { }

	}

	[CompilerGenerated]
	private FancyCell<TItemData, TContext>[] <Cells>k__BackingField; //Field offset: 0x0

	protected private override FancyCell<TItemData, TContext>[] Cells
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	protected FancyCellGroup`2() { }

	[CompilerGenerated]
	private GameObject <InstantiateCells>b__4_0(int _) { }

	[CompilerGenerated]
	protected override FancyCell<TItemData, TContext>[] get_Cells() { }

	public virtual void Initialize() { }

	protected override FancyCell<TItemData, TContext>[] InstantiateCells() { }

	[CompilerGenerated]
	private void set_Cells(FancyCell<TItemData, TContext>[] value) { }

	public virtual void UpdateContent(TItemData[] contents) { }

	public virtual void UpdatePosition(float position) { }

}

