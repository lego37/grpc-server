namespace Doozy.Runtime.UIManager.ScriptableObjects;

[CreateAssetMenu(menuName = "Doozy/Links/UIPopup Link", fileName = "UIPopup Link", order = -900)]
public class UIPopupLink : PrefabLink
{
	private const string PREFIX = "UIPopup - "; //Field offset: 0x0

	public UIPopupLink() { }

	public UIPopupLink(GameObject prefab, string prefabName = null) { }

	public virtual void Validate() { }

}

