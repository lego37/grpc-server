namespace Doozy.Runtime.Reactor.Targets;

[AddComponentMenu("Reactor/Targets/SpriteRenderer Sprite Target")]
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteRendererSpriteTarget : ReactorMetaSpriteTarget<SpriteRenderer>
{

	public virtual Type targetType
	{
		 get { } //Length: 175
	}

	public SpriteRendererSpriteTarget() { }

	public virtual Type get_targetType() { }

	public virtual Sprite GetSprite() { }

	public virtual void SetSprite(Sprite value) { }

}

