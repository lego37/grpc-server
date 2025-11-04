namespace Febucci.UI.Effects;

public class EmissionCurve
{
	public int cycles; //Field offset: 0x10
	public float duration; //Field offset: 0x14
	[SerializeField]
	public AnimationCurve weightOverTime; //Field offset: 0x18

	public EmissionCurve() { }

	public EmissionCurve(Keyframe[] keyframes) { }

	public float Evaluate(float timePassed) { }

	public float GetMaxDuration() { }

}

