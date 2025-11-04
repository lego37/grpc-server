namespace Uncapped.UI;

[RequireComponent(typeof(LocalizeStringEvent))]
public class LocalizeStringArgumentBindReceiver : MonoBehaviour
{
	private LocalizeStringEvent _localizeStringEvent; //Field offset: 0x20
	private String[] _args; //Field offset: 0x28

	[Tooltip("For editor preview debugging only. These values will not be saved.")]
	public string Arg1
	{
		 get { } //Length: 39
		 set { } //Length: 112
	}

	[Tooltip("For editor preview debugging only. These values will not be saved.")]
	public string Arg2
	{
		 get { } //Length: 39
		 set { } //Length: 112
	}

	[Tooltip("For editor preview debugging only. These values will not be saved.")]
	public string Arg3
	{
		 get { } //Length: 39
		 set { } //Length: 112
	}

	[Tooltip("For editor preview debugging only. These values will not be saved.")]
	public string Arg4
	{
		 get { } //Length: 39
		 set { } //Length: 112
	}

	public LocalizeStringArgumentBindReceiver() { }

	public string get_Arg1() { }

	public string get_Arg2() { }

	public string get_Arg3() { }

	public string get_Arg4() { }

	public void set_Arg1(string value) { }

	public void set_Arg2(string value) { }

	public void set_Arg3(string value) { }

	public void set_Arg4(string value) { }

	private void UpdateLocalizeString() { }

}

