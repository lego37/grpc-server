namespace UnityEngine.Animations;

[Extension]
[NativeHeader("Modules/Animation/ScriptBindings/AnimationPlayableGraphExtensions.bindings.h")]
[NativeHeader("Modules/Animation/Animator.h")]
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Runtime/Director/Core/HPlayableOutput.h")]
[StaticAccessor("AnimationPlayableGraphExtensionsBindings", StaticAccessorType::DoubleColon (2))]
internal static class AnimationPlayableGraphExtensions
{

	[NativeThrows]
	internal static bool InternalCreateAnimationOutput(ref PlayableGraph graph, string name, out PlayableOutputHandle handle) { }

	[NativeThrows]
	internal static void InternalSyncUpdateAndTimeMode(ref PlayableGraph graph, Animator animator) { }

	[Extension]
	internal static void SyncUpdateAndTimeMode(PlayableGraph graph, Animator animator) { }

}

