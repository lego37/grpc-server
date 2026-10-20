namespace Uncapped;

public class ActiveVisualEffect
{
	private PoolObject<VisualEffect> _visualEffect; //Field offset: 0x10
	private int _handleId; //Field offset: 0x20
	private Action _onComplete; //Field offset: 0x28
	private bool _hadParticle; //Field offset: 0x30
	private bool _stopRequested; //Field offset: 0x31
	private float _stopRequestedTimeHack; //Field offset: 0x34

	public int HandleId
	{
		 get { } //Length: 4
	}

	public VisualEffect VisualEffect
	{
		 get { } //Length: 62
	}

	public ActiveVisualEffect() { }

	private void Complete() { }

	public int get_HandleId() { }

	public VisualEffect get_VisualEffect() { }

	public void Init(PoolObject<VisualEffect> vis, int handleId, Action onComplete) { }

	public bool IsFinished() { }

	public void Release() { }

	public void RequestPendingStop() { }

}

