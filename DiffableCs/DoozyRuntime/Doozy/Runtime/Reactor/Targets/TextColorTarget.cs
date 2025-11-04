namespace Doozy.Runtime.Reactor.Targets;

[AddComponentMenu("Reactor/Targets/Text Color Target")]
public class TextColorTarget : ReactorMetaColorTarget<Text>
{

	public virtual Type targetType
	{
		 get { } //Length: 175
	}

	public TextColorTarget() { }

	public virtual Type get_targetType() { }

	public virtual Color GetColor() { }

	public virtual void SetColor(Color value) { }

}

