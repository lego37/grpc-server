namespace BugsnagUnity;

public interface IUserEditor
{

	public IUser GetUser() { }

	public void SetUser(string id, string email, string name) { }

}

