namespace Uncapped;

public class AlertEvent : IntegerElement<AlertEvent, AlertEventTable>
{
	public string Name; //Field offset: 0x18
	public IntKey<AlertEventRequirementElement>[] EventRequirement; //Field offset: 0x20
	[SerializeReference]
	public Condition[] Conditions; //Field offset: 0x28
	public AlertPriority AlertPriority; //Field offset: 0x30
	public float AlertRadius; //Field offset: 0x34
	public float AlertRadiusCooldown; //Field offset: 0x38
	public AudioChannelType AudioChannel; //Field offset: 0x3C
	public AlertType AlertType; //Field offset: 0x40
	public float AlertAge; //Field offset: 0x44
	public bool ShouldCreateMinimapPing; //Field offset: 0x48
	public bool ShouldCreateOnScreenPing; //Field offset: 0x49
	public bool ShouldAlertOnScreen; //Field offset: 0x4A

	public AlertEvent() { }

	public virtual string GetName() { }

	private bool IsQueuePlay() { }

	private bool ValidAlertAge() { }

	private bool ValidAlertRadius() { }

	private bool ValidAlertRadiusCooldown() { }

	private bool ValidAudioChannelType() { }

}

