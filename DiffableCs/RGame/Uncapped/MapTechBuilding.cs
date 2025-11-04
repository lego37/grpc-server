namespace Uncapped;

public class MapTechBuilding : MapEventOwner, IMapLocalAlliancePerspective
{
	[SerializeField]
	private AllianceSetupId _alliancePosition; //Field offset: 0x38
	[SerializeField]
	private TechBuilding _techBuilding; //Field offset: 0x3C
	[SerializeReference]
	private IUnitEventData _idleNoneEvent; //Field offset: 0x40
	[SerializeReference]
	private IUnitEventData _researchingBasicEvent; //Field offset: 0x48
	[SerializeReference]
	private IUnitEventData _idleBasicEvent; //Field offset: 0x50
	[SerializeReference]
	private IUnitEventData _researchingAdvancedEvent; //Field offset: 0x58
	[SerializeReference]
	private IUnitEventData _idleAdvancedEvent; //Field offset: 0x60
	[SerializeField]
	private IntKey<MaterialPropertyName>[] _basicProgressMaterialProperties; //Field offset: 0x68
	[SerializeField]
	private IntKey<MaterialPropertyName>[] _advancedProgressMaterialProperties; //Field offset: 0x70
	[SerializeField]
	private Renderer[] _researchingProgressRenderers; //Field offset: 0x78
	[SerializeField]
	[Tooltip("Specify a specific transform you would like tech pings to display at - if unspecified will use the transform this script attached to")]
	private Transform _overridePingLocation; //Field offset: 0x80
	private Nullable<TechInfo> _previousTechInfo; //Field offset: 0x88

	public Vector3 PingPosition
	{
		 get { } //Length: 484
	}

	public TechBuilding TechBuilding
	{
		 get { } //Length: 4
	}

	private override AllianceSetupId Uncapped.IMapLocalAlliancePerspective.AlliancePosition
	{
		private get { } //Length: 4
	}

	public MapTechBuilding() { }

	public Vector3 get_PingPosition() { }

	public TechBuilding get_TechBuilding() { }

	private IUnitEventData GetEventData(TechTier techTier, bool isResearching) { }

	private IntKey<MaterialPropertyName>[] GetResearchProgressProperties(TechTier techTier) { }

	public virtual void Init() { }

	private void InternalUpdateTechInfo(TechTier techTier, bool currentlyResearching, float currentProgress) { }

	private bool IsResearchStartingInFTUEMode(bool currentlyResearching) { }

	public void ResetPreviousTechInfo() { }

	private override AllianceSetupId Uncapped.IMapLocalAlliancePerspective.get_AlliancePosition() { }

	private void UpdateResearchProgress(IntKey<MaterialPropertyName>[] properties, float progress) { }

	public void UpdateTechInfo(TechInfo techInfo) { }

}

