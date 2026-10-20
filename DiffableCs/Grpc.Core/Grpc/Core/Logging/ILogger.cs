namespace Grpc.Core.Logging;

public interface ILogger
{

	public void Debug(string message) { }

	public void Debug(string format, Object[] formatArgs) { }

	public void Error(string message) { }

	public void Error(string format, Object[] formatArgs) { }

	public void Error(Exception exception, string message) { }

	public ILogger ForType() { }

	public void Info(string message) { }

	public void Info(string format, Object[] formatArgs) { }

	public void Warning(string message) { }

	public void Warning(string format, Object[] formatArgs) { }

	public void Warning(Exception exception, string message) { }

}

