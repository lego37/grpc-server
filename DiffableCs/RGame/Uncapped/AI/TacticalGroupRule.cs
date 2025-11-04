namespace Uncapped.AI;

[CreateAssetMenu(fileName = "TacticalGroupRule", menuName = "Scriptable Objects/AIFuzzyTuning/TacticalGroupRule", order = 1)]
public class TacticalGroupRule : ScriptableObject, IRuleSet<TacticalGroupInput, TacticalGroupOutput>, IRuleId
{
	public string Comment; //Field offset: 0x18
	public RuleEntry<TacticalGroupInput>[] RuleInputs; //Field offset: 0x20
	public TacticalGroupRuleEntries[] SharedRuleInputs; //Field offset: 0x28
	public bool Enable; //Field offset: 0x30
	public TacticalGroupCrispOutput[] CrispOutputs; //Field offset: 0x38

	private override uint Uncapped.AI.IRuleId.Id
	{
		private get { } //Length: 7
	}

	private override CrispOutput<TacticalGroupOutput>[] Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.TacticalGroupInput,Uncapped.Flatbuffers.TacticalGroupOutput>.CrispOutputs
	{
		private get { } //Length: 5
	}

	private override string Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.TacticalGroupInput,Uncapped.Flatbuffers.TacticalGroupOutput>.DebugName
	{
		private get { } //Length: 79
	}

	private override bool Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.TacticalGroupInput,Uncapped.Flatbuffers.TacticalGroupOutput>.Enabled
	{
		private get { } //Length: 5
	}

	private override string Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.TacticalGroupInput,Uncapped.Flatbuffers.TacticalGroupOutput>.FileName
	{
		private get { } //Length: 7
	}

	private override RuleEntry<TacticalGroupInput>[] Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.TacticalGroupInput,Uncapped.Flatbuffers.TacticalGroupOutput>.Rules
	{
		private get { } //Length: 322
	}

	public TacticalGroupRule() { }

	private override uint Uncapped.AI.IRuleId.get_Id() { }

	private override CrispOutput<TacticalGroupOutput>[] Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.TacticalGroupInput,Uncapped.Flatbuffers.TacticalGroupOutput>.get_CrispOutputs() { }

	private override string Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.TacticalGroupInput,Uncapped.Flatbuffers.TacticalGroupOutput>.get_DebugName() { }

	private override bool Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.TacticalGroupInput,Uncapped.Flatbuffers.TacticalGroupOutput>.get_Enabled() { }

	private override string Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.TacticalGroupInput,Uncapped.Flatbuffers.TacticalGroupOutput>.get_FileName() { }

	private override RuleEntry<TacticalGroupInput>[] Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.TacticalGroupInput,Uncapped.Flatbuffers.TacticalGroupOutput>.get_Rules() { }

}

