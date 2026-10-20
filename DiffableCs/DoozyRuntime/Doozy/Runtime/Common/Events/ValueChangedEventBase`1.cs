namespace Doozy.Runtime.Common.Events;

public abstract class ValueChangedEventBase : IValueChangedEvent<T>
{
	[CompilerGenerated]
	private readonly T <previousValue>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly T <newValue>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly bool <animateChange>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <used>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly float <timestamp>k__BackingField; //Field offset: 0x0

	public override bool animateChange
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override T newValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override T previousValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override float timestamp
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public override bool used
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected ValueChangedEventBase`1(T previousValue, T newValue, bool animateChange) { }

	[CompilerGenerated]
	public override bool get_animateChange() { }

	[CompilerGenerated]
	public override T get_newValue() { }

	[CompilerGenerated]
	public override T get_previousValue() { }

	[CompilerGenerated]
	public override float get_timestamp() { }

	[CompilerGenerated]
	public override bool get_used() { }

	[CompilerGenerated]
	public override void set_used(bool value) { }

}

