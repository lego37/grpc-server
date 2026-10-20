namespace Uncapped;

[CreateAssetMenu(fileName = "Render3DUnitConfig", menuName = "Scriptable Objects/3DUI/Render3DUnitConfig", order = 1)]
public class Render3DUnitConfig : ScriptableObject
{
	internal class CustomMaterialSwap
	{
		[CompilerGenerated]
		[SerializeField]
		private Material <CustomMaterial>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[SerializeField]
		private IntKey<TransformLabel> <TransformLabel>k__BackingField; //Field offset: 0x18

		public private Material CustomMaterial
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 82
		}

		public private IntKey<TransformLabel> TransformLabel
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public CustomMaterialSwap() { }

		[CompilerGenerated]
		public Material get_CustomMaterial() { }

		[CompilerGenerated]
		public IntKey<TransformLabel> get_TransformLabel() { }

		[CompilerGenerated]
		private void set_CustomMaterial(Material value) { }

		[CompilerGenerated]
		private void set_TransformLabel(IntKey<TransformLabel> value) { }

	}

	[CompilerGenerated]
	[Layer]
	[SerializeField]
	private int <Layer>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[LayerMask(Type = LayerMaskType::Rendering (0))]
	[SerializeField]
	private uint <RenderingLayerMask>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[SerializeField]
	private IntKey<PresentationLabel> <PresentationLabel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private IntKey<TransformLabel>[] <HideLabels>k__BackingField; //Field offset: 0x28
	public Vector3 Rotation3DUIEnabled; //Field offset: 0x30
	public Vector3 Rotation3DUIDisabled; //Field offset: 0x3C
	[CompilerGenerated]
	[SerializeField]
	private CustomMaterialSwap[] <HologramMaterialSwaps>k__BackingField; //Field offset: 0x48
	[SerializeField]
	private String[] _excludeCopyMaterialProperties; //Field offset: 0x50
	private HashSet<String> _excludeCopyMaterialPropertySet; //Field offset: 0x58

	public HashSet<String> ExcludeCopyMaterialPropertySet
	{
		 get { } //Length: 207
	}

	public private IntKey<TransformLabel>[] HideLabels
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private CustomMaterialSwap[] HologramMaterialSwaps
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private int Layer
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private IntKey<PresentationLabel> PresentationLabel
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private uint RenderingLayerMask
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public Render3DUnitConfig() { }

	public HashSet<String> get_ExcludeCopyMaterialPropertySet() { }

	[CompilerGenerated]
	public IntKey<TransformLabel>[] get_HideLabels() { }

	[CompilerGenerated]
	public CustomMaterialSwap[] get_HologramMaterialSwaps() { }

	[CompilerGenerated]
	public int get_Layer() { }

	[CompilerGenerated]
	public IntKey<PresentationLabel> get_PresentationLabel() { }

	[CompilerGenerated]
	public uint get_RenderingLayerMask() { }

	[CompilerGenerated]
	private void set_HideLabels(IntKey<TransformLabel>[] value) { }

	[CompilerGenerated]
	private void set_HologramMaterialSwaps(CustomMaterialSwap[] value) { }

	[CompilerGenerated]
	private void set_Layer(int value) { }

	[CompilerGenerated]
	private void set_PresentationLabel(IntKey<PresentationLabel> value) { }

	[CompilerGenerated]
	private void set_RenderingLayerMask(uint value) { }

}

