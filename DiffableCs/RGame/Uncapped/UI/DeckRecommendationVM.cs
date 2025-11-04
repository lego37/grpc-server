namespace Uncapped.UI;

public class DeckRecommendationVM : ViewModel<DeckRecommendationModel>
{
	[SerializeField]
	private DeckVM _deckVM; //Field offset: 0x58
	[SerializeField]
	private DeckTipVM[] _tipsVM; //Field offset: 0x60
	private LocalizedString _deckName; //Field offset: 0x68
	private LocalizedString _playStyleTip; //Field offset: 0x70

	public private LocalizedString DeckName
	{
		 get { } //Length: 5
		private set { } //Length: 125
	}

	public private LocalizedString PlayStyleTip
	{
		 get { } //Length: 5
		private set { } //Length: 125
	}

	public DeckRecommendationVM() { }

	private static DeckRecommendationModel CreateMockModel(IMenuDependenciesProvider menuDependencies) { }

	public LocalizedString get_DeckName() { }

	public LocalizedString get_PlayStyleTip() { }

	protected virtual void RefreshViewModel() { }

	private void set_DeckName(LocalizedString value) { }

	private void set_PlayStyleTip(LocalizedString value) { }

}

