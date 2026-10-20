namespace Uncapped;

public struct UnitLabelType : ICachedLabelType
{
	private const uint Value = 1; //Field offset: 0x0

	private override uint Uncapped.ICachedLabelType.TypeValue
	{
		private get { } //Length: 6
	}

	private override uint Uncapped.ICachedLabelType.get_TypeValue() { }

}

