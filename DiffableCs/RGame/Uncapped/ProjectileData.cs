namespace Uncapped;

public class ProjectileData
{
	[Tooltip("If this is set to an invalid type this data will be ignored.")]
	public IntKey<UnitType> ProjectileType; //Field offset: 0x10
	[Tooltip("Number of simultaneous projectiles fired with each attack cycle. Damage is divided as to not affect total damage output.")]
	public int SalvoCount; //Field offset: 0x14
	[Tooltip("How fast missile accelerates towards target.")]
	public float Acceleration; //Field offset: 0x18
	[Tooltip("At what speed the missiles flies out the tube.")]
	public float LaunchSpeed; //Field offset: 0x1C
	[Tooltip("Percentage (0.0 - 1.0 value) at which missile is able to perfectly fly towards a target. Lower percentages look more dynamic. Recommended value: 0.5")]
	public float HomeAbility; //Field offset: 0x20
	[Tooltip("Percentage (0.0 - 1.0 value) at which missile turns towards it's acceleration vector. Visual impact only.")]
	public float VisualRotationFactor; //Field offset: 0x24
	[Range(-1, 1)]
	[Tooltip("A value of 1 makes the missile get ahead (intercept) moving targets, a value of -1 makes the missile lag behind or catch up to moving targets. A value of 0 makes the missile always flight straight to target.")]
	public float LeadLagFactor; //Field offset: 0x28
	[Tooltip("Time in seconds that the projectile will behave like a simple ballistic projectile after being launched")]
	public float IgnitionTimer; //Field offset: 0x2C
	[Tooltip("Acceleration in meters (pressumably) per second that will affect the projectile downwards while behaving as a ballistic projectile before ignition kicks in")]
	public float Gravity; //Field offset: 0x30
	[Tooltip("Presentation label attached to the projectile before ignition kicks in.")]
	public IntKey<PresentationLabel> PreIgnitionLabel; //Field offset: 0x34

	public ProjectileData() { }

	public void FromProto(ProjectileConfig proto) { }

	public ProjectileConfig ToProto() { }

	public bool VisibleExtraFields() { }

	public bool VisibleGravityFields() { }

}

