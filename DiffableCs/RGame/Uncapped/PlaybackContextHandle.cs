namespace Uncapped;

public struct PlaybackContextHandle : IEquatable<PlaybackContextHandle>
{
	public Id ID; //Field offset: 0x0

	public PlaybackContextHandle(Id id) { }

	public override bool Equals(PlaybackContextHandle other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public static PlaybackContextHandle op_Explicit(Id value) { }

	public static Id op_Implicit(PlaybackContextHandle value) { }

}

