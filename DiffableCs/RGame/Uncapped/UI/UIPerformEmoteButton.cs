namespace Uncapped.UI;

public class UIPerformEmoteButton : BindUISelectableToInputAction, IInjectGameDependencies
{
	[SerializeField]
	private LocalizeStringEvent _localizeName; //Field offset: 0x60
	private Simulation _simulation; //Field offset: 0x68
	private GameServerIntegration _gameServer; //Field offset: 0x70
	private SignalRouter _signalRouter; //Field offset: 0x78
	[CompilerGenerated]
	private uint <EmoteIndex>k__BackingField; //Field offset: 0x80

	public uint EmoteIndex
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public UIPerformEmoteButton() { }

	[CompilerGenerated]
	public uint get_EmoteIndex() { }

	public void PerformEmote() { }

	[CompilerGenerated]
	public void set_EmoteIndex(uint value) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	public void UpdateCosmetic(CosmeticItem cosmeticItem) { }

	public void UpdateInteractability(bool isInteractable) { }

}

