namespace Uncapped;

public interface IEntitlementEnforced : IIntegerElement, IComparable
{

	public IntKey<Entitlement> GetEntitlement() { }

}

