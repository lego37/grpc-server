namespace Animancer;

public class LinearMixerTransition : MixerTransition<LinearMixerState, Single>, ITransition, ITransition<LinearMixerState>, ITransition, IHasKey, IPolymorphic, ICopyable<LinearMixerTransition>
{
	[SerializeField]
	[Tooltip("Should setting the Parameter above the highest threshold increase the Speed of the mixer proportionally?")]
	private bool _ExtrapolateSpeed; //Field offset: 0x68

	public bool ExtrapolateSpeed
	{
		 get { } //Length: 5
	}

	public virtual bool IsValid
	{
		 get { } //Length: 431
	}

	public LinearMixerTransition() { }

	public virtual void Apply(AnimancerState state) { }

	public override void CopyFrom(LinearMixerTransition copyFrom) { }

	public virtual LinearMixerState CreateState() { }

	public bool get_ExtrapolateSpeed() { }

	public virtual bool get_IsValid() { }

	public void SortByThresholds() { }

}

