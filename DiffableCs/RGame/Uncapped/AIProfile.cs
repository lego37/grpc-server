namespace Uncapped;

public class AIProfile : IntegerElement<AIProfile, AIProfileTable>
{
	public static readonly IntKey<AIProfile> IsAITypeKey; //Field offset: 0x0
	public bool Enable; //Field offset: 0x18
	public GameMode GameMode; //Field offset: 0x1C
	public string Name; //Field offset: 0x20
	public AIConfigDefinition AIConfigDefinition; //Field offset: 0x28
	public AIFuzzyTuning AIFuzzyTuning; //Field offset: 0x30

	private static AIProfile() { }

	public AIProfile() { }

	public virtual string GetName() { }

	public AIConfig ToProto() { }

}

