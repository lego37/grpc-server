namespace Uncapped.Systems.Settings;

public class RangePreviewSystemSettings
{
	public ComputeShader FullScreenDecalCompute; //Field offset: 0x10
	public int DecalLayerMask; //Field offset: 0x18
	[Tooltip("[min-max] Only render decal if worldspace Y falls into this range")]
	public Vector2 RenderingYRange; //Field offset: 0x1C
	[Tooltip("Set to 180 degrees to disable angle fade")]
	public float StartAngleFade; //Field offset: 0x24
	public float EndAngleFade; //Field offset: 0x28
	public float OuterBorderWidth; //Field offset: 0x2C
	public Color FriendlyDecalColor; //Field offset: 0x30
	public Color EnemyDecalColor; //Field offset: 0x40
	public Color FriendlyBorderColor; //Field offset: 0x50
	public Color EnemyBorderColor; //Field offset: 0x60
	public Color FriendlyInnerCircleColor; //Field offset: 0x70
	public Color EnemyInnerCircleColor; //Field offset: 0x80
	public float InnerCircleWidth; //Field offset: 0x90
	public float RotationSpeed; //Field offset: 0x94
	public float RadialTiling; //Field offset: 0x98
	public Texture2D InnerRadialTexture; //Field offset: 0xA0
	public Texture2D OuterRadialTexture; //Field offset: 0xA8
	public AnimationCurve GlobalFadeInAnimation; //Field offset: 0xB0

	public RangePreviewSystemSettings() { }

}

