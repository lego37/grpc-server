namespace BugsnagUnity.Payload;

[Nullable(0)]
[NullableContext(2)]
public class Device : PayloadContainer, IDevice
{
	[Nullable(1)]
	private const string BROWSER_NAME_KEY = "browserName"; //Field offset: 0x0
	[Nullable(1)]
	private const string BROWSER_VERSION_KEY = "browserVersion"; //Field offset: 0x0
	[Nullable(1)]
	private const string CPU_ABI_KEY = "cpuAbi"; //Field offset: 0x0
	[Nullable(1)]
	private const string ID_KEY = "id"; //Field offset: 0x0
	[Nullable(1)]
	private const string JAILBROKEN_KEY = "jailbroken"; //Field offset: 0x0
	[Nullable(1)]
	private const string LOCALE_KEY = "locale"; //Field offset: 0x0
	[Nullable(1)]
	private const string MANUFACTURER_KEY = "manufacturer"; //Field offset: 0x0
	[Nullable(1)]
	private const string MODEL_KEY = "model"; //Field offset: 0x0
	[Nullable(1)]
	private const string MODEL_NUMBER_KEY = "modelNumber"; //Field offset: 0x0
	[Nullable(1)]
	private const string OS_NAME_KEY = "osName"; //Field offset: 0x0
	[Nullable(1)]
	private const string OS_VERSION_KEY = "osVersion"; //Field offset: 0x0
	[Nullable(1)]
	private const string RUNTIME_VERSIONS_KEY = "runtimeVersions"; //Field offset: 0x0
	[Nullable(1)]
	private const string TOTAL_MEMORY_KEY = "totalMemory"; //Field offset: 0x0
	[Nullable(1)]
	private const string USER_AGENT_KEY = "userAgent"; //Field offset: 0x0

	public override string BrowserName
	{
		 get { } //Length: 117
		 set { } //Length: 131
	}

	public override string BrowserVersion
	{
		 get { } //Length: 117
		 set { } //Length: 131
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1}])]
	public override String[] CpuAbi
	{
		 get { } //Length: 134
		 set { } //Length: 131
	}

	public override string Id
	{
		 get { } //Length: 117
		 set { } //Length: 131
	}

	public override Nullable<Boolean> Jailbroken
	{
		 get { } //Length: 246
		 set { } //Length: 173
	}

	public override string Locale
	{
		 get { } //Length: 117
		 set { } //Length: 131
	}

	public override string Manufacturer
	{
		 get { } //Length: 117
		 set { } //Length: 131
	}

	public override string Model
	{
		 get { } //Length: 117
		 set { } //Length: 131
	}

	public override string ModelNumber
	{
		 get { } //Length: 117
		 set { } //Length: 131
	}

	public override string OsName
	{
		 get { } //Length: 117
		 set { } //Length: 131
	}

	public override string OsVersion
	{
		 get { } //Length: 117
		 set { } //Length: 131
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1}])]
	public override IDictionary<String, Object> RuntimeVersions
	{
		 get { } //Length: 134
		 set { } //Length: 131
	}

	public override Nullable<Int64> TotalMemory
	{
		 get { } //Length: 247
		 set { } //Length: 176
	}

	public override string UserAgent
	{
		 get { } //Length: 117
		 set { } //Length: 131
	}

	[NullableContext(1)]
	internal Device(Configuration configuration, string deviceId) { }

	[NullableContext(1)]
	internal Device(Dictionary<String, Object> cachedData) { }

	private void AddOsInfo() { }

	[NullableContext(1)]
	private void AddRuntimeVersions(Configuration configuration) { }

	public override string get_BrowserName() { }

	public override string get_BrowserVersion() { }

	public override String[] get_CpuAbi() { }

	public override string get_Id() { }

	public override Nullable<Boolean> get_Jailbroken() { }

	public override string get_Locale() { }

	public override string get_Manufacturer() { }

	public override string get_Model() { }

	public override string get_ModelNumber() { }

	public override string get_OsName() { }

	public override string get_OsVersion() { }

	public override IDictionary<String, Object> get_RuntimeVersions() { }

	public override Nullable<Int64> get_TotalMemory() { }

	public override string get_UserAgent() { }

	public override void set_BrowserName(string value) { }

	public override void set_BrowserVersion(string value) { }

	public override void set_CpuAbi(String[] value) { }

	public override void set_Id(string value) { }

	public override void set_Jailbroken(Nullable<Boolean> value) { }

	public override void set_Locale(string value) { }

	public override void set_Manufacturer(string value) { }

	public override void set_Model(string value) { }

	public override void set_ModelNumber(string value) { }

	public override void set_OsName(string value) { }

	public override void set_OsVersion(string value) { }

	public override void set_RuntimeVersions(IDictionary<String, Object> value) { }

	public override void set_TotalMemory(Nullable<Int64> value) { }

	public override void set_UserAgent(string value) { }

}

