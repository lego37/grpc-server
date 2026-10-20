namespace Doozy.Runtime.Reactor.Targets;

[AddComponentMenu("Reactor/Targets/TextMeshPro Color Target")]
public class TextMeshProColorTarget : ReactorMetaColorTarget<TMP_Text>
{

	public virtual Type targetType
	{
		 get { } //Length: 175
	}

	public TextMeshProColorTarget() { }

	public virtual Type get_targetType() { }

	public virtual Color GetColor() { }

	public virtual void SetColor(Color value) { }

}

