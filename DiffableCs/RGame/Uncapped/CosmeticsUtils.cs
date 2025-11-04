namespace Uncapped;

[Extension]
public static class CosmeticsUtils
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public IntKey<Entitlement> key; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal bool <GetOrAddEntitlement>b__0(Entitlement x) { }

	}


	public static void AddCosmeticItemEntitlement(CosmeticItem cosmeticItem, ref List<Entitlement>& entitlements) { }

	[Extension]
	public static void AddCosmeticsEntitlements(Cosmetics cosmetics, ref List<Entitlement>& entitlements, bool allowUnownedCosmetics = false) { }

	[Extension]
	public static void AddCosmeticsEntitlementsBuildTime(Cosmetics cosmetics, ref List<Entitlement>& entitlements) { }

	public static IntKey<CosmeticSlot> GetCosmeticSlot(CosmeticDefinition cosmeticDef) { }

	public static Entitlement GetOrAddEntitlement(IntKey<Entitlement> key, ref List<Entitlement>& entitlements) { }

	public static Cosmetics LoadFromFlatBuffer(IntKey<CosmeticItem>[] cosmeticItemKeys) { }

	public static void LoadFromProto(CosmeticLoadout cosmeticLoadout, Cosmetics cosmetics, ClientGlobalConfigDefinition clientGlobalConfigDefinition) { }

	[Extension]
	public static CosmeticLoadout ToProto(Cosmetics cosmetics, ClientGlobalConfigDefinition clientGlobalConfigDefinition) { }

	[Extension]
	public static CosmeticLoadout ToProto(CosmeticChangedEvent changedEvent, ClientGlobalConfigDefinition clientGlobalConfigDefinition) { }

}

