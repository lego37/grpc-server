namespace Uncapped;

public class Radial : IFillBehaviour
{
	private const float SolidValue = 0; //Field offset: 0x0
	private const float EmptyValue = 360; //Field offset: 0x0
	private static readonly int Arc2Id; //Field offset: 0x0
	public bool ToSolid; //Field offset: 0x10

	private static Radial() { }

	public Radial() { }

	private override void Uncapped.IFillBehaviour.UpdateProgress(SpriteRenderer sprite, float progress) { }

}

