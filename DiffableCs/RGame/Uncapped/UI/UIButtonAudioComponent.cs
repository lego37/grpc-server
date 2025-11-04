namespace Uncapped.UI;

[RequireComponent(typeof(Selectable))]
public class UIButtonAudioComponent : MonoBehaviour, ICreateHandler, IInjectMenuDependencies, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerEnterHandler
{
	private IAudioManager _audioManager; //Field offset: 0x20
	[SerializeField]
	private IntKey<UIButtonAudioType> _type; //Field offset: 0x28
	[SerializeField]
	private AudioChannelType _channel; //Field offset: 0x2C
	[SerializeField]
	private SoundEventType _event; //Field offset: 0x30
	private Selectable _selectable; //Field offset: 0x38

	public UIButtonAudioComponent() { }

	private void Play(AudioContainer container) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	private override void UnityEngine.EventSystems.IPointerClickHandler.OnPointerClick(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IPointerDownHandler.OnPointerDown(PointerEventData eventData) { }

	private override void UnityEngine.EventSystems.IPointerEnterHandler.OnPointerEnter(PointerEventData eventData) { }

}

