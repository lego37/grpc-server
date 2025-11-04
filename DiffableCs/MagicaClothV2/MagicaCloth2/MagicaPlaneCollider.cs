namespace MagicaCloth2;

[AddComponentMenu("MagicaCloth2/MagicaPlaneCollider")]
[HelpURL("https://magicasoft.jp/en/mc2_planecollidercomponent/")]
public class MagicaPlaneCollider : ColliderComponent
{

	public MagicaPlaneCollider() { }

	public virtual void DataValidate() { }

	public virtual ColliderType GetColliderType() { }

}

