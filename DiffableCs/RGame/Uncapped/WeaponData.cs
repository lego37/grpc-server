namespace Uncapped;

public class WeaponData
{
	public LabelFilter TargetFilter; //Field offset: 0x10
	public bool FilterByRange; //Field offset: 0x18
	[Range(0, 50)]
	public float TargetMaxRange; //Field offset: 0x1C
	public IntKey<PresentationLabel> PresentationLabel; //Field offset: 0x20
	public ProjectileData Projectile; //Field offset: 0x28

	public WeaponData() { }

	public void FromProto(WeaponConfig proto) { }

	public WeaponConfig ToProto() { }

}

