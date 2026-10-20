namespace Uncapped;

public class Survey : IntegerElement<Survey, SurveyTable>
{
	public SurveyNumber SurveyNumber; //Field offset: 0x18
	public LocalizedString Header; //Field offset: 0x20
	public LocalizedString Description; //Field offset: 0x28

	public Survey() { }

	public virtual string GetName() { }

	public static IntKey<Survey> ToSurveyKey(SurveyNumber surveyNumber) { }

	public static SurveyNumber ToSurveyNumberEnum(IntKey<Survey> surveyKey) { }

}

