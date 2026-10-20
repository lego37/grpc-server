namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Accordion/Accordion Group")]
[RequireComponent(typeof(HorizontalOrVerticalLayoutGroup), typeof(ContentSizeFitter), typeof(ToggleGroup))]
public class Accordion : MonoBehaviour
{
	internal enum Transition
	{
		Instant = 0,
		Tween = 1,
	}

	private bool m_expandVertical; //Field offset: 0x20
	[SerializeField]
	private Transition m_Transition; //Field offset: 0x24
	[SerializeField]
	private float m_TransitionDuration; //Field offset: 0x28

	[HideInInspector]
	public bool ExpandVerticval
	{
		 get { } //Length: 5
	}

	public Transition transition
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public float transitionDuration
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public Accordion() { }

	private void Awake() { }

	public bool get_ExpandVerticval() { }

	public Transition get_transition() { }

	public float get_transitionDuration() { }

	public void set_transition(Transition value) { }

	public void set_transitionDuration(float value) { }

}

