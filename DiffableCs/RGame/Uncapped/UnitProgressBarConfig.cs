namespace Uncapped;

public class UnitProgressBarConfig
{
	private const float DefaultUnitProgressBarHeight = 0,225; //Field offset: 0x0
	[SerializeField]
	[Tooltip("If unchecked it will use the unitdefinition radius * 2 as the width, and DefaultUnitProgressBarHeight constant as the height")]
	private bool _overrideProgressBarSize; //Field offset: 0x10
	[SerializeField]
	private float _progressBarWidth; //Field offset: 0x14
	[SerializeField]
	private float _progressBarHeight; //Field offset: 0x18
	[SerializeField]
	[Tooltip("If unchecked it will use the unitdefinition radius * 2 + 1 as the healthbar Y offset")]
	private bool _overrideProgressBarOffset; //Field offset: 0x1C
	[SerializeField]
	private float _progressBarYOffset; //Field offset: 0x20
	[SerializeField]
	private float _progressBarZOffset; //Field offset: 0x24
	private IEventOwner _eventOwner; //Field offset: 0x28
	private StaticGameData _staticGameData; //Field offset: 0x30
	private EntityConfig _entityConfig; //Field offset: 0x38
	private Nullable<float2> _halfSize; //Field offset: 0x40
	private Nullable<float3> _offset; //Field offset: 0x4C

	private float DefaultWidth
	{
		private get { } //Length: 32
	}

	private float DefaultYOffset
	{
		private get { } //Length: 40
	}

	public float2 HalfSize
	{
		 get { } //Length: 237
	}

	public float3 Offset
	{
		 get { } //Length: 232
	}

	private Vector3 ProgressBarOffset
	{
		private get { } //Length: 86
	}

	private Vector2 ProgressBarSize
	{
		private get { } //Length: 77
	}

	public UnitProgressBarConfig() { }

	private float get_DefaultWidth() { }

	private float get_DefaultYOffset() { }

	public float2 get_HalfSize() { }

	public float3 get_Offset() { }

	private Vector3 get_ProgressBarOffset() { }

	private Vector2 get_ProgressBarSize() { }

	public void Initialize(EntityConfig entityConfig) { }

	public void Release() { }

}

