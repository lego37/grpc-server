namespace Uncapped;

public class SurveyEnvironmentConfigDefinition
{
	[SerializeField]
	private SurveyConfigDefinition _survey1A; //Field offset: 0x10
	[SerializeField]
	private SurveyConfigDefinition _survey1B; //Field offset: 0x18
	[SerializeField]
	private SurveyConfigDefinition _survey2; //Field offset: 0x20
	[SerializeField]
	private SurveyConfigDefinition _survey3; //Field offset: 0x28
	[SerializeField]
	private ulong _gamesWonBeforeShowingFirstSurvey; //Field offset: 0x30
	[SerializeField]
	private ulong _gamesWonBeforeShowingFirstSurveyRPB; //Field offset: 0x38
	[SerializeField]
	private long _daysBeforeSurvey1BShown; //Field offset: 0x40
	[SerializeField]
	private long _daysBetweenSurveys; //Field offset: 0x48

	public long DaysBeforeSurvey1BShown
	{
		 get { } //Length: 5
	}

	public long DaysBetweenSurveys
	{
		 get { } //Length: 5
	}

	public ulong GamesWonBeforeShowingFirstSurvey
	{
		 get { } //Length: 5
	}

	public ulong GamesWonBeforeShowingFirstSurveyRPB
	{
		 get { } //Length: 5
	}

	public SurveyConfigDefinition Survey1A
	{
		 get { } //Length: 5
	}

	public SurveyConfigDefinition Survey1B
	{
		 get { } //Length: 5
	}

	public SurveyConfigDefinition Survey2
	{
		 get { } //Length: 5
	}

	public SurveyConfigDefinition Survey3
	{
		 get { } //Length: 5
	}

	public SurveyEnvironmentConfigDefinition() { }

	public long get_DaysBeforeSurvey1BShown() { }

	public long get_DaysBetweenSurveys() { }

	public ulong get_GamesWonBeforeShowingFirstSurvey() { }

	public ulong get_GamesWonBeforeShowingFirstSurveyRPB() { }

	public SurveyConfigDefinition get_Survey1A() { }

	public SurveyConfigDefinition get_Survey1B() { }

	public SurveyConfigDefinition get_Survey2() { }

	public SurveyConfigDefinition get_Survey3() { }

	public SurveyEnvironmentConfig ToProto() { }

}

