namespace MagicaCloth2;

[AddComponentMenu("MagicaCloth2/MagicaSphereCollider")]
[HelpURL("https://magicasoft.jp/en/mc2_spherecollidercomponent/")]
public class MagicaSphereCollider : ColliderComponent
{

	public MagicaSphereCollider() { }

	public virtual void DataValidate() { }

	public virtual ColliderType GetColliderType() { }

	public void SetSize(float radius) { }

}

