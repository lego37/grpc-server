namespace Uncapped.Collections.ComponentBuffers;

[Extension]
public static class SimFrameComponentBuffersExtensions
{

	[Extension]
	public static uint GetHeadQuartersId(IReadOnlySimFrameComponentBuffers buffers, uint armyId) { }

	[Extension]
	public static bool HaveLabelsChangedThisSimFrame(IReadOnlySimFrameCollection buffers, uint entityId) { }

	[Extension]
	public static Nullable<SimAbilityCharge> TryGetAbilityCharge(IReadOnlySimFrameComponentBuffers buffer, uint entityId, uint abilityId) { }

	[Extension]
	public static bool TryGetArmyTechInfo(IReadOnlySimFrameComponentBuffers buffers, uint armyId, out TechInfo techInfo) { }

	[Extension]
	public static Nullable<StatusEffectData> TryGetEntityStatus(IReadOnlySimFrameComponentBuffers buffer, uint entityId, uint statusId) { }

}

