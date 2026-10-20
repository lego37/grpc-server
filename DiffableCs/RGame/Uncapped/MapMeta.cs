namespace Uncapped;

[CreateAssetMenu(fileName = "GameScene", menuName = "Scene Data/MapMeta")]
public class MapMeta : ScriptableObject
{
	public GameMode GameMode; //Field offset: 0x18
	[Tooltip("minimum FOW cells per meter (table size is FOWMinCellsPerMeter*mapSize in meters, rounded up to next power of 2)")]
	public int FOWMinCellsPerMeter; //Field offset: 0x1C
	[Tooltip("max FOW table size")]
	public int FOWMaxSize; //Field offset: 0x20
	[Tooltip("Padding past collider for FOW to render")]
	public int FOWPadding; //Field offset: 0x24
	[Tooltip("Minimap Background Image")]
	public Texture2D MinimapBGImage; //Field offset: 0x28
	[Tooltip("Minimap Map Image")]
	public Texture2D MinimapImage; //Field offset: 0x30
	[Tooltip("Minimap overlay image for fog of war texture")]
	public Texture2D MinimapFogMask; //Field offset: 0x38
	[Tooltip("Minimap overlay image for cursor hover")]
	public Texture2D MinimapHoverOverlay; //Field offset: 0x40
	public float CellSize; //Field offset: 0x48
	public Texture2D PathfindTexture; //Field offset: 0x50
	public Vector2 EdgeAirSpace; //Field offset: 0x58
	[SerializeField]
	[Tooltip("Auto populate on Saving Scene")]
	private string _mapDataFileName; //Field offset: 0x60
	public InitialSceneSetup InitialState; //Field offset: 0x68
	private Byte[] _cellData; //Field offset: 0x70
	public List<ArmySetup> ArmiesSetup; //Field offset: 0x78
	[SerializeField]
	[Tooltip("Perspective should be flipped when local alliance id is one of these values")]
	private AllianceSetupId[] _flippedPerspectiveAlliances; //Field offset: 0x80

	public ReadOnlySpan<Byte> CellData
	{
		 get { } //Length: 150
	}

	public AllianceSetupId[] FlippedPerspectiveAlliances
	{
		 get { } //Length: 8
	}

	public float MapHeight
	{
		 get { } //Length: 313
	}

	public string MapSaveName
	{
		 get { } //Length: 5
	}

	public float MapWidth
	{
		 get { } //Length: 313
	}

	public MapMeta() { }

	protected ArmySetup AddArmySetup() { }

	public void BuildGameData(GameData gameData, GameDataConverter gameModeConverter) { }

	public uint ComputeCheckSum() { }

	public ReadOnlySpan<Byte> get_CellData() { }

	public AllianceSetupId[] get_FlippedPerspectiveAlliances() { }

	public float get_MapHeight() { }

	public string get_MapSaveName() { }

	public float get_MapWidth() { }

	public int GetAllianceCount() { }

	public List<List`1<UInt32>> GetAllianceData() { }

	public void LoadMapData() { }

	[ExecuteInEditMode]
	protected void OnValidate() { }

	private static Byte[] ToBytes(ref T obj) { }

}

