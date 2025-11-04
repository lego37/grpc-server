namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/UI Highlightable Extension")]
[RequireComponent(typeof(RectTransform), typeof(Graphic))]
public class UIHighlightable : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
	internal class HighlightChangedEvent : UnityEvent<Boolean>
	{

		public HighlightChangedEvent() { }

	}

	internal class InteractableChangedEvent : UnityEvent<Boolean>
	{

		public InteractableChangedEvent() { }

	}

	internal class PressChangedEvent : UnityEvent<Boolean>
	{

		public PressChangedEvent() { }

	}

	private Graphic m_Graphic; //Field offset: 0x20
	private bool m_Highlighted; //Field offset: 0x28
	private bool m_Pressed; //Field offset: 0x29
	[SerializeField]
	[Tooltip("Can this panel be interacted with or is it disabled? (does not affect child components)")]
	private bool m_Interactable; //Field offset: 0x2A
	[SerializeField]
	[Tooltip("Does the panel remain in the pressed state when clicked? (default false)")]
	private bool m_ClickToHold; //Field offset: 0x2B
	[Tooltip("The default color for the panel")]
	public Color NormalColor; //Field offset: 0x2C
	[Tooltip("The color for the panel when a mouse is over it or it is in focus")]
	public Color HighlightedColor; //Field offset: 0x3C
	[Tooltip("The color for the panel when it is clicked/held")]
	public Color PressedColor; //Field offset: 0x4C
	[Tooltip("The color for the panel when it is not interactable (see Interactable)")]
	public Color DisabledColor; //Field offset: 0x5C
	[Tooltip("Event for when the panel is enabled / disabled, to enable disabling / enabling of child or other gameobjects")]
	public InteractableChangedEvent OnInteractableChanged; //Field offset: 0x70
	[Tooltip("Event for when the panel highlight state is activated or deactivated")]
	public HighlightChangedEvent OnHighlightChanged; //Field offset: 0x78
	[Tooltip("Event for when the panel press state is activated or deactivated")]
	public PressChangedEvent OnPressChanged; //Field offset: 0x80

	public bool ClickToHold
	{
		 get { } //Length: 5
		 set { } //Length: 105
	}

	public bool Highlighted
	{
		 get { } //Length: 5
		 set { } //Length: 178
	}

	public bool Interactable
	{
		 get { } //Length: 5
		 set { } //Length: 253
	}

	public bool Pressed
	{
		 get { } //Length: 5
		 set { } //Length: 160
	}

	public UIHighlightable() { }

	private void Awake() { }

	public bool get_ClickToHold() { }

	public bool get_Highlighted() { }

	public bool get_Interactable() { }

	public bool get_Pressed() { }

	private void HighlightInteractable(Graphic graphic) { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public override void OnPointerEnter(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	public override void OnPointerUp(PointerEventData eventData) { }

	public void set_ClickToHold(bool value) { }

	public void set_Highlighted(bool value) { }

	public void set_Interactable(bool value) { }

	public void set_Pressed(bool value) { }

}

