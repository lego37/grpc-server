namespace Animancer;

[CreateAssetMenu(menuName = "Animancer/Directional Animation Set/8 Directions", order = 421)]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/DirectionalAnimationSet8")]
public class DirectionalAnimationSet8 : DirectionalAnimationSet
{
	internal static class Diagonals
	{
		public const float OneOverSqrt2 = 0,70710677; //Field offset: 0x0

		public static Vector2 DownLeft
		{
			 get { } //Length: 20
		}

		public static Vector2 DownRight
		{
			 get { } //Length: 25
		}

		public static Vector2 UpLeft
		{
			 get { } //Length: 25
		}

		public static Vector2 UpRight
		{
			 get { } //Length: 20
		}

		public static Vector2 get_DownLeft() { }

		public static Vector2 get_DownRight() { }

		public static Vector2 get_UpLeft() { }

		public static Vector2 get_UpRight() { }

	}

	internal enum Direction
	{
		Up = 0,
		Right = 1,
		Down = 2,
		Left = 3,
		UpRight = 4,
		DownRight = 5,
		DownLeft = 6,
		UpLeft = 7,
	}

	[SerializeField]
	private AnimationClip _UpRight; //Field offset: 0x38
	[SerializeField]
	private AnimationClip _DownRight; //Field offset: 0x40
	[SerializeField]
	private AnimationClip _DownLeft; //Field offset: 0x48
	[SerializeField]
	private AnimationClip _UpLeft; //Field offset: 0x50

	public virtual int ClipCount
	{
		 get { } //Length: 6
	}

	public AnimationClip DownLeft
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public AnimationClip DownRight
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public AnimationClip UpLeft
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public AnimationClip UpRight
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public DirectionalAnimationSet8() { }

	public static Vector2 DirectionToVector(Direction direction) { }

	public virtual int get_ClipCount() { }

	public AnimationClip get_DownLeft() { }

	public AnimationClip get_DownRight() { }

	public AnimationClip get_UpLeft() { }

	public AnimationClip get_UpRight() { }

	public virtual AnimationClip GetClip(Vector2 direction) { }

	public AnimationClip GetClip(Direction direction) { }

	public virtual AnimationClip GetClip(int direction) { }

	public virtual Vector2 GetDirection(int direction) { }

	protected virtual string GetDirectionName(int direction) { }

	public void set_DownLeft(AnimationClip value) { }

	public void set_DownRight(AnimationClip value) { }

	public void set_UpLeft(AnimationClip value) { }

	public void set_UpRight(AnimationClip value) { }

	public void SetClip(Direction direction, AnimationClip clip) { }

	public virtual void SetClip(int direction, AnimationClip clip) { }

	public virtual Vector2 Snap(Vector2 vector) { }

	public static Vector2 SnapVectorToDirection(Vector2 vector) { }

	public static Direction VectorToDirection(Vector2 vector) { }

}

