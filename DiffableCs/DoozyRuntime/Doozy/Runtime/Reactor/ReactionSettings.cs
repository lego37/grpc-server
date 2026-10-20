namespace Doozy.Runtime.Reactor;

public class ReactionSettings
{
	public const int k_InfiniteLoops = -1; //Field offset: 0x0
	public const PlayMode k_PlayMode = 0; //Field offset: 0x0
	public const EaseMode k_EaseMode = 0; //Field offset: 0x0
	public const Ease k_Ease = 1; //Field offset: 0x0
	public const float k_StartDelay = 0; //Field offset: 0x0
	public const float k_Duration = 1; //Field offset: 0x0
	public const int k_Loops = 0; //Field offset: 0x0
	public const float k_LoopDelay = 0; //Field offset: 0x0
	public const float k_Strength = 1; //Field offset: 0x0
	public const int k_Vibration = 8; //Field offset: 0x0
	public const float k_Elasticity = 1; //Field offset: 0x0
	[SerializeField]
	private PlayMode PlayMode; //Field offset: 0x10
	[SerializeField]
	private EaseMode EaseMode; //Field offset: 0x14
	[SerializeField]
	private Ease Ease; //Field offset: 0x18
	[SerializeField]
	private AnimationCurve Curve; //Field offset: 0x20
	[SerializeField]
	private float StartDelay; //Field offset: 0x28
	[SerializeField]
	private float Duration; //Field offset: 0x2C
	[SerializeField]
	private int Loops; //Field offset: 0x30
	[SerializeField]
	private float LoopDelay; //Field offset: 0x34
	[SerializeField]
	private bool UseRandomStartDelay; //Field offset: 0x38
	[SerializeField]
	private bool UseRandomDuration; //Field offset: 0x39
	[SerializeField]
	private bool UseRandomLoops; //Field offset: 0x3A
	[SerializeField]
	private bool UseRandomLoopDelay; //Field offset: 0x3B
	[SerializeField]
	private RandomFloat RandomStartDelay; //Field offset: 0x40
	[SerializeField]
	private RandomFloat RandomDuration; //Field offset: 0x48
	[SerializeField]
	private RandomInt RandomLoops; //Field offset: 0x50
	[SerializeField]
	private RandomFloat RandomLoopDelay; //Field offset: 0x58
	[SerializeField]
	private float Strength; //Field offset: 0x60
	[SerializeField]
	private int Vibration; //Field offset: 0x64
	[SerializeField]
	private float Elasticity; //Field offset: 0x68
	[SerializeField]
	private bool FadeOutShake; //Field offset: 0x6C

	public AnimationCurve curve
	{
		 get { } //Length: 5
		 set { } //Length: 98
	}

	public float duration
	{
		 get { } //Length: 6
		 set { } //Length: 15
	}

	public Ease ease
	{
		 get { } //Length: 4
		 set { } //Length: 11
	}

	public EaseMode easeMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private IEasing easing
	{
		private get { } //Length: 80
	}

	public float elasticity
	{
		 get { } //Length: 6
		 set { } //Length: 33
	}

	public bool fadeOutShake
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool hasLoops
	{
		 get { } //Length: 17
	}

	public float loopDelay
	{
		 get { } //Length: 6
		 set { } //Length: 15
	}

	public int loops
	{
		 get { } //Length: 4
		 set { } //Length: 16
	}

	public PlayMode playMode
	{
		 get { } //Length: 112
		 set { } //Length: 876
	}

	public RandomFloat randomDuration
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public RandomFloat randomLoopDelay
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public RandomInt randomLoops
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public RandomFloat randomStartDelay
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public float startDelay
	{
		 get { } //Length: 6
		 set { } //Length: 15
	}

	public float strength
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public bool useRandomDuration
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool useRandomLoopDelay
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool useRandomLoops
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool useRandomStartDelay
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public int vibration
	{
		 get { } //Length: 4
		 set { } //Length: 13
	}

	public ReactionSettings(ReactionSettings other) { }

	public ReactionSettings() { }

	public float CalculateEasedProgress(float progress) { }

	public AnimationCurve get_curve() { }

	public float get_duration() { }

	public Ease get_ease() { }

	public EaseMode get_easeMode() { }

	private IEasing get_easing() { }

	public float get_elasticity() { }

	public bool get_fadeOutShake() { }

	public bool get_hasLoops() { }

	public float get_loopDelay() { }

	public int get_loops() { }

	public PlayMode get_playMode() { }

	public RandomFloat get_randomDuration() { }

	public RandomFloat get_randomLoopDelay() { }

	public RandomInt get_randomLoops() { }

	public RandomFloat get_randomStartDelay() { }

	public float get_startDelay() { }

	public float get_strength() { }

	public bool get_useRandomDuration() { }

	public bool get_useRandomLoopDelay() { }

	public bool get_useRandomLoops() { }

	public bool get_useRandomStartDelay() { }

	public int get_vibration() { }

	public float GetDuration() { }

	public float GetLoopDelay() { }

	public int GetLoops() { }

	public float GetStartDelay() { }

	public void Reset() { }

	public void set_curve(AnimationCurve value) { }

	public void set_duration(float value) { }

	public void set_ease(Ease value) { }

	public void set_easeMode(EaseMode value) { }

	public void set_elasticity(float value) { }

	public void set_fadeOutShake(bool value) { }

	public void set_loopDelay(float value) { }

	public void set_loops(int value) { }

	public void set_playMode(PlayMode value) { }

	public void set_randomDuration(RandomFloat value) { }

	public void set_randomLoopDelay(RandomFloat value) { }

	public void set_randomLoops(RandomInt value) { }

	public void set_randomStartDelay(RandomFloat value) { }

	public void set_startDelay(float value) { }

	public void set_strength(float value) { }

	public void set_useRandomDuration(bool value) { }

	public void set_useRandomLoopDelay(bool value) { }

	public void set_useRandomLoops(bool value) { }

	public void set_useRandomStartDelay(bool value) { }

	public void set_vibration(int value) { }

	public void SetRandomDuration(float min, float max, bool useRandomValue = true) { }

	public void SetRandomLoopDelay(float min, float max, bool useRandomValue = true) { }

	public void SetRandomLoops(int min, int max, bool useRandomValue = true) { }

	public void SetRandomStartDelay(float min, float max, bool useRandomValue = true) { }

	public void Validate() { }

}

