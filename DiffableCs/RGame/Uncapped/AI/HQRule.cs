namespace Uncapped.AI;

[CreateAssetMenu(fileName = "HQRule", menuName = "Scriptable Objects/AIFuzzyTuning/HQRule", order = 1)]
public class HQRule : ScriptableObject, IRuleSet<HQFuzzyInput, HQDecisionOutputs>, IRuleId
{
	public string Comment; //Field offset: 0x18
	public RuleEntry<HQFuzzyInput>[] RuleInputs; //Field offset: 0x20
	public HQRuleEntries[] SharedRuleInputs; //Field offset: 0x28
	public bool Enable; //Field offset: 0x30
	public HQCrispOutput[] CrispOutputs; //Field offset: 0x38

	private override uint Uncapped.AI.IRuleId.Id
	{
		private get { } //Length: 7
	}

	private override CrispOutput<HQDecisionOutputs>[] Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.HQFuzzyInput,Uncapped.Flatbuffers.HQDecisionOutputs>.CrispOutputs
	{
		private get { } //Length: 5
	}

	private override string Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.HQFuzzyInput,Uncapped.Flatbuffers.HQDecisionOutputs>.DebugName
	{
		private get { } //Length: 79
	}

	private override bool Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.HQFuzzyInput,Uncapped.Flatbuffers.HQDecisionOutputs>.Enabled
	{
		private get { } //Length: 5
	}

	private override string Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.HQFuzzyInput,Uncapped.Flatbuffers.HQDecisionOutputs>.FileName
	{
		private get { } //Length: 7
	}

	private override RuleEntry<HQFuzzyInput>[] Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.HQFuzzyInput,Uncapped.Flatbuffers.HQDecisionOutputs>.Rules
	{
		private get { } //Length: 322
	}

	public HQRule() { }

	private override uint Uncapped.AI.IRuleId.get_Id() { }

	private override CrispOutput<HQDecisionOutputs>[] Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.HQFuzzyInput,Uncapped.Flatbuffers.HQDecisionOutputs>.get_CrispOutputs() { }

	private override string Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.HQFuzzyInput,Uncapped.Flatbuffers.HQDecisionOutputs>.get_DebugName() { }

	private override bool Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.HQFuzzyInput,Uncapped.Flatbuffers.HQDecisionOutputs>.get_Enabled() { }

	private override string Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.HQFuzzyInput,Uncapped.Flatbuffers.HQDecisionOutputs>.get_FileName() { }

	private override RuleEntry<HQFuzzyInput>[] Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.HQFuzzyInput,Uncapped.Flatbuffers.HQDecisionOutputs>.get_Rules() { }

}

