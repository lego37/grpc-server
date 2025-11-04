namespace UnityEngine.VFX;

internal class VisualEffectControlTrackMixerBehaviour : PlayableBehaviour
{
	private VisualEffectControlTrackController m_ScrubbingCacheHelper; //Field offset: 0x10
	private VisualEffect m_Target; //Field offset: 0x18
	private bool m_ReinitWithBinding; //Field offset: 0x20
	private bool m_ReinitWithUnbinding; //Field offset: 0x21

	public VisualEffectControlTrackMixerBehaviour() { }

	private void BindVFX(VisualEffect vfx) { }

	public void Init(VisualEffectControlTrack parentTrack, bool reinitWithBinding, bool reinitWithUnbinding) { }

	private void InvalidateScrubbingHelper() { }

	public virtual void OnBehaviourPause(Playable playable, FrameData data) { }

	public virtual void OnPlayableCreate(Playable playable) { }

	public virtual void OnPlayableDestroy(Playable playable) { }

	public virtual void PrepareFrame(Playable playable, FrameData data) { }

	public virtual void ProcessFrame(Playable playable, FrameData data, object playerData) { }

	private void UnbindVFX() { }

}

