namespace Grpc.Core.Logging;

public class TextWriterLogger : ILogger
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public TextWriter textWriter; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal TextWriter <.ctor>b__0() { }

	}

	private const string DateTimeFormatString = "MMdd HH:mm:ss.ffffff"; //Field offset: 0x0
	private readonly Func<TextWriter> textWriterProvider; //Field offset: 0x10
	private readonly Type forType; //Field offset: 0x18
	private readonly string forTypeString; //Field offset: 0x20

	protected Type AssociatedType
	{
		 get { } //Length: 5
	}

	public TextWriterLogger(TextWriter textWriter) { }

	public TextWriterLogger(Func<TextWriter> textWriterProvider) { }

	protected TextWriterLogger(Func<TextWriter> textWriterProvider, Type forType) { }

	public override void Debug(string message) { }

	public override void Debug(string format, Object[] formatArgs) { }

	public override void Error(string message) { }

	public override void Error(string format, Object[] formatArgs) { }

	public override void Error(Exception exception, string message) { }

	public override ILogger ForType() { }

	protected Type get_AssociatedType() { }

	public override void Info(string message) { }

	public override void Info(string format, Object[] formatArgs) { }

	private void Log(string severityString, string message) { }

	public override void Warning(string message) { }

	public override void Warning(string format, Object[] formatArgs) { }

	public override void Warning(Exception exception, string message) { }

}

