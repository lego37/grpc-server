namespace Doozy.Runtime.Reactor.Targets;

[AddComponentMenu("Reactor/Targets/SpriteMask Sprite Target")]
[RequireComponent(typeof(SpriteMask))]
public class SpriteMaskSpriteTarget : ReactorMetaSpriteTarget<SpriteMask>
{

	public virtual Type targetType
	{
		 get { } //Length: 175
	}

	public SpriteMaskSpriteTarget() { }

	public virtual Type get_targetType() { }

	public virtual Sprite GetSprite() { }

	public virtual void SetSprite(Sprite value) { }

}

