namespace Uncapped;

[RequireComponent(typeof(UnitSelector))]
public class RangePreviewPool : MonoBehaviour
{
	[SerializeField]
	private RangePreview _enableDeployRangePreviewPrefab; //Field offset: 0x20
	[SerializeField]
	private RangePreview _blockDeployRangePreviewPrefab; //Field offset: 0x28
	[SerializeField]
	private ConfirmationColor _enableDeployColor; //Field offset: 0x30
	[SerializeField]
	private ConfirmationColor _blockDeployColor; //Field offset: 0x34
	[SerializeField]
	private bool _enableRangeIsInclusive; //Field offset: 0x38
	private Stack<RangePreview>[] _unusedRangePreviews; //Field offset: 0x40

	public ConfirmationColor BlockDeployColor
	{
		 get { } //Length: 4
	}

	public ConfirmationColor EnableDeployColor
	{
		 get { } //Length: 4
	}

	public bool EnableRangeIsInclusive
	{
		 get { } //Length: 5
	}

	public RangePreviewPool() { }

	protected void Awake() { }

	public ConfirmationColor get_BlockDeployColor() { }

	public ConfirmationColor get_EnableDeployColor() { }

	public bool get_EnableRangeIsInclusive() { }

	private RangePreview GetPrefab(RangeViewTypes type) { }

	public RangePreview GetRangePreview(RangeViewTypes type, Transform parent) { }

	public void PoolRangePreview(RangeViewTypes type, RangePreview rangePreview) { }

}

