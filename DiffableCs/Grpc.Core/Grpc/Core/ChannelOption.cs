namespace Grpc.Core;

public sealed class ChannelOption : IEquatable<ChannelOption>
{
	internal enum OptionType
	{
		Integer = 0,
		String = 1,
	}

	private readonly OptionType type; //Field offset: 0x10
	private readonly string name; //Field offset: 0x18
	private readonly int intValue; //Field offset: 0x20
	private readonly string stringValue; //Field offset: 0x28

	public int IntValue
	{
		 get { } //Length: 84
	}

	public string Name
	{
		 get { } //Length: 5
	}

	public string StringValue
	{
		 get { } //Length: 85
	}

	public OptionType Type
	{
		 get { } //Length: 112
	}

	public ChannelOption(string name, string stringValue) { }

	public ChannelOption(string name, int intValue) { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(ChannelOption other) { }

	public int get_IntValue() { }

	public string get_Name() { }

	public string get_StringValue() { }

	public OptionType get_Type() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(ChannelOption option1, ChannelOption option2) { }

	public static bool op_Inequality(ChannelOption option1, ChannelOption option2) { }

}

