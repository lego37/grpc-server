namespace Grpc.Core.Logging;

public class LogLevelFilterLogger : ILogger
{
	private const string CoreVerbosityEnvVarName = "GRPC_VERBOSITY"; //Field offset: 0x0
	private readonly ILogger innerLogger; //Field offset: 0x10
	private readonly LogLevel logLevel; //Field offset: 0x18

	public LogLevelFilterLogger(ILogger logger, LogLevel logLevel) { }

	public LogLevelFilterLogger(ILogger logger, LogLevel defaultLogLevel, bool fromEnvironmentVariable) { }

	public override void Debug(string message) { }

	public override void Debug(string format, Object[] formatArgs) { }

	public override void Error(string message) { }

	public override void Error(string format, Object[] formatArgs) { }

	public override void Error(Exception exception, string message) { }

	public override ILogger ForType() { }

	private static LogLevel GetLogLevelFromEnvironment(LogLevel defaultLogLevel, bool fromEnvironmentVariable) { }

	public override void Info(string message) { }

	public override void Info(string format, Object[] formatArgs) { }

	public override void Warning(string message) { }

	public override void Warning(string format, Object[] formatArgs) { }

	public override void Warning(Exception exception, string message) { }

}

