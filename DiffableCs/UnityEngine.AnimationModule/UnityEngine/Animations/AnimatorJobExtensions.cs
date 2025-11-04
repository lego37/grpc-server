namespace UnityEngine.Animations;

[Extension]
[MovedFrom("UnityEngine.Experimental.Animations")]
[NativeHeader("Modules/Animation/Animator.h")]
[NativeHeader("Modules/Animation/ScriptBindings/AnimatorJobExtensions.bindings.h")]
[NativeHeader("Modules/Animation/Director/AnimationSceneHandles.h")]
[NativeHeader("Modules/Animation/Director/AnimationStream.h")]
[NativeHeader("Modules/Animation/Director/AnimationStreamHandles.h")]
[StaticAccessor("AnimatorJobExtensionsBindings", StaticAccessorType::DoubleColon (2))]
public static class AnimatorJobExtensions
{

	[Extension]
	public static PropertyStreamHandle BindStreamProperty(Animator animator, Transform transform, Type type, string property) { }

	[Extension]
	public static PropertyStreamHandle BindStreamProperty(Animator animator, Transform transform, Type type, string property, bool isObjectReference) { }

	[Extension]
	public static TransformStreamHandle BindStreamTransform(Animator animator, Transform transform) { }

	private static void InternalBindStreamProperty(Animator animator, Transform transform, Type type, string property, bool isObjectReference, out PropertyStreamHandle propertyStreamHandle) { }

	private static void InternalBindStreamTransform(Animator animator, Transform transform, out TransformStreamHandle transformStreamHandle) { }

}

