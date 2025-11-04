namespace Animancer;

public interface IPlayableWrapper
{

	public bool ApplyAnimatorIK
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool ApplyFootIK
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int ChildCount
	{
		 get { } //Length: 0
	}

	public bool KeepChildrenConnected
	{
		 get { } //Length: 0
	}

	public IPlayableWrapper Parent
	{
		 get { } //Length: 0
	}

	public Playable Playable
	{
		 get { } //Length: 0
	}

	public float Speed
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public float Weight
	{
		 get { } //Length: 0
	}

	public bool get_ApplyAnimatorIK() { }

	public bool get_ApplyFootIK() { }

	public int get_ChildCount() { }

	public bool get_KeepChildrenConnected() { }

	public IPlayableWrapper get_Parent() { }

	public Playable get_Playable() { }

	public float get_Speed() { }

	public float get_Weight() { }

	public AnimancerNode GetChild(int index) { }

	public void set_ApplyAnimatorIK(bool value) { }

	public void set_ApplyFootIK(bool value) { }

	public void set_Speed(float value) { }

}

