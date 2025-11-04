namespace Uncapped;

public interface ICrashReporter
{

	public void AddStaticMetadata(in CrashMetadata metadata) { }

	public void LeaveBreadcrumb(string message, Dictionary<String, Object> breadcrumbMetadata = null) { }

	public CrashEnricherRegistrationToken RegisterDynamicMetadataEnricher(Func<CrashMetadata> metadataFunc) { }

	public void SendReport(Exception exception) { }

	public void SetEnabled(bool enabled) { }

	public void UnregisterDynamicMetadataEnricher(CrashEnricherRegistrationToken registrationToken) { }

}

