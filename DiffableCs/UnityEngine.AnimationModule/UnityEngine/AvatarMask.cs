namespace UnityEngine;

[MovedFrom(True, "UnityEditor.Animations", "UnityEditor", null)]
[NativeHeader("Modules/Animation/ScriptBindings/Animation.bindings.h")]
[NativeHeader("Modules/Animation/AvatarMask.h")]
[UsedByNativeCode]
public sealed class AvatarMask : object
{

	internal bool hasFeetIK
	{
		internal get { } //Length: 78
	}

	[Obsolete("AvatarMask.humanoidBodyPartCount is deprecated, use AvatarMaskBodyPart.LastBodyPart instead.")]
	public int humanoidBodyPartCount
	{
		 get { } //Length: 8
	}

	public int transformCount
	{
		 get { } //Length: 78
		 set { } //Length: 91
	}

	public AvatarMask() { }

	public void AddTransformPath(Transform transform, bool recursive) { }

	public void AddTransformPath(Transform transform) { }

	internal void Copy(AvatarMask other) { }

	internal bool get_hasFeetIK() { }

	public int get_humanoidBodyPartCount() { }

	public int get_transformCount() { }

	[NativeMethod("GetBodyPart")]
	public bool GetHumanoidBodyPartActive(AvatarMaskBodyPart index) { }

	public bool GetTransformActive(int index) { }

	public string GetTransformPath(int index) { }

	private float GetTransformWeight(int index) { }

	[FreeFunction("AnimationBindings::CreateAvatarMask")]
	private static void Internal_Create(AvatarMask self) { }

	public void RemoveTransformPath(Transform transform, bool recursive) { }

	public void RemoveTransformPath(Transform transform) { }

	public void set_transformCount(int value) { }

	[NativeMethod("SetBodyPart")]
	public void SetHumanoidBodyPartActive(AvatarMaskBodyPart index, bool value) { }

	public void SetTransformActive(int index, bool value) { }

	public void SetTransformPath(int index, string path) { }

	private void SetTransformWeight(int index, float weight) { }

}

