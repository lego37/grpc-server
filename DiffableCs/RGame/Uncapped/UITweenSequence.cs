namespace Uncapped;

public class UITweenSequence : UITween
{
	private class SequenceList
	{
		[SerializeReference]
		public UITween[] ConcurrentTweens; //Field offset: 0x10

		public SequenceList() { }

		public void Init() { }

		public void Merge(Sequence seq) { }

		public void Restore() { }

	}

	[SerializeField]
	private int _loops; //Field offset: 0x20
	[SerializeField]
	private List<SequenceList> _sequenceConfig; //Field offset: 0x28
	private Sequence _handle; //Field offset: 0x30

	public UITweenSequence() { }

	public virtual Tween DoTween() { }

	public virtual void InitEvent() { }

	public virtual void Restore() { }

}

