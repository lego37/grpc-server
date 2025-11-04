namespace Uncapped.Systems;

public class EmoteSystem : IGameplaySystem
{
	private class ArmyEmoteState : IDisposable
	{
		[CompilerGenerated]
		private List<CosmeticItem> <Emotes>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private CosmeticEmoteAssetReference <LastEmoteAsset>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private int <LastEmoteStartFrame>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private int <LastEmoteEndFrame>k__BackingField; //Field offset: 0x24

		public private List<CosmeticItem> Emotes
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 82
		}

		public private CosmeticEmoteAssetReference LastEmoteAsset
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 82
		}

		public private int LastEmoteEndFrame
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public private int LastEmoteStartFrame
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public ArmyEmoteState(IEnumerable<CosmeticItem> emotes) { }

		public void ClearLastEmotePerformed() { }

		public override void Dispose() { }

		[CompilerGenerated]
		public List<CosmeticItem> get_Emotes() { }

		[CompilerGenerated]
		public CosmeticEmoteAssetReference get_LastEmoteAsset() { }

		[CompilerGenerated]
		public int get_LastEmoteEndFrame() { }

		[CompilerGenerated]
		public int get_LastEmoteStartFrame() { }

		[CompilerGenerated]
		private void set_Emotes(List<CosmeticItem> value) { }

		[CompilerGenerated]
		private void set_LastEmoteAsset(CosmeticEmoteAssetReference value) { }

		[CompilerGenerated]
		private void set_LastEmoteEndFrame(int value) { }

		[CompilerGenerated]
		private void set_LastEmoteStartFrame(int value) { }

		public bool TryGetEmote(uint index, out CosmeticItem emote) { }

		public void UpdateLastEmotePerformed(CosmeticEmoteAssetReference asset, int frame, int gameFps) { }

	}

	private ClientGlobalConfigDefinition _clientConfig; //Field offset: 0x10
	private Simulation _simulation; //Field offset: 0x18
	private GameServerIntegration _gameServer; //Field offset: 0x20
	private UIEmoteDisplay _emoteDisplay; //Field offset: 0x28
	private ArmyEmoteState[] _armyEmoteStates; //Field offset: 0x30

	public EmoteSystem(IGameDependenciesProvider deps) { }

	public CosmeticItem GetArmyEmote(uint armyId, uint emoteIndex) { }

	private void HideEmote(uint armyId, ArmyEmoteState state, bool instant) { }

	private void OnFrameUpdated(object sender, FrameUpdatedEventArgs e) { }

	private void OnGameCreated(object sender, GameCreatedEventArgs arg) { }

	private void OnPlayerJoined(SimPlayer player) { }

	private void RegisterEmote(RegisterEmoteSignal reg) { }

	private void TriggerEmote(EmoteSignal trigger) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

	private void UnregisterEmote(UnregisterEmoteSignal unreg) { }

}

