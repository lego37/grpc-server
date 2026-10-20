namespace Doozy.Runtime.Signals;

public class Signal
{
	[CompilerGenerated]
	private SignalStream <stream>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private SignalProvider <signalProvider>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Type <providerType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private object <signalSenderObject>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Type <senderType>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private GameObject <sourceGameObject>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <hasValue>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Type <valueType>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private object <valueAsObject>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <used>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private float <timestamp>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private string <message>k__BackingField; //Field offset: 0x60

	public bool hasProvider
	{
		 get { } //Length: 202
	}

	public bool hasSenderObject
	{
		 get { } //Length: 202
	}

	public bool hasSourceGameObject
	{
		 get { } //Length: 202
	}

	public private bool hasValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private string message
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private Type providerType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private Type senderType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private SignalProvider signalProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private object signalSenderObject
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private GameObject sourceGameObject
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private SignalStream stream
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private float timestamp
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private bool used
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private object valueAsObject
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private Type valueType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	internal Signal(SignalStream stream, SignalProvider signalProvider, bool hasValue = false, Type valueType = null) { }

	internal Signal(SignalStream stream, GameObject signalSource, SignalProvider signalProvider, object signalSender, bool hasValue = false, Type valueType = null) { }

	internal Signal(SignalStream stream, object senderObject, bool hasValue = false, Type valueType = null) { }

	internal Signal(SignalStream stream, GameObject signalSource, bool hasValue = false, Type valueType = null) { }

	internal Signal(SignalStream stream, bool hasValue = false, Type valueType = null) { }

	public Signal() { }

	public bool get_hasProvider() { }

	public bool get_hasSenderObject() { }

	public bool get_hasSourceGameObject() { }

	[CompilerGenerated]
	public bool get_hasValue() { }

	[CompilerGenerated]
	public string get_message() { }

	[CompilerGenerated]
	public Type get_providerType() { }

	[CompilerGenerated]
	public Type get_senderType() { }

	[CompilerGenerated]
	public SignalProvider get_signalProvider() { }

	[CompilerGenerated]
	public object get_signalSenderObject() { }

	[CompilerGenerated]
	public GameObject get_sourceGameObject() { }

	[CompilerGenerated]
	public SignalStream get_stream() { }

	[CompilerGenerated]
	public float get_timestamp() { }

	[CompilerGenerated]
	public bool get_used() { }

	[CompilerGenerated]
	public object get_valueAsObject() { }

	[CompilerGenerated]
	public Type get_valueType() { }

	public T GetValueUnsafe() { }

	internal void Recycle() { }

	public static bool Send(PlayerInput id, GameObject signalSource, string message = "") { }

	public static bool Send(PlayerInput id, string message = "") { }

	public static bool Send(Input id, T signalValue, object signalSender, string message = "") { }

	public static bool Send(Input id, T signalValue, SignalProvider signalProvider, string message = "") { }

	public static bool Send(Input id, T signalValue, GameObject signalSource, string message = "") { }

	public static bool Send(Input id, T signalValue, string message = "") { }

	public static bool Send(Input id, object signalSender, string message = "") { }

	public static bool Send(Input id, GameObject signalSource, string message = "") { }

	public static bool Send(PlayerInput id, SignalProvider signalProvider, string message = "") { }

	public static bool Send(Input id, string message = "") { }

	public static bool Send(Concede id, T signalValue, object signalSender, string message = "") { }

	public static bool Send(Concede id, T signalValue, SignalProvider signalProvider, string message = "") { }

	public static bool Send(Concede id, T signalValue, GameObject signalSource, string message = "") { }

	public static bool Send(Concede id, T signalValue, string message = "") { }

	public static bool Send(Concede id, object signalSender, string message = "") { }

	public static bool Send(Concede id, SignalProvider signalProvider, string message = "") { }

	public static bool Send(Input id, SignalProvider signalProvider, string message = "") { }

	public static bool Send(PlayerInput id, object signalSender, string message = "") { }

	public static bool Send(PlayerInput id, T signalValue, SignalProvider signalProvider, string message = "") { }

	public static bool Send(PlayerInput id, T signalValue, GameObject signalSource, string message = "") { }

	public static bool Send(Simulation id, T signalValue, SignalProvider signalProvider, string message = "") { }

	public static bool Send(Simulation id, T signalValue, GameObject signalSource, string message = "") { }

	public static bool Send(Simulation id, T signalValue, string message = "") { }

	public static bool Send(Simulation id, object signalSender, string message = "") { }

	public static bool Send(UI id, string message = "") { }

	public static bool Send(Simulation id, SignalProvider signalProvider, string message = "") { }

	public static bool Send(UI id, GameObject signalSource, string message = "") { }

	public static bool Send(PlayerInput id, T signalValue, string message = "") { }

	public static bool Send(UI id, SignalProvider signalProvider, string message = "") { }

	public static bool Send(Concede id, GameObject signalSource, string message = "") { }

	public static bool Send(UI id, T signalValue, string message = "") { }

	public static bool Send(UI id, T signalValue, GameObject signalSource, string message = "") { }

	public static bool Send(Simulation id, GameObject signalSource, string message = "") { }

	public static bool Send(Simulation id, string message = "") { }

	public static bool Send(PlayerInput id, T signalValue, object signalSender, string message = "") { }

	public static bool Send(Simulation id, T signalValue, object signalSender, string message = "") { }

	public static bool Send(UI id, object signalSender, string message = "") { }

	public static bool Send(Concede id, string message = "") { }

	public static bool Send(string streamCategory, string streamName, T signalValue, string message = "") { }

	public static bool Send(SignalStream stream, T signalValue, SignalProvider signalProvider, string message = "") { }

	public static bool Send(string streamCategory, string streamName, string message = "") { }

	public static bool Send(string streamCategory, string streamName, GameObject signalSource, string message = "") { }

	public static bool Send(string streamCategory, string streamName, SignalProvider signalProvider, string message = "") { }

	public static bool Send(SignalStream stream, T signalValue, object signalSender, string message = "") { }

	public static bool Send(Guid streamKey, string message = "") { }

	public static bool Send(Guid streamKey, GameObject signalSource, string message = "") { }

	public static bool Send(Guid streamKey, SignalProvider signalProvider, string message = "") { }

	public static bool Send(Guid streamKey, object signalSender, string message = "") { }

	public static bool Send(SignalStream stream, string message = "") { }

	public static bool Send(SignalStream stream, GameObject signalSource, string message = "") { }

	public static bool Send(SignalStream stream, SignalProvider signalProvider, string message = "") { }

	public static bool Send(string streamCategory, string streamName, object signalSender, string message = "") { }

	public static bool Send(UI id, T signalValue, SignalProvider signalProvider, string message = "") { }

	public static bool Send(SignalStream stream, object signalSender, string message = "") { }

	public static bool Send(SignalStream stream, T signalValue, GameObject signalSource, string message = "") { }

	public static bool Send(SignalStream stream, T signalValue, string message = "") { }

	public static bool Send(Guid streamKey, T signalValue, object signalSender, string message = "") { }

	public static bool Send(Guid streamKey, T signalValue, SignalProvider signalProvider, string message = "") { }

	public static bool Send(UI id, T signalValue, object signalSender, string message = "") { }

	public static bool Send(Guid streamKey, T signalValue, string message = "") { }

	public static bool Send(string streamCategory, string streamName, T signalValue, object signalSender, string message = "") { }

	public static bool Send(string streamCategory, string streamName, T signalValue, SignalProvider signalProvider, string message = "") { }

	public static bool Send(Guid streamKey, T signalValue, GameObject signalSource, string message = "") { }

	public static bool Send(string streamCategory, string streamName, T signalValue, GameObject signalSource, string message = "") { }

	[CompilerGenerated]
	protected private void set_hasValue(bool value) { }

	[CompilerGenerated]
	protected private void set_message(string value) { }

	[CompilerGenerated]
	protected private void set_providerType(Type value) { }

	[CompilerGenerated]
	protected private void set_senderType(Type value) { }

	[CompilerGenerated]
	protected private void set_signalProvider(SignalProvider value) { }

	[CompilerGenerated]
	protected private void set_signalSenderObject(object value) { }

	[CompilerGenerated]
	protected private void set_sourceGameObject(GameObject value) { }

	[CompilerGenerated]
	protected private void set_stream(SignalStream value) { }

	[CompilerGenerated]
	protected private void set_timestamp(float value) { }

	[CompilerGenerated]
	protected private void set_used(bool value) { }

	[CompilerGenerated]
	protected private void set_valueAsObject(object value) { }

	[CompilerGenerated]
	protected private void set_valueType(Type value) { }

	public bool TryGetValue(out T value) { }

	public bool TryGetValueType(out Type type) { }

	public void Use() { }

}

