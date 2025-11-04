namespace MagicaCloth2;

[AddComponentMenu("MagicaCloth2/MagicaCapsuleCollider")]
[HelpURL("https://magicasoft.jp/en/mc2_capsulecollidercomponent/")]
public class MagicaCapsuleCollider : ColliderComponent
{
	internal enum Direction
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	public Direction direction; //Field offset: 0x40
	public bool radiusSeparation; //Field offset: 0x44
	public bool alignedOnCenter; //Field offset: 0x45

	public MagicaCapsuleCollider() { }

	public virtual void DataValidate() { }

	public virtual ColliderType GetColliderType() { }

	public Vector3 GetLocalDir() { }

	public Vector3 GetLocalUp() { }

	public virtual Vector3 GetSize() { }

	public void SetSize(float startRadius, float endRadius, float length) { }

}

