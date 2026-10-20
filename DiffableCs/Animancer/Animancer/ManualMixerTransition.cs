namespace Animancer;

public class ManualMixerTransition : ManualMixerTransition<ManualMixerState>, ITransition, ITransition<ManualMixerState>, ITransition, IHasKey, IPolymorphic, ICopyable<ManualMixerTransition>
{

	public ManualMixerTransition() { }

	public override void CopyFrom(ManualMixerTransition copyFrom) { }

	public virtual ManualMixerState CreateState() { }

}

