namespace Uncapped;

public class AlertContext
{
	public AlertType Type; //Field offset: 0x10
	public AlertPriority Priority; //Field offset: 0x14
	public AudioChannelType AudioChannelType; //Field offset: 0x18
	public Vector3 Position; //Field offset: 0x1C
	public float FireTime; //Field offset: 0x28
	public float Radius; //Field offset: 0x2C
	public float RadiusCooldown; //Field offset: 0x30
	public float Age; //Field offset: 0x34
	public bool ShouldCreateMinimapPing; //Field offset: 0x38
	public bool ShouldCreateOnScreenPing; //Field offset: 0x39
	public bool ShouldAlertInScreen; //Field offset: 0x3A

	public AlertContext() { }

	public static AlertContext Create(AlertEvent alertEvent, Vector3 position) { }

}

