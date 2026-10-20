namespace Uncapped.Collections;

public interface IReadOnlySet : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
{

	public bool Contains(T item) { }

	public bool IsProperSubsetOf(IEnumerable<T> other) { }

	public bool IsProperSupersetOf(IEnumerable<T> other) { }

	public bool IsSubsetOf(IEnumerable<T> other) { }

	public bool IsSupersetOf(IEnumerable<T> other) { }

	public bool Overlaps(IEnumerable<T> other) { }

	public bool SetEquals(IEnumerable<T> other) { }

}

