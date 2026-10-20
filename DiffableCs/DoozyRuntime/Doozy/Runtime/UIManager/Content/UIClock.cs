namespace Doozy.Runtime.UIManager.Content;

public class UIClock : DateTimeComponent
{
	[SerializeField]
	private string TimeZoneId; //Field offset: 0x100
	private TimeZoneInfo m_TimeZoneInfo; //Field offset: 0x108

	public string timeZoneId
	{
		 get { } //Length: 8
		 set { } //Length: 330
	}

	public TimeZoneInfo timeZoneInfo
	{
		 get { } //Length: 8
		 set { } //Length: 269
	}

	public UIClock() { }

	public virtual void CancelTimer() { }

	public string get_timeZoneId() { }

	public TimeZoneInfo get_timeZoneInfo() { }

	public override DateTime GetDateTimeUtcNow() { }

	public int GetTimeZoneUtcOffset() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void PauseTimer() { }

	public virtual void ResetTimer() { }

	public virtual void ResumeTimer() { }

	public void set_timeZoneId(string value) { }

	public void set_timeZoneInfo(TimeZoneInfo value) { }

	protected virtual void SetEndTime() { }

	public void SetLocalTimeZone() { }

	protected virtual void SetStartTime() { }

	public void SetTimeZone(string zoneId) { }

	public void SetTimeZone(TimeZoneInfo zoneInfo) { }

	public void SetTimeZoneByUtcOffset(int utcOffset) { }

	public void SetUtcTimeZone() { }

	public virtual void StartTimer() { }

	public virtual void StopTimer() { }

	public void TimeZoneChanged() { }

	protected virtual void UpdateCurrentTime() { }

}

