namespace Unity.VisualScripting;

[UnitCategory("Events/State")]
public class OnExitState : ManualEventUnit<EmptyEventArgs>
{

	protected virtual string hookName
	{
		 get { } //Length: 49
	}

	public OnExitState() { }

	protected virtual string get_hookName() { }

}

