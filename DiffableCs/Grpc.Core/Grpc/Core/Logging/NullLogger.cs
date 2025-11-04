namespace Grpc.Core.Logging;

public sealed class NullLogger : ILogger
{

	public NullLogger() { }

	public override void Debug(string message) { }

	public override void Debug(string format, Object[] formatArgs) { }

	public override void Error(string message) { }

	public override void Error(Exception exception, string message) { }

	public override void Error(string format, Object[] formatArgs) { }

	public override ILogger ForType() { }

	public override void Info(string message) { }

	public override void Info(string format, Object[] formatArgs) { }

	public override void Warning(string message) { }

	public override void Warning(Exception exception, string message) { }

	public override void Warning(string format, Object[] formatArgs) { }

}

