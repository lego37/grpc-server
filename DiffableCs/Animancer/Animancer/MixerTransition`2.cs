namespace Animancer;

public abstract class MixerTransition : ManualMixerTransition<TMixer>, ICopyable<MixerTransition`2<TMixer, TParameter>>
{
	public const string ThresholdsField = "_Thresholds"; //Field offset: 0x0
	public const string DefaultParameterField = "_DefaultParameter"; //Field offset: 0x0
	[SerializeField]
	private TParameter[] _Thresholds; //Field offset: 0x0
	[SerializeField]
	private TParameter _DefaultParameter; //Field offset: 0x0

	public TParameter DefaultParameter
	{
		 get { } //Length: 5
	}

	public TParameter[] Thresholds
	{
		 get { } //Length: 5
	}

	protected MixerTransition`2() { }

	public override void CopyFrom(MixerTransition<TMixer, TParameter> copyFrom) { }

	public TParameter get_DefaultParameter() { }

	public TParameter[] get_Thresholds() { }

	public virtual void InitializeState() { }

}

