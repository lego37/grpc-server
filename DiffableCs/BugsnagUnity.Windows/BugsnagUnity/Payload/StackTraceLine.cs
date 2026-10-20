namespace BugsnagUnity.Payload;

public class StackTraceLine : Dictionary<String, Object>, IStackframe
{
	[CompilerGenerated]
	private static readonly Regex <StackTraceLineRegex>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly Regex <StackTraceAndroidJavaLineRegex>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private string <FrameAddress>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Nullable<Boolean> <IsLr>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private Nullable<Boolean> <IsPc>k__BackingField; //Field offset: 0x5A
	[CompilerGenerated]
	private string <MachoFile>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private string <MachoLoadAddress>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private string <MachoUuid>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private string <MachoVmAddress>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private string <SymbolAddress>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private Nullable<Boolean> <InProject>k__BackingField; //Field offset: 0x88

	public override string File
	{
		 get { } //Length: 208
		 set { } //Length: 101
	}

	public override string FrameAddress
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public override Nullable<Boolean> InProject
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override Nullable<Boolean> IsLr
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public override Nullable<Boolean> IsPc
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public override Nullable<Int32> LineNumber
	{
		 get { } //Length: 423
		 set { } //Length: 140
	}

	public override string MachoFile
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public override string MachoLoadAddress
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public override string MachoUuid
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public override string MachoVmAddress
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public override string Method
	{
		 get { } //Length: 208
		 set { } //Length: 101
	}

	private static Regex StackTraceAndroidJavaLineRegex
	{
		[CompilerGenerated]
		private get { } //Length: 84
	}

	private static Regex StackTraceLineRegex
	{
		[CompilerGenerated]
		private get { } //Length: 83
	}

	public override string SymbolAddress
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	private static StackTraceLine() { }

	internal StackTraceLine(string file, Nullable<Int32> lineNumber, string methodName) { }

	internal StackTraceLine(Dictionary<String, Object> data) { }

	public static StackTraceLine FromAndroidJavaMessage(string message) { }

	public static StackTraceLine FromLogMessage(string message) { }

	internal static StackTraceLine FromStackFrame(StackFrame stackFrame) { }

	public override string get_File() { }

	[CompilerGenerated]
	public override string get_FrameAddress() { }

	[CompilerGenerated]
	public override Nullable<Boolean> get_InProject() { }

	[CompilerGenerated]
	public override Nullable<Boolean> get_IsLr() { }

	[CompilerGenerated]
	public override Nullable<Boolean> get_IsPc() { }

	public override Nullable<Int32> get_LineNumber() { }

	[CompilerGenerated]
	public override string get_MachoFile() { }

	[CompilerGenerated]
	public override string get_MachoLoadAddress() { }

	[CompilerGenerated]
	public override string get_MachoUuid() { }

	[CompilerGenerated]
	public override string get_MachoVmAddress() { }

	public override string get_Method() { }

	[CompilerGenerated]
	private static Regex get_StackTraceAndroidJavaLineRegex() { }

	[CompilerGenerated]
	private static Regex get_StackTraceLineRegex() { }

	[CompilerGenerated]
	public override string get_SymbolAddress() { }

	public override void set_File(string value) { }

	[CompilerGenerated]
	public override void set_FrameAddress(string value) { }

	[CompilerGenerated]
	public override void set_InProject(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public override void set_IsLr(Nullable<Boolean> value) { }

	[CompilerGenerated]
	public override void set_IsPc(Nullable<Boolean> value) { }

	public override void set_LineNumber(Nullable<Int32> value) { }

	[CompilerGenerated]
	public override void set_MachoFile(string value) { }

	[CompilerGenerated]
	public override void set_MachoLoadAddress(string value) { }

	[CompilerGenerated]
	public override void set_MachoUuid(string value) { }

	[CompilerGenerated]
	public override void set_MachoVmAddress(string value) { }

	public override void set_Method(string value) { }

	[CompilerGenerated]
	public override void set_SymbolAddress(string value) { }

}

