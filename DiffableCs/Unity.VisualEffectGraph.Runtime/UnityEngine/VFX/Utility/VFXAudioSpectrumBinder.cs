namespace UnityEngine.VFX.Utility;

[AddComponentMenu("VFX/Property Binders/Audio Spectrum Binder")]
[VFXBinder("Audio/Audio Spectrum to AttributeMap")]
internal class VFXAudioSpectrumBinder : VFXBinderBase
{
	internal enum AudioSourceMode
	{
		AudioSource = 0,
		AudioListener = 1,
	}

	[FormerlySerializedAs("m_CountParameter")]
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"System.UInt32"}])]
	protected ExposedProperty m_CountProperty; //Field offset: 0x28
	[FormerlySerializedAs("m_TextureParameter")]
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"UnityEngine.Texture2D"}])]
	protected ExposedProperty m_TextureProperty; //Field offset: 0x30
	public FFTWindow FFTWindow; //Field offset: 0x38
	public uint Samples; //Field offset: 0x3C
	public AudioSourceMode Mode; //Field offset: 0x40
	public AudioSource AudioSource; //Field offset: 0x48
	private Texture2D m_Texture; //Field offset: 0x50
	private Single[] m_AudioCache; //Field offset: 0x58
	private Color[] m_ColorCache; //Field offset: 0x60

	public string CountProperty
	{
		 get { } //Length: 27
		 set { } //Length: 103
	}

	public string TextureProperty
	{
		 get { } //Length: 27
		 set { } //Length: 103
	}

	public VFXAudioSpectrumBinder() { }

	public string get_CountProperty() { }

	public string get_TextureProperty() { }

	public virtual bool IsValid(VisualEffect component) { }

	public void set_CountProperty(string value) { }

	public void set_TextureProperty(string value) { }

	public virtual string ToString() { }

	public virtual void UpdateBinding(VisualEffect component) { }

	private void UpdateTexture() { }

}

