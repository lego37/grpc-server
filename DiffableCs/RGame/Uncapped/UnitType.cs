namespace Uncapped;

public class UnitType : IntegerElement<UnitType, UnitTable>, IEntitlementEnforced, IIntegerElement, IComparable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal int <.cctor>b__11_0(IntKey<UnitType> a, IntKey<UnitType> b) { }

	}

	public static Comparison<IntKey`1<UnitType>> UnitDisplayOrderComparison; //Field offset: 0x0
	[SerializeField]
	private string _name; //Field offset: 0x18
	[SerializeField]
	private UnitDefinition _unitDefinition; //Field offset: 0x20

	public string Name
	{
		 get { } //Length: 5
	}

	public UnitDefinition UnitDefinition
	{
		 get { } //Length: 5
	}

	private static UnitType() { }

	public UnitType(string name, UnitDefinition definition) { }

	[CompilerGenerated]
	internal static int <.cctor>g__GetDisplayOrder|11_1(IntKey<UnitType> unitKey) { }

	private bool EnsureNameDoesNotContainWhiteSpace() { }

	public string get_Name() { }

	public UnitDefinition get_UnitDefinition() { }

	public virtual string GetName() { }

	private override IntKey<Entitlement> Uncapped.IEntitlementEnforced.GetEntitlement() { }

}

