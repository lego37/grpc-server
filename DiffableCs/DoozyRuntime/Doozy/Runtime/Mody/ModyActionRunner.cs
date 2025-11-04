namespace Doozy.Runtime.Mody;

public class ModyActionRunner
{
	public ModyModule Module; //Field offset: 0x10
	public string ActionName; //Field offset: 0x18
	public bool BoolValue; //Field offset: 0x20
	public Color ColorValue; //Field offset: 0x24
	public double DoubleValue; //Field offset: 0x38
	public float FloatValue; //Field offset: 0x40
	public GameObject GameObjectValue; //Field offset: 0x48
	public int IntValue; //Field offset: 0x50
	public long LongValue; //Field offset: 0x58
	public MonoBehaviour MonoBehaviourValue; //Field offset: 0x60
	public object GenericValue; //Field offset: 0x68
	public ScriptableObject ScriptableObjectValue; //Field offset: 0x70
	public Sprite SpriteValue; //Field offset: 0x78
	public string StringValue; //Field offset: 0x80
	public Texture TextureValue; //Field offset: 0x88
	public Texture2D Texture2DValue; //Field offset: 0x90
	public Vector2 Vector2Value; //Field offset: 0x98
	public Vector3 Vector3Value; //Field offset: 0xA0
	public Vector4 Vector4Value; //Field offset: 0xAC
	public RunAction Run; //Field offset: 0xBC
	public bool IgnoreCooldown; //Field offset: 0xC0

	public ModyActionRunner() { }

	public ValueTuple<Boolean, String> CanExecute() { }

	public void Execute(bool debug = false) { }

	public void Reset() { }

}

