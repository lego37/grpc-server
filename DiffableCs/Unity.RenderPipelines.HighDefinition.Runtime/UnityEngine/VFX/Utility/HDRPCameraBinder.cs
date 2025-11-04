namespace UnityEngine.VFX.Utility;

[VFXBinder("HDRP/HDRP Camera")]
public class HDRPCameraBinder : VFXBinderBase
{
	public HDAdditionalCameraData AdditionalData; //Field offset: 0x28
	private Camera m_Camera; //Field offset: 0x30
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"UnityEditor.VFX.CameraType"}])]
	private ExposedProperty CameraProperty; //Field offset: 0x38
	private RTHandle m_Texture; //Field offset: 0x40
	private ExposedProperty m_Position; //Field offset: 0x48
	private ExposedProperty m_Angles; //Field offset: 0x50
	private ExposedProperty m_Scale; //Field offset: 0x58
	private ExposedProperty m_FieldOfView; //Field offset: 0x60
	private ExposedProperty m_NearPlane; //Field offset: 0x68
	private ExposedProperty m_FarPlane; //Field offset: 0x70
	private ExposedProperty m_AspectRatio; //Field offset: 0x78
	private ExposedProperty m_Dimensions; //Field offset: 0x80
	private ExposedProperty m_ScaledDimensions; //Field offset: 0x88
	private ExposedProperty m_DepthBuffer; //Field offset: 0x90
	private ExposedProperty m_ColorBuffer; //Field offset: 0x98
	private ExposedProperty m_Orthographic; //Field offset: 0xA0
	private ExposedProperty m_OrthographicSize; //Field offset: 0xA8
	private ExposedProperty m_LensShift; //Field offset: 0xB0

	public HDRPCameraBinder() { }

	public virtual bool IsValid(VisualEffect component) { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	private void OnValidate() { }

	private void RequestHDRPBuffersAccess(ref BufferAccess access) { }

	public void SetCameraProperty(string name) { }

	public virtual string ToString() { }

	public virtual void UpdateBinding(VisualEffect component) { }

	private void UpdateSubProperties() { }

}

