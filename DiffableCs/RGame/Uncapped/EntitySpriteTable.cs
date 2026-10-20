namespace Uncapped;

[CreateAssetMenu(fileName = "EntitySpriteTable", menuName = "Scriptable Objects/Tables/Entity Sprite Table", order = 1)]
public class EntitySpriteTable : IntTable<EntitySprite, EntitySpriteTable>
{
	public Color HitColor; //Field offset: 0x28
	[SerializeField]
	private Color _enemyOnDeathColor; //Field offset: 0x38
	[SerializeField]
	private Color _unitSelectedColor; //Field offset: 0x48
	[SerializeField]
	[Tooltip("How much do you want to Lerp between element original color & selected color value?")]
	private float _unitSelectedLerp; //Field offset: 0x58

	public Color EnemyOnDeathColor
	{
		 get { } //Length: 11
	}

	public Color UnitSelectedColor
	{
		 get { } //Length: 11
	}

	public float UnitSelectedLerp
	{
		 get { } //Length: 6
	}

	public EntitySpriteTable() { }

	public Color get_EnemyOnDeathColor() { }

	public Color get_UnitSelectedColor() { }

	public float get_UnitSelectedLerp() { }

}

