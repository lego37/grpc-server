namespace Doozy.Runtime.Signals;

public struct ProviderAttributes
{
	[CompilerGenerated]
	private readonly ProviderId <id>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Type <typeOfProvider>k__BackingField; //Field offset: 0x18

	public ProviderId id
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 20
	}

	public Type typeOfProvider
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
	}

	public ProviderAttributes(ProviderId id, Type typeOfProvider) { }

	public ProviderAttributes(ProviderType providerType, string providerCategory, string providerName, Type typeOfProvider) { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProviderId get_id() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Type get_typeOfProvider() { }

	public virtual string ToString() { }

}

