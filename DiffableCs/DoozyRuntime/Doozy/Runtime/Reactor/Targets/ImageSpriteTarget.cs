namespace Doozy.Runtime.Reactor.Targets;

[AddComponentMenu("Reactor/Targets/Image Sprite Target")]
[RequireComponent(typeof(Image))]
public class ImageSpriteTarget : ReactorMetaSpriteTarget<Image>
{

	public virtual Type targetType
	{
		 get { } //Length: 175
	}

	public ImageSpriteTarget() { }

	public virtual Type get_targetType() { }

	public virtual Sprite GetSprite() { }

	public virtual void SetSprite(Sprite value) { }

}

