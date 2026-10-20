namespace Doozy.Runtime.Reactor.Targets;

[AddComponentMenu("Reactor/Targets/Image Color Target")]
[RequireComponent(typeof(Image))]
public class ImageColorTarget : ReactorMetaColorTarget<Image>
{

	public virtual Type targetType
	{
		 get { } //Length: 175
	}

	public ImageColorTarget() { }

	public virtual Type get_targetType() { }

	public virtual Color GetColor() { }

	public virtual void SetColor(Color value) { }

}

