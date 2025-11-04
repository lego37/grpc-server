namespace Doozy.Runtime.Mody.Actions;

public class GenericModyAction : MetaModyAction<Object>
{

	public GenericModyAction(MonoBehaviour behaviour, string actionName, UnityAction<Object> callback) { }

	public virtual bool SetValue(object objectValue) { }

}

