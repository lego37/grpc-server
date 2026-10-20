namespace Uncapped;

public class ButtonActivationInfo
{
	[CompilerGenerated]
	private ButtonActivationType <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Count>k__BackingField; //Field offset: 0x14

	public int Count
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public static ButtonActivationInfo DefaultActivation
	{
		 get { } //Length: 68
	}

	public static ButtonActivationInfo HotkeyActivation
	{
		 get { } //Length: 68
	}

	public bool IsFromHotKey
	{
		 get { } //Length: 7
	}

	public bool IsHeld
	{
		 get { } //Length: 8
	}

	public ButtonActivationType Type
	{
		[CompilerGenerated]
		 get { } //Length: 112
		[CompilerGenerated]
		 set { } //Length: 876
	}

	public ButtonActivationInfo(ButtonActivationType type, int count = 1) { }

	[CompilerGenerated]
	public int get_Count() { }

	public static ButtonActivationInfo get_DefaultActivation() { }

	public static ButtonActivationInfo get_HotkeyActivation() { }

	public bool get_IsFromHotKey() { }

	public bool get_IsHeld() { }

	[CompilerGenerated]
	public ButtonActivationType get_Type() { }

	[CompilerGenerated]
	public void set_Count(int value) { }

	[CompilerGenerated]
	public void set_Type(ButtonActivationType value) { }

}

