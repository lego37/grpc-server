namespace Uncapped;

public class UIConcedePopup : MonoBehaviour
{
	internal enum ConcedeState
	{
		WaitingForTeammate = 0,
		ConfirmTeammateRequest = 1,
		Cooldown = 2,
	}

	[SerializeField]
	private UIButton _acceptButton; //Field offset: 0x20
	[SerializeField]
	private UIButton _declineButton; //Field offset: 0x28
	[SerializeField]
	private TMP_Text _headerText; //Field offset: 0x30
	[SerializeField]
	private GameObject _timerContent; //Field offset: 0x38
	[SerializeField]
	private TMP_Text _timerText; //Field offset: 0x40
	[SerializeField]
	private LocalizedString _waitTeammate; //Field offset: 0x48
	[SerializeField]
	private LocalizedString _teammateConcede; //Field offset: 0x50
	[SerializeField]
	private LocalizedString _tryAgainCooldown; //Field offset: 0x58

	public UIConcedePopup() { }

	public void UpdateState(ConcedeState concedeState, Nullable<Single> time) { }

}

