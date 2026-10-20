namespace SpriteShadersUltimate.Demo;

public class Demo_TriggerEvent
{
	[Header("Delay:")]
	public float delay; //Field offset: 0x10
	[Header("Change Fader:")]
	public ShaderFaderSSU fader; //Field offset: 0x18
	public bool faderState; //Field offset: 0x20
	public bool negateState; //Field offset: 0x21
	[Header("Snap Player:")]
	public bool snapPlayer; //Field offset: 0x22
	public bool isRelative; //Field offset: 0x23
	public Vector3 snapPosition; //Field offset: 0x24
	[Header("Hurt Player:")]
	public bool hurtPlayer; //Field offset: 0x30
	public Vector2 velocity; //Field offset: 0x34

	public Demo_TriggerEvent() { }

	public void Play(Transform source) { }

}

