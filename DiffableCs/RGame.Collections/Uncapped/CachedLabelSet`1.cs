namespace Uncapped;

public struct CachedLabelSet : IEquatable<CachedLabelSet`1<TType>>
{
	public readonly int Index; //Field offset: 0x0

	public CachedLabelSet`1(int index) { }

	public override bool Equals(CachedLabelSet<TType> other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(CachedLabelSet<TType> one, CachedLabelSet<TType> other) { }

	public static bool op_Inequality(CachedLabelSet<TType> one, CachedLabelSet<TType> other) { }

}

