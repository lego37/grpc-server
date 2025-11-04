namespace Uncapped;

public class InputActionElement : IntegerElement<InputActionElement, PlayerInputActionTable>
{
	[Tooltip("The name override for this input action")]
	public string Name; //Field offset: 0x18
	[Tooltip("The input action defined in PlayerActions input action map")]
	public InputActionReference InputAction; //Field offset: 0x20

	public InputActionElement() { }

	public virtual string GetName() { }

}

