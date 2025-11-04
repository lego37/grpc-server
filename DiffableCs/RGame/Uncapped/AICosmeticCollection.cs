namespace Uncapped;

[CreateAssetMenu(fileName = "AICosmeticCollection", menuName = "Scriptable Objects/AI Config/AI Cosmetic Collection", order = 1)]
public class AICosmeticCollection : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public RepeatedField<UInt32> repeat; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		internal void <AddToList>b__0(IntKey<CosmeticItem> key) { }

	}

	public IntKey<CosmeticItem>[] Banner; //Field offset: 0x18
	public IntKey<CosmeticItem>[] Portrait; //Field offset: 0x20
	public IntKey<CosmeticItem>[] CoreSkin; //Field offset: 0x28
	public IntKey<CosmeticItem>[] ArmyColor; //Field offset: 0x30
	public IntKey<CosmeticItem>[] ExpansionSkin; //Field offset: 0x38
	public IntKey<CosmeticItem>[] WorkerSkin; //Field offset: 0x40
	public IntKey<CosmeticItem>[] FatalitySkin; //Field offset: 0x48
	public IntKey<CosmeticItem>[] Spray; //Field offset: 0x50
	public IntKey<CosmeticItem>[] EmoteIntro; //Field offset: 0x58
	public IntKey<CosmeticItem>[] EmoteSurrenderOrLose; //Field offset: 0x60
	public IntKey<CosmeticItem>[] EmoteWin; //Field offset: 0x68
	public IntKey<CosmeticItem>[] EmoteWellPlayed; //Field offset: 0x70

	public AICosmeticCollection() { }

	private void AddToList(IntKey<CosmeticItem>[] keys, RepeatedField<UInt32> repeat) { }

	public AICosmeticCollection ToProto() { }

}

