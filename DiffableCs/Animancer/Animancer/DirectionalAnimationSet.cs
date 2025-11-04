namespace Animancer;

[CreateAssetMenu(menuName = "Animancer/Directional Animation Set/4 Directions", order = 420)]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/DirectionalAnimationSet")]
public class DirectionalAnimationSet : ScriptableObject, IAnimationClipSource
{
	internal enum Direction
	{
		Up = 0,
		Right = 1,
		Down = 2,
		Left = 3,
	}

	[SerializeField]
	private AnimationClip _Up; //Field offset: 0x18
	[SerializeField]
	private AnimationClip _Right; //Field offset: 0x20
	[SerializeField]
	private AnimationClip _Down; //Field offset: 0x28
	[SerializeField]
	private AnimationClip _Left; //Field offset: 0x30

	public override int ClipCount
	{
		 get { } //Length: 6
	}

	public AnimationClip Down
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public AnimationClip Left
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public AnimationClip Right
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public AnimationClip Up
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public DirectionalAnimationSet() { }

	public void AddClips(AnimationClip[] clips, int index) { }

	public void AddClipsAndDirections(AnimationClip[] clips, Vector2[] directions, int index) { }

	public void AddDirections(Vector2[] directions, int index) { }

	[Conditional("UNITY_ASSERTIONS")]
	public void AllowSetClips(bool allow = true) { }

	[Conditional("UNITY_ASSERTIONS")]
	public void AssertCanSetClips() { }

	public static Vector2 DirectionToVector(Direction direction) { }

	public override int get_ClipCount() { }

	public AnimationClip get_Down() { }

	public AnimationClip get_Left() { }

	public AnimationClip get_Right() { }

	public AnimationClip get_Up() { }

	public override void GetAnimationClips(List<AnimationClip> clips) { }

	public override AnimationClip GetClip(int direction) { }

	public override AnimationClip GetClip(Vector2 direction) { }

	public AnimationClip GetClip(Direction direction) { }

	public override Vector2 GetDirection(int direction) { }

	protected override string GetDirectionName(int direction) { }

	public void set_Down(AnimationClip value) { }

	public void set_Left(AnimationClip value) { }

	public void set_Right(AnimationClip value) { }

	public void set_Up(AnimationClip value) { }

	public void SetClip(Direction direction, AnimationClip clip) { }

	public override void SetClip(int direction, AnimationClip clip) { }

	public override Vector2 Snap(Vector2 vector) { }

	public static Vector2 SnapVectorToDirection(Vector2 vector) { }

	public static Direction VectorToDirection(Vector2 vector) { }

}

