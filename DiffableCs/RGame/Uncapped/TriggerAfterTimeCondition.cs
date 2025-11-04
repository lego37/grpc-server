namespace Uncapped;

public class TriggerAfterTimeCondition : IMenuUIStateCondition
{
	public string TriggerCooldownTimeString; //Field offset: 0x10
	private string _triggerCooldownTimeEditorDisplay; //Field offset: 0x18
	private string _remainingTriggerCooldownTimeEditorDisplay; //Field offset: 0x20
	private TimeSpan _triggerCooldownTime; //Field offset: 0x28

	public TriggerAfterTimeCondition() { }

	public override void EvaluateNextTriggerState(ref MenuUIState state) { }

	private bool HasProperTimeFormat(string inputText) { }

	public override void UpdateCurrentTriggerState(ref MenuUIState state) { }

}

