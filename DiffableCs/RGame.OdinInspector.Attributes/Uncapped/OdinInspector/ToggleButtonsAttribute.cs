namespace Uncapped.OdinInspector;

[AttributeUsage(384)]
[Conditional("UNITY_EDITOR")]
public sealed class ToggleButtonsAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <TrueText>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <FalseText>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <TrueTooltip>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <FalseTooltip>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <TrueIcon>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly string <FalseIcon>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <TrueColor>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly string <FalseColor>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly float <SizeCompensation>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly bool <AlwaysDrawAsActive>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private readonly bool <SingleButton>k__BackingField; //Field offset: 0x55

	public bool AlwaysDrawAsActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string FalseColor
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string FalseIcon
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string FalseText
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string FalseTooltip
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool SingleButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float SizeCompensation
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public string TrueColor
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string TrueIcon
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string TrueText
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string TrueTooltip
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ToggleButtonsAttribute(string trueText = "Yes", string falseText = "No", bool singleButton = false, float sizeCompensation = 1, string trueTooltip = "", string falseTooltip = "", string trueColor = "", string falseColor = "", string trueIcon = "", string falseIcon = "", bool alwaysDrawAsActive = false) { }

	[CompilerGenerated]
	public bool get_AlwaysDrawAsActive() { }

	[CompilerGenerated]
	public string get_FalseColor() { }

	[CompilerGenerated]
	public string get_FalseIcon() { }

	[CompilerGenerated]
	public string get_FalseText() { }

	[CompilerGenerated]
	public string get_FalseTooltip() { }

	[CompilerGenerated]
	public bool get_SingleButton() { }

	[CompilerGenerated]
	public float get_SizeCompensation() { }

	[CompilerGenerated]
	public string get_TrueColor() { }

	[CompilerGenerated]
	public string get_TrueIcon() { }

	[CompilerGenerated]
	public string get_TrueText() { }

	[CompilerGenerated]
	public string get_TrueTooltip() { }

}

