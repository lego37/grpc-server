namespace UnityEngine.Rendering.HighDefinition;

[AddComponentMenu("Rendering/Reflection Proxy Volume")]
public class ReflectionProxyVolumeComponent : MonoBehaviour
{
	[SerializeField]
	private ProxyVolume m_ProxyVolume; //Field offset: 0x20

	public ProxyVolume proxyVolume
	{
		 get { } //Length: 5
	}

	public ReflectionProxyVolumeComponent() { }

	public ProxyVolume get_proxyVolume() { }

}

