namespace Doozy.Runtime.Mody.Actions;

public class ScriptableObjectModyAction : MetaModyAction<ScriptableObject>
{

	public ScriptableObjectModyAction(MonoBehaviour behaviour, string actionName, UnityAction<ScriptableObject> callback) { }

	public virtual bool SetValue(object objectValue) { }

}

