namespace Doozy.Runtime.UIManager.ScriptableObjects;

[CreateAssetMenu(menuName = "Doozy/Links/UITooltip Link", fileName = "UITooltip Link", order = -900)]
public class UITooltipLink : PrefabLink
{
	private const string PREFIX = "UITooltip - "; //Field offset: 0x0

	public UITooltipLink() { }

	public UITooltipLink(GameObject prefab, string prefabName = null) { }

	public virtual void Validate() { }

}

