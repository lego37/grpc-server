namespace Doozy.Runtime.Reactor.Targets;

public abstract class ReactorColorTarget : MonoBehaviour
{

	public Color color
	{
		 get { } //Length: 48
		 set { } //Length: 38
	}

	public abstract bool hasTarget
	{
		 get { } //Length: 0
	}

	public abstract Type targetType
	{
		 get { } //Length: 0
	}

	protected ReactorColorTarget() { }

	public static ReactorColorTarget FindTarget(GameObject gameObject) { }

	public Color get_color() { }

	public abstract bool get_hasTarget() { }

	public abstract Type get_targetType() { }

	public abstract Color GetColor() { }

	public void set_color(Color value) { }

	public abstract void SetColor(Color value) { }

}

