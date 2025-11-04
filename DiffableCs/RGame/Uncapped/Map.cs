namespace Uncapped;

public class Map : MonoBehaviour
{
	internal enum Perspective
	{
		Normal = 0,
		Flipped = 1,
	}

	public AssetReference MetaDataAsset; //Field offset: 0x20
	private MapMeta _runTimeMetaData; //Field offset: 0x28
	[SerializeField]
	private GameObject _lightingRigPrefab; //Field offset: 0x30
	[CompilerGenerated]
	private GameObject <LightingRig>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Volume <ReplayDistortionVolume>k__BackingField; //Field offset: 0x40
	private float _mapWidth; //Field offset: 0x48
	private float _mapDepth; //Field offset: 0x4C
	private Perspective[] _perspectiveByAlliance; //Field offset: 0x50
	public List<List`1<UInt32>> AllianceArmies; //Field offset: 0x58
	public GameObject AmbientSFXCollection; //Field offset: 0x60
	public Volume PostProcessingVolume; //Field offset: 0x68
	public VolumetricFogOfWar FogOfWarVolume; //Field offset: 0x70
	public Transform FtueFocusPosition; //Field offset: 0x78
	[CompilerGenerated]
	private MapTechBuilding[] <TechBuildings>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private MapBaseFund[] <BaseFunds>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private MapArmyColors[] <MapArmyColors>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private MapExpansionActivation[] <ExpansionActivations>k__BackingField; //Field offset: 0x98

	public private MapBaseFund[] BaseFunds
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private MapExpansionActivation[] ExpansionActivations
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private GameObject LightingRig
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private MapArmyColors[] MapArmyColors
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public float MapDepth
	{
		 get { } //Length: 6
	}

	public float MapWidth
	{
		 get { } //Length: 6
	}

	public MapMeta MetaData
	{
		 get { } //Length: 5
	}

	public private Volume ReplayDistortionVolume
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private MapTechBuilding[] TechBuildings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public Map() { }

	public uint FlipAllianceId(uint allianceId) { }

	public uint FlipArmyId(uint armyId) { }

	public MapInfo GenerateFogOfWarMapInfo() { }

	[CompilerGenerated]
	public MapBaseFund[] get_BaseFunds() { }

	[CompilerGenerated]
	public MapExpansionActivation[] get_ExpansionActivations() { }

	[CompilerGenerated]
	public GameObject get_LightingRig() { }

	[CompilerGenerated]
	public MapArmyColors[] get_MapArmyColors() { }

	public float get_MapDepth() { }

	public float get_MapWidth() { }

	public MapMeta get_MetaData() { }

	[CompilerGenerated]
	public Volume get_ReplayDistortionVolume() { }

	[CompilerGenerated]
	public MapTechBuilding[] get_TechBuildings() { }

	public Perspective GetAlliancePerspective(uint allianceId) { }

	public int GetLowestArmyCountPerAlliance() { }

	public void Init(MapMeta loadedMeta) { }

	protected void OnDrawGizmos() { }

	[CompilerGenerated]
	private void set_BaseFunds(MapBaseFund[] value) { }

	[CompilerGenerated]
	private void set_ExpansionActivations(MapExpansionActivation[] value) { }

	[CompilerGenerated]
	private void set_LightingRig(GameObject value) { }

	[CompilerGenerated]
	private void set_MapArmyColors(MapArmyColors[] value) { }

	[CompilerGenerated]
	private void set_ReplayDistortionVolume(Volume value) { }

	[CompilerGenerated]
	private void set_TechBuildings(MapTechBuilding[] value) { }

}

