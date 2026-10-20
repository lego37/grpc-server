namespace Febucci.UI.Examples;

[AddComponentMenu(null)]
public class UsageExample : MonoBehaviour
{
	public TypewriterByCharacter textAnimatorPlayer; //Field offset: 0x20
	[SerializeField]
	[TextArea(3, 50)]
	private string textToShow; //Field offset: 0x28

	public UsageExample() { }

	private void Awake() { }

	public void ShowText() { }

	private void Start() { }

}

