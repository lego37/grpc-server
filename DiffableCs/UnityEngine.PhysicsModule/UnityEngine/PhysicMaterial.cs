namespace UnityEngine;

[NativeHeader("Modules/Physics/PhysicMaterial.h")]
public class PhysicMaterial : object
{

	public PhysicMaterialCombine bounceCombine
	{
		 get { } //Length: 78
		 set { } //Length: 91
	}

	public float bounciness
	{
		 get { } //Length: 78
		 set { } //Length: 94
	}

	[Obsolete("Use PhysicMaterial.bounciness instead (UnityUpgradable) -> bounciness")]
	public float bouncyness
	{
		 get { } //Length: 78
		 set { } //Length: 94
	}

	public float dynamicFriction
	{
		 get { } //Length: 78
		 set { } //Length: 94
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("Anisotropic friction is no longer supported since Unity 5.0.", True)]
	public float dynamicFriction2
	{
		 get { } //Length: 6
		 set { } //Length: 3
	}

	public PhysicMaterialCombine frictionCombine
	{
		 get { } //Length: 78
		 set { } //Length: 91
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("Anisotropic friction is no longer supported since Unity 5.0.", True)]
	public Vector3 frictionDirection
	{
		 get { } //Length: 86
		 set { } //Length: 3
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("Anisotropic friction is no longer supported since Unity 5.0.", True)]
	public Vector3 frictionDirection2
	{
		 get { } //Length: 86
		 set { } //Length: 3
	}

	public float staticFriction
	{
		 get { } //Length: 78
		 set { } //Length: 94
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("Anisotropic friction is no longer supported since Unity 5.0.", True)]
	public float staticFriction2
	{
		 get { } //Length: 6
		 set { } //Length: 3
	}

	public PhysicMaterial() { }

	public PhysicMaterial(string name) { }

	public PhysicMaterialCombine get_bounceCombine() { }

	public float get_bounciness() { }

	public float get_bouncyness() { }

	public float get_dynamicFriction() { }

	public float get_dynamicFriction2() { }

	public PhysicMaterialCombine get_frictionCombine() { }

	public Vector3 get_frictionDirection() { }

	public Vector3 get_frictionDirection2() { }

	public float get_staticFriction() { }

	public float get_staticFriction2() { }

	private static void Internal_CreateDynamicsMaterial(PhysicMaterial mat, string name) { }

	public void set_bounceCombine(PhysicMaterialCombine value) { }

	public void set_bounciness(float value) { }

	public void set_bouncyness(float value) { }

	public void set_dynamicFriction(float value) { }

	public void set_dynamicFriction2(float value) { }

	public void set_frictionCombine(PhysicMaterialCombine value) { }

	public void set_frictionDirection(Vector3 value) { }

	public void set_frictionDirection2(Vector3 value) { }

	public void set_staticFriction(float value) { }

	public void set_staticFriction2(float value) { }

}

