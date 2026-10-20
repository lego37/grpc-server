namespace Doozy.Runtime.UIManager.ScriptableObjects;

public class UITooltipDatabase : PrefabLinkDatabase<UITooltipDatabase, UITooltipLink>
{

	public virtual string databaseName
	{
		 get { } //Length: 49
	}

	public virtual string defaultLinkName
	{
		 get { } //Length: 49
	}

	public UITooltipDatabase() { }

	[RestoreData("UITooltipDatabase")]
	public static UITooltipDatabase Get() { }

	public virtual string get_databaseName() { }

	public virtual string get_defaultLinkName() { }

	[RefreshData("UITooltipDatabase")]
	public static void RefreshData() { }

}

