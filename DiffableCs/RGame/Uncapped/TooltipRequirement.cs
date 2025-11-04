namespace Uncapped;

public class TooltipRequirement : MonoBehaviour
{
	[SerializeField]
	private TMP_Text _techText; //Field offset: 0x20
	[SerializeField]
	private TMP_Text _hotkeyText; //Field offset: 0x28
	[SerializeField]
	private Image _techImage; //Field offset: 0x30
	[SerializeField]
	private GameObject _requirementsContent; //Field offset: 0x38

	public TooltipRequirement() { }

	public bool UpdateRequirement(ClientGlobalConfigDefinition clientConfig, TechRequirement requirement) { }

}

