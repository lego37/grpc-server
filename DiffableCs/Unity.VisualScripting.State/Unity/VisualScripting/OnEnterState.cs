namespace Unity.VisualScripting;

[UnitCategory("Events/State")]
public class OnEnterState : ManualEventUnit<EmptyEventArgs>
{

	protected virtual string hookName
	{
		 get { } //Length: 49
	}

	public OnEnterState() { }

	protected virtual string get_hookName() { }

}

