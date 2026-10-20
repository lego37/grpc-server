namespace Uncapped.UI;

public class PlayerProfileModel : IObservableModel
{
	[CompilerGenerated]
	private readonly Deck <MostPlayedDeck>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IPlayerProfile <PlayerProfile>k__BackingField; //Field offset: 0x18

	public Deck MostPlayedDeck
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPlayerProfile PlayerProfile
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlayerProfileModel(Deck mostPlayedDeck, IPlayerProfile playerProfile) { }

	[CompilerGenerated]
	public Deck get_MostPlayedDeck() { }

	[CompilerGenerated]
	public IPlayerProfile get_PlayerProfile() { }

	private override void Uncapped.UI.IObservableModel.Observe(IModelObserver observer) { }

	private override void Uncapped.UI.IObservableModel.Unobserve(IModelObserver observer) { }

}

