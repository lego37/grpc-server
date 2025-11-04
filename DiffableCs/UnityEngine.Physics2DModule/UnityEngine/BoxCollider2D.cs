namespace UnityEngine;

[NativeHeader("Modules/Physics2D/Public/BoxCollider2D.h")]
public sealed class BoxCollider2D : Collider2D
{

	public bool autoTiling
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("BoxCollider2D.center has been deprecated. Use BoxCollider2D.offset instead (UnityUpgradable) -> offset", True)]
	public Vector2 center
	{
		 get { } //Length: 73
		 set { } //Length: 3
	}

	public float edgeRadius
	{
		 get { } //Length: 78
		 set { } //Length: 94
	}

	public Vector2 size
	{
		 get { } //Length: 97
		 set { } //Length: 88
	}

	public BoxCollider2D() { }

	public bool get_autoTiling() { }

	public Vector2 get_center() { }

	public float get_edgeRadius() { }

	public Vector2 get_size() { }

	private void get_size_Injected(out Vector2 ret) { }

	public void set_autoTiling(bool value) { }

	public void set_center(Vector2 value) { }

	public void set_edgeRadius(float value) { }

	public void set_size(Vector2 value) { }

	private void set_size_Injected(ref Vector2 value) { }

}

