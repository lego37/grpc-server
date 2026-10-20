namespace Doozy.Runtime.Signals;

public class SignalPayload
{
	internal enum ValueType
	{
		None = 0,
		Integer = 1,
		Boolean = 2,
		Float = 3,
		String = 4,
		Color = 5,
		Vector2 = 6,
		Vector3 = 7,
		Vector4 = 8,
	}

	[SerializeField]
	private StreamId StreamId; //Field offset: 0x10
	[SerializeField]
	private ValueType SignalValueType; //Field offset: 0x18
	[SerializeField]
	private int IntegerValue; //Field offset: 0x1C
	[SerializeField]
	private bool BooleanValue; //Field offset: 0x20
	[SerializeField]
	private float FloatValue; //Field offset: 0x24
	[SerializeField]
	private string StringValue; //Field offset: 0x28
	[SerializeField]
	private Color ColorValue; //Field offset: 0x30
	[SerializeField]
	private Vector2 Vector2Value; //Field offset: 0x40
	[SerializeField]
	private Vector3 Vector3Value; //Field offset: 0x48
	[SerializeField]
	private Vector4 Vector4Value; //Field offset: 0x54

	public bool booleanValue
	{
		 get { } //Length: 5
		 set { } //Length: 45
	}

	public Color colorValue
	{
		 get { } //Length: 11
		 set { } //Length: 48
	}

	public float floatValue
	{
		 get { } //Length: 6
		 set { } //Length: 47
	}

	public int integerValue
	{
		 get { } //Length: 4
		 set { } //Length: 43
	}

	public ValueType signalValueType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public StreamId streamId
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public string stringValue
	{
		 get { } //Length: 5
		 set { } //Length: 108
	}

	public Vector2 vector2Value
	{
		 get { } //Length: 19
		 set { } //Length: 49
	}

	public Vector3 vector3Value
	{
		 get { } //Length: 19
		 set { } //Length: 56
	}

	public Vector4 vector4Value
	{
		 get { } //Length: 11
		 set { } //Length: 48
	}

	public SignalPayload() { }

	public bool get_booleanValue() { }

	public Color get_colorValue() { }

	public float get_floatValue() { }

	public int get_integerValue() { }

	public ValueType get_signalValueType() { }

	public StreamId get_streamId() { }

	public string get_stringValue() { }

	public Vector2 get_vector2Value() { }

	public Vector3 get_vector3Value() { }

	public Vector4 get_vector4Value() { }

	public void Reset() { }

	public SignalPayload SendSignal() { }

	public void set_booleanValue(bool value) { }

	public void set_colorValue(Color value) { }

	public void set_floatValue(float value) { }

	public void set_integerValue(int value) { }

	public void set_signalValueType(ValueType value) { }

	public void set_streamId(StreamId value) { }

	public void set_stringValue(string value) { }

	public void set_vector2Value(Vector2 value) { }

	public void set_vector3Value(Vector3 value) { }

	public void set_vector4Value(Vector4 value) { }

	public SignalPayload SetValue(int value) { }

	public SignalPayload SetValue(bool value) { }

	public SignalPayload SetValue(float value) { }

	public SignalPayload SetValue(string value) { }

	public SignalPayload SetValue(Color value) { }

	public SignalPayload SetValue(Vector2 value) { }

	public SignalPayload SetValue(Vector3 value) { }

	public SignalPayload SetValue(Vector4 value) { }

	public virtual string ToString() { }

}

