namespace Uncapped.UI;

[CreateAssetMenu(fileName = "MockDataProvider", menuName = "Scriptable Objects/MockData/MockDataProvider", order = 1)]
public class MockDataProvider : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	private MockPlayerProfile <MockPlayerProfile>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private MockShopData <MockShopData>k__BackingField; //Field offset: 0x20

	public private MockPlayerProfile MockPlayerProfile
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private MockShopData MockShopData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public MockDataProvider() { }

	[CompilerGenerated]
	public MockPlayerProfile get_MockPlayerProfile() { }

	[CompilerGenerated]
	public MockShopData get_MockShopData() { }

	[CompilerGenerated]
	private void set_MockPlayerProfile(MockPlayerProfile value) { }

	[CompilerGenerated]
	private void set_MockShopData(MockShopData value) { }

}

