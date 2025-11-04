namespace Uncapped.AI;

[CreateAssetMenu(fileName = "UnitRule", menuName = "Scriptable Objects/AIFuzzyTuning/UnitRule", order = 1)]
public class UnitRule : ScriptableObject, IRuleSet<UnitGroupInput, UnitMutuallyExclusiveOutput>, IRuleId
{
	public string Comment; //Field offset: 0x18
	public RuleEntry<UnitGroupInput>[] RuleInputs; //Field offset: 0x20
	public bool Enable; //Field offset: 0x28
	public UnitCrispOutput[] CrispOutputs; //Field offset: 0x30

	private override uint Uncapped.AI.IRuleId.Id
	{
		private get { } //Length: 7
	}

	private override CrispOutput<UnitMutuallyExclusiveOutput>[] Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitMutuallyExclusiveOutput>.CrispOutputs
	{
		private get { } //Length: 5
	}

	private override string Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitMutuallyExclusiveOutput>.DebugName
	{
		private get { } //Length: 79
	}

	private override bool Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitMutuallyExclusiveOutput>.Enabled
	{
		private get { } //Length: 5
	}

	private override string Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitMutuallyExclusiveOutput>.FileName
	{
		private get { } //Length: 7
	}

	private override RuleEntry<UnitGroupInput>[] Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitMutuallyExclusiveOutput>.Rules
	{
		private get { } //Length: 5
	}

	public UnitRule() { }

	private override uint Uncapped.AI.IRuleId.get_Id() { }

	private override CrispOutput<UnitMutuallyExclusiveOutput>[] Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitMutuallyExclusiveOutput>.get_CrispOutputs() { }

	private override string Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitMutuallyExclusiveOutput>.get_DebugName() { }

	private override bool Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitMutuallyExclusiveOutput>.get_Enabled() { }

	private override string Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitMutuallyExclusiveOutput>.get_FileName() { }

	private override RuleEntry<UnitGroupInput>[] Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitMutuallyExclusiveOutput>.get_Rules() { }

}

