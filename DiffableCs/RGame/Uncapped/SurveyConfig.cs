namespace Uncapped;

public class SurveyConfig
{
	public string SurveyId; //Field offset: 0x10
	public string SurveyLink; //Field offset: 0x18
	public SurveyNumber SurveyNumber; //Field offset: 0x20
	public bool ValidateAgainstCriteria; //Field offset: 0x24
	public ulong ProvingGroundsGamesWon; //Field offset: 0x28
	private StatSourceCollection _globalStatSource; //Field offset: 0x30
	private CriterionStat _provingGroundsGamesWon; //Field offset: 0x38

	public SurveyConfig() { }

	public void FromProto(SurveyConfig surveyConfig, PlayerHandleWithName playerHandle) { }

	public void Reset() { }

	public void SetGlobalStatSource(StatSourceCollection globalStatSource) { }

	public bool ValidateCriteria() { }

}

