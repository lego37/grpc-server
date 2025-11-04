namespace Animancer;

public class MixerTransition2D : MixerTransition<MixerState`1<Vector2>, Vector2>, ITransition2D, ITransition<MixerState`1<Vector2>>, ITransition, IHasKey, IPolymorphic, ICopyable<MixerTransition2D>
{
	internal enum MixerType
	{
		Cartesian = 0,
		Directional = 1,
	}

	[SerializeField]
	private MixerType _Type; //Field offset: 0x68

	public MixerType Type
	{
		 get { } //Length: 5
	}

	public MixerTransition2D() { }

	public override void CopyFrom(MixerTransition2D copyFrom) { }

	public virtual MixerState<Vector2> CreateState() { }

	public MixerType get_Type() { }

}

