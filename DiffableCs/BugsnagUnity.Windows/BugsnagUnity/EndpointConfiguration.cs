namespace BugsnagUnity;

public class EndpointConfiguration
{
	private const string DefaultNotifyEndpoint = "https://notify.bugsnag.com"; //Field offset: 0x0
	private const string DefaultSessionEndpoint = "https://sessions.bugsnag.com"; //Field offset: 0x0
	internal Uri Notify; //Field offset: 0x10
	internal Uri Session; //Field offset: 0x18

	internal bool IsValid
	{
		internal get { } //Length: 200
	}

	internal bool NotifyIsCustom
	{
		internal get { } //Length: 392
	}

	internal bool SessionIsCustom
	{
		internal get { } //Length: 392
	}

	internal EndpointConfiguration() { }

	public EndpointConfiguration(string notifyEndpoint, string sessionEndpoint) { }

	internal EndpointConfiguration Clone() { }

	internal bool get_IsValid() { }

	internal bool get_NotifyIsCustom() { }

	internal bool get_SessionIsCustom() { }

}

