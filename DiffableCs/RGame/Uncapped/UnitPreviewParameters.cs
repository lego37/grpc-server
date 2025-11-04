namespace Uncapped;

public struct UnitPreviewParameters : IEquatable<UnitPreviewParameters>
{
	public IntKey<UnitType> UnitType; //Field offset: 0x0
	public IntKey<CosmeticItem> ArmyColors; //Field offset: 0x4
	public IntKey<CosmeticItem> CosmeticSkin; //Field offset: 0x8
	public IntKey<EventCollection>[] UnitCosmeticEvents; //Field offset: 0x10
	public bool ShouldPlayUnitVO; //Field offset: 0x18

	public virtual bool Equals(object obj) { }

	public override bool Equals(UnitPreviewParameters other) { }

	public bool Equals(UnitPreviewParameters other, bool ignoreArmyColors) { }

	public virtual int GetHashCode() { }

}

