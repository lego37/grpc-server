namespace Uncapped;

public class SurveyConfigDefinition
{
	[SerializeField]
	private string _surveyId; //Field offset: 0x10
	[SerializeField]
	private string _surveyURL; //Field offset: 0x18
	[SerializeField]
	private SurveyNumber _surveyNumber; //Field offset: 0x20

	public string SurveyId
	{
		 get { } //Length: 5
	}

	public SurveyNumber SurveyNumber
	{
		 get { } //Length: 4
	}

	public string SurveyURL
	{
		 get { } //Length: 5
	}

	public SurveyConfigDefinition() { }

	public string get_SurveyId() { }

	public SurveyNumber get_SurveyNumber() { }

	public string get_SurveyURL() { }

	public SurveyConfig ToProto() { }

}

