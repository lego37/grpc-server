namespace Doozy.Runtime.Common;

public interface ILogger
{

	public void Log(object message) { }

	public void Log(object message, object context) { }

	public void LogError(object message) { }

	public void LogError(object message, object context) { }

	public void LogWarning(object message) { }

	public void LogWarning(object message, object context) { }

}

