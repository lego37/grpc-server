namespace Uncapped;

public class EntitySprite : IntegerElement<EntitySprite, EntitySpriteTable>
{
	[Tooltip("Name")]
	public string Name; //Field offset: 0x18
	[FormerlySerializedAs("UseTeamVariation")]
	[Tooltip("Does sprite follow 'self', 'ally', 'enemy' naming pattern for army differentiation?")]
	public bool UseArmyVariation; //Field offset: 0x20
	[Tooltip("Does this sprite have OnHit animation?")]
	public bool UseOnHitAnimation; //Field offset: 0x21
	[Tooltip("Should we use the enemy on death color for this entity?")]
	public bool UseEnemyOnDeathColor; //Field offset: 0x22
	[Tooltip("Should we scale this element based on size compared to 100x100 map?")]
	public bool ScaleElement; //Field offset: 0x23
	[Tooltip("Lower # = drawn on top of higher #.")]
	public uint ZPriority; //Field offset: 0x24
	public Sprite Sprite; //Field offset: 0x28
	[Tooltip("Uses MinimapInactiveColor instead of MinimapColor from ArmyColors")]
	public bool UseInactiveColor; //Field offset: 0x30

	public EntitySprite() { }

	public virtual string GetName() { }

}

