namespace UnityEngine.VFX.Utility;

[AddComponentMenu("VFX/Property Binders/Terrain Binder")]
[VFXBinder("Utility/Terrain")]
internal class VFXTerrainBinder : VFXBinderBase
{
	[FormerlySerializedAs("TerrainParameter")]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"UnityEditor.VFX.TerrainType"}])]
	public ExposedProperty m_Property; //Field offset: 0x28
	public Terrain Terrain; //Field offset: 0x30
	private ExposedProperty Terrain_Bounds_center; //Field offset: 0x38
	private ExposedProperty Terrain_Bounds_size; //Field offset: 0x40
	private ExposedProperty Terrain_HeightMap; //Field offset: 0x48
	private ExposedProperty Terrain_Height; //Field offset: 0x50

	public string Property
	{
		 get { } //Length: 27
		 set { } //Length: 117
	}

	public VFXTerrainBinder() { }

	public string get_Property() { }

	public virtual bool IsValid(VisualEffect component) { }

	protected virtual void OnEnable() { }

	private void OnValidate() { }

	public void set_Property(string value) { }

	public virtual string ToString() { }

	public virtual void UpdateBinding(VisualEffect component) { }

	private void UpdateSubProperties() { }

}

