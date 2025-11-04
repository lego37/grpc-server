namespace Uncapped;

public class SurveyManagementConfigDefinition
{
	[SerializeField]
	private SurveyEnvironmentConfigDefinition _development; //Field offset: 0x10
	[SerializeField]
	private SurveyEnvironmentConfigDefinition _production; //Field offset: 0x18

	public SurveyEnvironmentConfigDefinition Development
	{
		 get { } //Length: 5
	}

	public SurveyEnvironmentConfigDefinition Production
	{
		 get { } //Length: 5
	}

	public SurveyManagementConfigDefinition() { }

	public SurveyEnvironmentConfigDefinition get_Development() { }

	public SurveyEnvironmentConfigDefinition get_Production() { }

	public SurveyManagementConfig ToProto() { }

}

