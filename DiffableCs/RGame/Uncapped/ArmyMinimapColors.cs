namespace Uncapped;

public class ArmyMinimapColors
{
	public Color Color; //Field offset: 0x10
	[Tooltip("Used if EntitySprite has UseInactiveColor togged on. Ex. used for dormant expansions")]
	public Color InactiveColor; //Field offset: 0x20

	public ArmyMinimapColors() { }

}

