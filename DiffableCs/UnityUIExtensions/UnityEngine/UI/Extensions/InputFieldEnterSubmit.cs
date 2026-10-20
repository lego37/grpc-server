namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Input Field Submit")]
[RequireComponent(typeof(InputField))]
public class InputFieldEnterSubmit : MonoBehaviour
{
	internal class EnterSubmitEvent : UnityEvent<String>
	{

		public EnterSubmitEvent() { }

	}

	public EnterSubmitEvent EnterSubmit; //Field offset: 0x20
	public bool defocusInput; //Field offset: 0x28
	private InputField _input; //Field offset: 0x30

	public InputFieldEnterSubmit() { }

	private void Awake() { }

	public void OnEndEdit(string txt) { }

}

