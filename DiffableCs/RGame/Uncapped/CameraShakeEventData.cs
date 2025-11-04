namespace Uncapped;

[DisplayName("Shake Camera")]
public class CameraShakeEventData : UnitEventData
{
	[Range(0, 10)]
	[Tooltip("How long the object should shake for")]
	public float ShakeDuration; //Field offset: 0x18
	[Range(0, 3)]
	[Tooltip("Amplitude of the shake. A larger value shakes the camera harder")]
	public float ShakeAmount; //Field offset: 0x1C
	[Range(0, 1)]
	[Tooltip("Decreases the shake amount over time")]
	public float DecreaseFactor; //Field offset: 0x20

	public CameraShakeEventData() { }

	public virtual void Trigger(EventContext eventContext) { }

}

