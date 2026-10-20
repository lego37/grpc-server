namespace Doozy.Runtime.Reactor.Internal;

internal class ReactionDictionary
{
	private static HashSet<Reaction> Empty; //Field offset: 0x0
	[CompilerGenerated]
	private bool <initialized>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Dictionary<T, HashSet`1<Reaction>> <dictionary>k__BackingField; //Field offset: 0x0

	private Dictionary<T, HashSet`1<Reaction>> dictionary
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private bool initialized
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private static ReactionDictionary`1() { }

	public ReactionDictionary`1() { }

	[CompilerGenerated]
	private bool <RemoveEmptyKeys>b__15_0(T key) { }

	internal void AddReaction(T key, Reaction value) { }

	[CompilerGenerated]
	private Dictionary<T, HashSet`1<Reaction>> get_dictionary() { }

	[CompilerGenerated]
	private bool get_initialized() { }

	internal HashSet<Reaction> GetReactions(T targetObject) { }

	private void Initialize() { }

	private void RemoveEmptyKeys() { }

	internal void RemoveReaction(T key, Reaction value) { }

	internal void RemoveReaction(Reaction value) { }

	[CompilerGenerated]
	private void set_dictionary(Dictionary<T, HashSet`1<Reaction>> value) { }

	[CompilerGenerated]
	private void set_initialized(bool value) { }

	internal void Validate() { }

}

