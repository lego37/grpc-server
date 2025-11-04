namespace Animancer;

public class ControllerTransition : ControllerTransition<ControllerState>, ITransition, ITransition<ControllerState>, ITransition, IHasKey, IPolymorphic, ICopyable<ControllerTransition>
{

	public ControllerTransition() { }

	public ControllerTransition(RuntimeAnimatorController controller) { }

	public override void CopyFrom(ControllerTransition copyFrom) { }

	public virtual ControllerState CreateState() { }

	public static ControllerTransition op_Implicit(RuntimeAnimatorController controller) { }

}

