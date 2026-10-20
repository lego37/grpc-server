namespace Uncapped;

[CreateAssetMenu(fileName = "UIAudioTemplate", menuName = "Scriptable Objects/Sound/AudioTemplates/UIAudioTemplate", order = 1)]
public class UIAudioTemplate : ScriptableObject
{
	[SerializeField]
	[Tooltip("Played when no AudioContainer for a trigger can be found.")]
	private AudioContainer _nullSoundClip; //Field offset: 0x18
	[SerializeField]
	[Tooltip("Played when a control group is assigned.")]
	private AudioContainer _controlGroupAssigned; //Field offset: 0x20
	[SerializeField]
	[Tooltip("Played when a move point is executed.")]
	private AudioContainer _movePoint; //Field offset: 0x28
	[SerializeField]
	[Tooltip("Played when a patrol route is executed.")]
	private AudioContainer _patrolPoint; //Field offset: 0x30
	[SerializeField]
	[Tooltip("Played when a rally point it set.")]
	private AudioContainer _rallyPoint; //Field offset: 0x38
	[SerializeField]
	[Tooltip("Plays when a player enters the game.")]
	private AudioContainer _onPlayerJoinSound; //Field offset: 0x40
	[SerializeField]
	[Tooltip("Plays when a player clicks the GameStart button.")]
	private AudioContainer _onGameStartSound; //Field offset: 0x48
	[SerializeField]
	[Tooltip("Plays on game end in player victory.")]
	private AudioContainer _onGameEndVictorySound; //Field offset: 0x50
	[SerializeField]
	[Tooltip("Plays on game end in player defeat.")]
	private AudioContainer _onGameEndDefeatSound; //Field offset: 0x58

	public AudioContainer ControlGroupAssigned
	{
		 get { } //Length: 5
	}

	public AudioContainer MovePoint
	{
		 get { } //Length: 5
	}

	public AudioContainer NullSoundClip
	{
		 get { } //Length: 5
	}

	public AudioContainer OnGameEndDefeatSound
	{
		 get { } //Length: 5
	}

	public AudioContainer OnGameEndVictorySound
	{
		 get { } //Length: 5
	}

	public AudioContainer OnGameStartSound
	{
		 get { } //Length: 5
	}

	public AudioContainer OnPlayerJoinSoundMS
	{
		 get { } //Length: 5
	}

	public AudioContainer PatrolPoint
	{
		 get { } //Length: 5
	}

	public AudioContainer RallyPoint
	{
		 get { } //Length: 5
	}

	public UIAudioTemplate() { }

	public AudioContainer get_ControlGroupAssigned() { }

	public AudioContainer get_MovePoint() { }

	public AudioContainer get_NullSoundClip() { }

	public AudioContainer get_OnGameEndDefeatSound() { }

	public AudioContainer get_OnGameEndVictorySound() { }

	public AudioContainer get_OnGameStartSound() { }

	public AudioContainer get_OnPlayerJoinSoundMS() { }

	public AudioContainer get_PatrolPoint() { }

	public AudioContainer get_RallyPoint() { }

}

