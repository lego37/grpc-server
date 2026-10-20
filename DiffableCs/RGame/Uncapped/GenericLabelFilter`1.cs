namespace Uncapped;

public class GenericLabelFilter : IGenericLabelFilter
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TElement> <>9; //Field offset: 0x0
		public static Func<IntKey`1<TElement>, UInt32> <>9__7_0; //Field offset: 0x0
		public static Func<IntKey`1<TElement>, UInt32> <>9__11_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal uint <get_ExcludedLabelSet>b__11_0(IntKey<TElement> label) { }

		internal uint <get_RequiredLabelSet>b__7_0(IntKey<TElement> label) { }

	}

	public IntKey<TElement>[] RequiredLabels; //Field offset: 0x0
	public IntKey<TElement>[] ExcludedLabels; //Field offset: 0x0
	private IReadOnlySparseSet _requiredLabelSet; //Field offset: 0x0
	private IReadOnlySparseSet _excludedLabelSet; //Field offset: 0x0

	public IReadOnlySparseSet ExcludedLabelSet
	{
		 get { } //Length: 782
	}

	public bool HasNoLabels
	{
		 get { } //Length: 53
	}

	public IReadOnlySparseSet RequiredLabelSet
	{
		 get { } //Length: 782
	}

	public GenericLabelFilter`1() { }

	public GenericLabelFilter`1(IntKey<TElement>[] requiredLabels, IntKey<TElement>[] excludedLabels) { }

	public void FromProto(LabelFilter labelFilter) { }

	public IReadOnlySparseSet get_ExcludedLabelSet() { }

	public bool get_HasNoLabels() { }

	public IReadOnlySparseSet get_RequiredLabelSet() { }

	private void InvalidateExcludedLabelSet() { }

	private void InvalidateRequiredLabelSet() { }

	public bool Passes(IntKey<TElement> singleLabel) { }

	public bool PassesFilter(IntKey<TElement>[] labels) { }

	public override bool PassesFilter(IReadOnlySparseSet setContent) { }

	public LabelFilter ToProto() { }

}

