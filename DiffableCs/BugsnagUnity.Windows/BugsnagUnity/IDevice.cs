namespace BugsnagUnity;

public interface IDevice
{

	public string BrowserName
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string BrowserVersion
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public String[] CpuAbi
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Nullable<Boolean> Jailbroken
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string Locale
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string Manufacturer
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string Model
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string ModelNumber
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string OsName
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string OsVersion
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IDictionary<String, Object> RuntimeVersions
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Nullable<Int64> TotalMemory
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string UserAgent
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string get_BrowserName() { }

	public string get_BrowserVersion() { }

	public String[] get_CpuAbi() { }

	public string get_Id() { }

	public Nullable<Boolean> get_Jailbroken() { }

	public string get_Locale() { }

	public string get_Manufacturer() { }

	public string get_Model() { }

	public string get_ModelNumber() { }

	public string get_OsName() { }

	public string get_OsVersion() { }

	public IDictionary<String, Object> get_RuntimeVersions() { }

	public Nullable<Int64> get_TotalMemory() { }

	public string get_UserAgent() { }

	public void set_BrowserName(string value) { }

	public void set_BrowserVersion(string value) { }

	public void set_CpuAbi(String[] value) { }

	public void set_Id(string value) { }

	public void set_Jailbroken(Nullable<Boolean> value) { }

	public void set_Locale(string value) { }

	public void set_Manufacturer(string value) { }

	public void set_Model(string value) { }

	public void set_ModelNumber(string value) { }

	public void set_OsName(string value) { }

	public void set_OsVersion(string value) { }

	public void set_RuntimeVersions(IDictionary<String, Object> value) { }

	public void set_TotalMemory(Nullable<Int64> value) { }

	public void set_UserAgent(string value) { }

}

