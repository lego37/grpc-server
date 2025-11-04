namespace Uncapped;

public class LargeGroupAudioElement : IntegerElement<LargeGroupAudioElement, LargeGroupAudioTable>
{
	[SerializeReference]
	public IDirectionalSectorRequirement Requirement; //Field offset: 0x18
	[SerializeReference]
	public IUnitLoopingEventData AudioEvent; //Field offset: 0x20
	public float AudioMergeRadius; //Field offset: 0x28
	public AnimationCurve VolumnScaleByCount; //Field offset: 0x30

	public LargeGroupAudioElement() { }

	public virtual string GetName() { }

}

