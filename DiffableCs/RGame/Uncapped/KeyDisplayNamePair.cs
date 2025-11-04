namespace Uncapped;

public struct KeyDisplayNamePair
{
	internal enum KeyTextOverrideType
	{
		DirectText = 0,
		LocalizedText = 1,
		NoOverride = 2,
	}

	private const string LocTable = "InGame"; //Field offset: 0x0
	private const string LocTableKeyPrefix = "Input_KeyName_"; //Field offset: 0x0
	public string ControlKeyName; //Field offset: 0x0
	public KeyTextOverrideType OverrideType; //Field offset: 0x8
	[FormerlySerializedAs("DisplayName")]
	public string DirectTextOverride; //Field offset: 0x10
	private LocalizedString _localizedTextOverride; //Field offset: 0x18

	public LocalizedString LocalizedTextOverride
	{
		 get { } //Length: 423
	}

	public LocalizedString get_LocalizedTextOverride() { }

	public string GetOverrideDisplayNameText() { }

	[IsReadOnly]
	private bool HideLocalizedOverrideText() { }

	[IsReadOnly]
	private bool HideTextNameOverride() { }

	private void OnKeyPathChanged() { }

}

