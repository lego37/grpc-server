namespace Uncapped.AI;

[CreateAssetMenu(fileName = "UnitAbilityRule", menuName = "Scriptable Objects/AIFuzzyTuning/UnitAbilityRule", order = 1)]
public class UnitAbilityRule : ScriptableObject, IRuleSet<UnitGroupInput, UnitGroupAbilityOutput>, IRuleId
{
	public string Comment; //Field offset: 0x18
	public RuleEntry<UnitGroupInput>[] RuleInputs; //Field offset: 0x20
	public bool Enable; //Field offset: 0x28
	public UnitAbilityCrispOutput[] CrispOutputs; //Field offset: 0x30

	private override uint Uncapped.AI.IRuleId.Id
	{
		private get { } //Length: 7
	}

	private override CrispOutput<UnitGroupAbilityOutput>[] Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitGroupAbilityOutput>.CrispOutputs
	{
		private get { } //Length: 5
	}

	private override string Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitGroupAbilityOutput>.DebugName
	{
		private get { } //Length: 79
	}

	private override bool Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitGroupAbilityOutput>.Enabled
	{
		private get { } //Length: 5
	}

	private override string Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitGroupAbilityOutput>.FileName
	{
		private get { } //Length: 7
	}

	private override RuleEntry<UnitGroupInput>[] Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitGroupAbilityOutput>.Rules
	{
		private get { } //Length: 5
	}

	public UnitAbilityRule() { }

	private override uint Uncapped.AI.IRuleId.get_Id() { }

	private override CrispOutput<UnitGroupAbilityOutput>[] Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitGroupAbilityOutput>.get_CrispOutputs() { }

	private override string Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitGroupAbilityOutput>.get_DebugName() { }

	private override bool Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitGroupAbilityOutput>.get_Enabled() { }

	private override string Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitGroupAbilityOutput>.get_FileName() { }

	private override RuleEntry<UnitGroupInput>[] Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitGroupAbilityOutput>.get_Rules() { }

}

