namespace Uncapped;

public class OnboardingGraduationConditionsConfig
{
	[SerializeField]
	private OnboardingGraduationConditions _onboardingGraduationConditions; //Field offset: 0x10

	public OnboardingGraduationConditions OnboardingGraduationConditions
	{
		 get { } //Length: 5
	}

	public OnboardingGraduationConditionsConfig() { }

	public OnboardingGraduationConditions get_OnboardingGraduationConditions() { }

	public OnboardingGraduationConditionsConfig ToProto() { }

}

