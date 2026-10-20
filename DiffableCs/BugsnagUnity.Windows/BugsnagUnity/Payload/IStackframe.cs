namespace BugsnagUnity.Payload;

public interface IStackframe
{

	public string File
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string FrameAddress
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Nullable<Boolean> InProject
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Nullable<Boolean> IsLr
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Nullable<Boolean> IsPc
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Nullable<Int32> LineNumber
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string MachoFile
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string MachoLoadAddress
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string MachoUuid
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string MachoVmAddress
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string Method
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string SymbolAddress
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string get_File() { }

	public string get_FrameAddress() { }

	public Nullable<Boolean> get_InProject() { }

	public Nullable<Boolean> get_IsLr() { }

	public Nullable<Boolean> get_IsPc() { }

	public Nullable<Int32> get_LineNumber() { }

	public string get_MachoFile() { }

	public string get_MachoLoadAddress() { }

	public string get_MachoUuid() { }

	public string get_MachoVmAddress() { }

	public string get_Method() { }

	public string get_SymbolAddress() { }

	public void set_File(string value) { }

	public void set_FrameAddress(string value) { }

	public void set_InProject(Nullable<Boolean> value) { }

	public void set_IsLr(Nullable<Boolean> value) { }

	public void set_IsPc(Nullable<Boolean> value) { }

	public void set_LineNumber(Nullable<Int32> value) { }

	public void set_MachoFile(string value) { }

	public void set_MachoLoadAddress(string value) { }

	public void set_MachoUuid(string value) { }

	public void set_MachoVmAddress(string value) { }

	public void set_Method(string value) { }

	public void set_SymbolAddress(string value) { }

}

