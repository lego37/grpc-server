namespace Uncapped.ObjectiveFramework;

public interface IObjectiveController
{

	public AbilityGroup BuildExpansionAbilityGroup
	{
		 get { } //Length: 0
	}

	public IntKey<AlertEventRequirementElement> FTUEIntroAnnouncerEvent
	{
		 get { } //Length: 0
	}

	public IntKey<ColorType> TaskColor
	{
		 get { } //Length: 0
	}

	public IntKey<ColorType> TaskCompleteColor
	{
		 get { } //Length: 0
	}

	public AudioContainer TaskCompleteSFX
	{
		 get { } //Length: 0
	}

	public GameObject UIController
	{
		 get { } //Length: 0
	}

	public AbilityGroup get_BuildExpansionAbilityGroup() { }

	public IntKey<AlertEventRequirementElement> get_FTUEIntroAnnouncerEvent() { }

	public IntKey<ColorType> get_TaskColor() { }

	public IntKey<ColorType> get_TaskCompleteColor() { }

	public AudioContainer get_TaskCompleteSFX() { }

	public GameObject get_UIController() { }

	public void StartMission(string eventName) { }

}

