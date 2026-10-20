namespace Uncapped;

public class MouseoverIntelligenceBarUnit : Condition
{
	public uint ArmyId; //Field offset: 0x18
	public IntKey<UnitType> UnitType; //Field offset: 0x1C
	public AssetReference Highlight; //Field offset: 0x20
	private UIIntelligenceBar _intelligenceBar; //Field offset: 0x28

	public MouseoverIntelligenceBarUnit() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

