namespace Uncapped;

[CreateAssetMenu(fileName = "MenuUIAnnouncer", menuName = "Scriptable Objects/Sound/Announcers/MenuUIAnnouncer", order = 1)]
public class MenuUIAnnouncer : Announcer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<MenuUIStateAudioPair, UI> <>9__1_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal UI <GetUniqueMenuSignalNames>b__1_0(MenuUIStateAudioPair pair) { }

	}

	public MenuUIStateAudioPair[] MenuStateAudioPairs; //Field offset: 0x18

	public MenuUIAnnouncer() { }

	public IEnumerable<UI> GetUniqueMenuSignalNames() { }

}

