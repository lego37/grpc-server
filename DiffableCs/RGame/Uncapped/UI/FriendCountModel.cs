namespace Uncapped.UI;

public class FriendCountModel : IObservableModel
{
	[CompilerGenerated]
	private readonly UncappedSteamFriends <SteamFriends>k__BackingField; //Field offset: 0x10

	public UncappedSteamFriends SteamFriends
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public FriendCountModel(UncappedSteamFriends steamFriends) { }

	[CompilerGenerated]
	public UncappedSteamFriends get_SteamFriends() { }

	private override void Uncapped.UI.IObservableModel.Observe(IModelObserver observer) { }

	private override void Uncapped.UI.IObservableModel.Unobserve(IModelObserver observer) { }

}

