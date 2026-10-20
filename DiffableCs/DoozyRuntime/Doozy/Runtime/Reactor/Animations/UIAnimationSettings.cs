namespace Doozy.Runtime.Reactor.Animations;

public class UIAnimationSettings
{
	[SerializeField]
	private UIAnimationType AnimationType; //Field offset: 0x10
	public bool MoveEnabled; //Field offset: 0x14
	public ReferenceValue MoveFromReferenceValue; //Field offset: 0x18
	public ReferenceValue MoveToReferenceValue; //Field offset: 0x1C
	public Vector3 MoveFromCustomValue; //Field offset: 0x20
	public Vector3 MoveToCustomValue; //Field offset: 0x2C
	public Vector3 MoveFromOffset; //Field offset: 0x38
	public Vector3 MoveToOffset; //Field offset: 0x44
	public MoveDirection MoveFromDirection; //Field offset: 0x50
	public MoveDirection MoveToDirection; //Field offset: 0x54
	public ReactionSettings MoveReactionSettings; //Field offset: 0x58
	public bool RotateEnabled; //Field offset: 0x60
	public ReferenceValue RotateFromReferenceValue; //Field offset: 0x64
	public ReferenceValue RotateToReferenceValue; //Field offset: 0x68
	public Vector3 RotateFromCustomValue; //Field offset: 0x6C
	public Vector3 RotateToCustomValue; //Field offset: 0x78
	public Vector3 RotateFromOffset; //Field offset: 0x84
	public Vector3 RotateToOffset; //Field offset: 0x90
	public ReactionSettings RotateReactionSettings; //Field offset: 0xA0
	public bool ScaleEnabled; //Field offset: 0xA8
	public ReferenceValue ScaleFromReferenceValue; //Field offset: 0xAC
	public ReferenceValue ScaleToReferenceValue; //Field offset: 0xB0
	public Vector3 ScaleFromCustomValue; //Field offset: 0xB4
	public Vector3 ScaleToCustomValue; //Field offset: 0xC0
	public Vector3 ScaleFromOffset; //Field offset: 0xCC
	public Vector3 ScaleToOffset; //Field offset: 0xD8
	public ReactionSettings ScaleReactionSettings; //Field offset: 0xE8
	public bool FadeEnabled; //Field offset: 0xF0
	public ReferenceValue FadeFromReferenceValue; //Field offset: 0xF4
	public ReferenceValue FadeToReferenceValue; //Field offset: 0xF8
	public float FadeFromCustomValue; //Field offset: 0xFC
	public float FadeToCustomValue; //Field offset: 0x100
	public float FadeFromOffset; //Field offset: 0x104
	public float FadeToOffset; //Field offset: 0x108
	public ReactionSettings FadeReactionSettings; //Field offset: 0x110

	public UIAnimationType animationType
	{
		 get { } //Length: 112
	}

	public UIAnimationSettings() { }

	public UIAnimationSettings(UIAnimationType animationType) { }

	public UIAnimationSettings(UIAnimation source) { }

	public UIAnimationType get_animationType() { }

	public void GetAnimationSettings(UIAnimation source) { }

	public static void GetAnimationSettings(UIAnimation source, UIAnimationSettings target) { }

	public void SetAnimationSettings(UIAnimation target) { }

	public static void SetAnimationSettings(UIAnimationSettings source, UIAnimation target) { }

}

