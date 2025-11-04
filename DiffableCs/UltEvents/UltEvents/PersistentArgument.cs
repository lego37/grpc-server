namespace UltEvents;

public sealed class PersistentArgument
{
	[SerializeField]
	internal PersistentArgumentType _Type; //Field offset: 0x10
	[SerializeField]
	internal int _Int; //Field offset: 0x14
	[SerializeField]
	internal string _String; //Field offset: 0x18
	[SerializeField]
	internal float _X; //Field offset: 0x20
	[SerializeField]
	internal float _Y; //Field offset: 0x24
	[SerializeField]
	internal float _Z; //Field offset: 0x28
	[SerializeField]
	internal float _W; //Field offset: 0x2C
	[SerializeField]
	internal object _Object; //Field offset: 0x30
	private Type _SystemType; //Field offset: 0x38
	internal bool _HasSystemType; //Field offset: 0x40
	private object _Value; //Field offset: 0x48

	public bool Bool
	{
		 get { } //Length: 8
		 set { } //Length: 107
	}

	public Color Color
	{
		 get { } //Length: 27
		 set { } //Length: 100
	}

	public Color32 Color32
	{
		 get { } //Length: 41
		 set { } //Length: 132
	}

	public object Enum
	{
		 get { } //Length: 106
		 set { } //Length: 186
	}

	public float Float
	{
		 get { } //Length: 6
		 set { } //Length: 84
	}

	public int Int
	{
		 get { } //Length: 4
		 set { } //Length: 82
	}

	public object Object
	{
		 get { } //Length: 219
		 set { } //Length: 526
	}

	public object Parameter
	{
		 get { } //Length: 216
	}

	public int ParameterIndex
	{
		 get { } //Length: 4
		 set { } //Length: 82
	}

	public Quaternion Quaternion
	{
		 get { } //Length: 165
		 set { } //Length: 140
	}

	public Rect Rect
	{
		 get { } //Length: 27
		 set { } //Length: 100
	}

	public object ReturnedValue
	{
		 get { } //Length: 216
	}

	public int ReturnedValueIndex
	{
		 get { } //Length: 4
		 set { } //Length: 82
	}

	public string String
	{
		 get { } //Length: 5
		 set { } //Length: 249
	}

	public internal Type SystemType
	{
		 get { } //Length: 144
		internal set { } //Length: 632
	}

	public internal PersistentArgumentType Type
	{
		 get { } //Length: 112
		internal set { } //Length: 342
	}

	public object Value
	{
		 get { } //Length: 1576
		 set { } //Length: 2852
	}

	public Vector2 Vector2
	{
		 get { } //Length: 19
		 set { } //Length: 101
	}

	public Vector3 Vector3
	{
		 get { } //Length: 21
		 set { } //Length: 100
	}

	public Vector4 Vector4
	{
		 get { } //Length: 27
		 set { } //Length: 100
	}

	public PersistentArgument() { }

	public PersistentArgument(Type type) { }

	[Conditional("UNITY_EDITOR")]
	private void AssertType(PersistentArgumentType type) { }

	public PersistentArgument Clone() { }

	public bool get_Bool() { }

	public Color get_Color() { }

	public Color32 get_Color32() { }

	public object get_Enum() { }

	public float get_Float() { }

	public int get_Int() { }

	public object get_Object() { }

	public object get_Parameter() { }

	public int get_ParameterIndex() { }

	public Quaternion get_Quaternion() { }

	public Rect get_Rect() { }

	public object get_ReturnedValue() { }

	public int get_ReturnedValueIndex() { }

	public string get_String() { }

	public Type get_SystemType() { }

	public PersistentArgumentType get_Type() { }

	public object get_Value() { }

	public Vector2 get_Vector2() { }

	public Vector3 get_Vector3() { }

	public Vector4 get_Vector4() { }

	public static Type GetArgumentType(PersistentArgumentType type, float secondaryType, string assemblyQualifiedName) { }

	public static PersistentArgumentType GetArgumentType(Type type, out string assemblyQualifiedName, out int linkIndex) { }

	public void set_Bool(bool value) { }

	public void set_Color(Color value) { }

	public void set_Color32(Color32 value) { }

	public void set_Enum(object value) { }

	public void set_Float(float value) { }

	public void set_Int(int value) { }

	public void set_Object(object value) { }

	public void set_ParameterIndex(int value) { }

	public void set_Quaternion(Quaternion value) { }

	public void set_Rect(Rect value) { }

	public void set_ReturnedValueIndex(int value) { }

	public void set_String(string value) { }

	internal void set_SystemType(Type value) { }

	internal void set_Type(PersistentArgumentType value) { }

	public void set_Value(object value) { }

	public void set_Vector2(Vector2 value) { }

	public void set_Vector3(Vector3 value) { }

	public void set_Vector4(Vector4 value) { }

	public virtual string ToString() { }

}

