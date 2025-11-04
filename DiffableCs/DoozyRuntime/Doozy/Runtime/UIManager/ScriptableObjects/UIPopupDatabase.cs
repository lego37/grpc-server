namespace Doozy.Runtime.UIManager.ScriptableObjects;

public class UIPopupDatabase : PrefabLinkDatabase<UIPopupDatabase, UIPopupLink>
{

	public virtual string databaseName
	{
		 get { } //Length: 49
	}

	public virtual string defaultLinkName
	{
		 get { } //Length: 49
	}

	public UIPopupDatabase() { }

	public virtual string get_databaseName() { }

	public virtual string get_defaultLinkName() { }

	[RefreshData("UIPopupDatabase")]
	public static void RefreshData() { }

	[RestoreData("UIPopupDatabase")]
	public static UIPopupDatabase RestoreData() { }

}

