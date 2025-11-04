namespace Doozy.Runtime.Signals;

public struct ProviderId : IEquatable<ProviderId>
{
	public ProviderType Type; //Field offset: 0x0
	public string Category; //Field offset: 0x8
	public string Name; //Field offset: 0x10

	public ProviderId(ProviderType providerType, string providerCategory, string providerName) { }

	public override bool Equals(ProviderId other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(ProviderId a, ProviderId b) { }

	public static bool op_Inequality(ProviderId a, ProviderId b) { }

	public virtual string ToString() { }

}

