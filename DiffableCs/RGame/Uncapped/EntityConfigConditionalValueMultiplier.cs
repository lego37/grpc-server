namespace Uncapped;

public class EntityConfigConditionalValueMultiplier : IEntityConfigValueModifier
{
	[SerializeReference]
	private IEntityConfigPredicate _condition; //Field offset: 0x10
	[SerializeField]
	private float _multiply; //Field offset: 0x18

	public EntityConfigConditionalValueMultiplier() { }

	private override float Uncapped.IEntityConfigValueModifier.ModifyValue(EntityConfig entityConfig, float value) { }

}

