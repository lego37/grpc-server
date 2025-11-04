namespace Uncapped.UI;

[RequireComponent(typeof(DragAndDropVM))]
public class UIDragAndDropAudioComponent : MonoBehaviour, ICreateHandler, IInjectMenuDependencies
{
	private IAudioManager _audioManager; //Field offset: 0x20
	[SerializeField]
	private IntKey<UIDragAndDropAudioType> _type; //Field offset: 0x28
	[SerializeField]
	private AudioChannelType _channel; //Field offset: 0x2C
	[SerializeField]
	private SoundEventType _event; //Field offset: 0x30
	private DragAndDropVM _dragAndDropVM; //Field offset: 0x38

	public UIDragAndDropAudioComponent() { }

	private void OnDragAndDropCompleted(DragPreviewVM dragPreview, DropTargetVM dropTarget) { }

	private void OnDragCancelled(DragPreviewVM dragPreview) { }

	private void OnDragStarted(DragPreviewVM dragPreview) { }

	private void Play(AudioContainer audioContainer) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

