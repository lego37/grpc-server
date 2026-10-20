namespace Uncapped.UI;

public class ModalConfirmModel : ISerializableModel
{
	internal class CountDownAutoCancel : IMeta
	{
		public int Duration; //Field offset: 0x10

		public CountDownAutoCancel() { }

	}

	internal interface IMeta
	{

	}

	internal class InvokeUnityEvent : IMeta
	{
		public UnityEvent ConfirmEvent; //Field offset: 0x10
		public UnityEvent CancelEvent; //Field offset: 0x18

		public InvokeUnityEvent() { }

	}

	internal class SendSignal : IMeta
	{
		public string ConfirmCategory; //Field offset: 0x10
		public string ConfirmEvent; //Field offset: 0x18
		public string CancelCategory; //Field offset: 0x20
		public string CancelEvent; //Field offset: 0x28

		public SendSignal() { }

	}

	public LocalizedString Title; //Field offset: 0x10
	public LocalizedString Body; //Field offset: 0x18
	public LocalizedString ConfirmButtonText; //Field offset: 0x20
	public LocalizedString CancelButtonText; //Field offset: 0x28
	[SerializeReference]
	public IMeta Meta; //Field offset: 0x30
	public bool CloseOnConfirm; //Field offset: 0x38
	public bool CloseOnCancel; //Field offset: 0x39
	public CloseAction DefaultCloseAction; //Field offset: 0x3C

	public ModalConfirmModel() { }

}

