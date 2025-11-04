namespace Uncapped.UI;

[RequireComponent(typeof(TextMeshProUGUI))]
public class LocalizeStringBindTMP : MonoBehaviour
{
	private TextMeshProUGUI _target; //Field offset: 0x20
	private LocalizedString _stringReference; //Field offset: 0x28
	private List<Object> _locArgs; //Field offset: 0x30

	public string Arg0
	{
		 get { } //Length: 153
		 set { } //Length: 13
	}

	public string Arg1
	{
		 get { } //Length: 155
		 set { } //Length: 15
	}

	public string Arg2
	{
		 get { } //Length: 155
		 set { } //Length: 15
	}

	public string Arg3
	{
		 get { } //Length: 155
		 set { } //Length: 15
	}

	public LocalizedString StringReference
	{
		 get { } //Length: 5
		 set { } //Length: 91
	}

	public LocalizeStringBindTMP() { }

	private void BindArg(int argIndex, object value) { }

	public string get_Arg0() { }

	public string get_Arg1() { }

	public string get_Arg2() { }

	public string get_Arg3() { }

	public LocalizedString get_StringReference() { }

	private void GetArg(int argIndex) { }

	public void set_Arg0(string value) { }

	public void set_Arg1(string value) { }

	public void set_Arg2(string value) { }

	public void set_Arg3(string value) { }

	public void set_StringReference(LocalizedString value) { }

	private void UpdateTargetText() { }

}

