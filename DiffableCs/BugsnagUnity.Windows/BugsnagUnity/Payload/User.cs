namespace BugsnagUnity.Payload;

[Nullable(0)]
[NullableContext(1)]
public class User : PayloadContainer, IUser
{
	private const string ID_KEY = "id"; //Field offset: 0x0
	private const string NAME_KEY = "name"; //Field offset: 0x0
	private const string EMAIL_KEY = "email"; //Field offset: 0x0
	internal UnityEvent PropertyChanged; //Field offset: 0x18

	public override string Email
	{
		 get { } //Length: 136
		 set { } //Length: 152
	}

	public override string Id
	{
		 get { } //Length: 136
		 set { } //Length: 152
	}

	public override string Name
	{
		 get { } //Length: 136
		 set { } //Length: 152
	}

	internal User() { }

	public User(string id, string email, string name) { }

	internal User Clone() { }

	public override string get_Email() { }

	public override string get_Id() { }

	public override string get_Name() { }

	public void set_Email(string value) { }

	public void set_Id(string value) { }

	public void set_Name(string value) { }

}

