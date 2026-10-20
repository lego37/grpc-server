namespace Uncapped;

public class AIFuzzyInfoBuffer : FlatBufferByteBuffer
{
	private AIFuzzyTuning _armyFuzzyTuning; //Field offset: 0x28
	private AIFuzzyInfo _aiFuzzyInfoFlatBuffer; //Field offset: 0x30
	private List<AIDebugPosition> _pointsCache; //Field offset: 0x40
	private List<AIDebugCommand> _aiDebugCommands; //Field offset: 0x48

	public AIFuzzyInfoBuffer(int initialSize) { }

	public AIFuzzyInfoBuffer(NativeByteArrayAllocator allocator) { }

	public void AppendAIDebugCommand(List<AIDebugCommand> cmds) { }

	public void AppendAIMovePointDebug(List<AIDebugPosition> points) { }

	private void ConvertToReadableFormat(AIFuzzyTuning aiTuning, FuzzyDebug flatbufferIn, ref FuzzyDebug<TIN, TOUT, TFuzzyRule>& dataOut, bool onlyShowNonZero) { }

	private void ConvertToReadableFormat(String[] inputName, String[] applyToNames, RuleSetDebug flatBufferIn, ref RuleSetDebug dataOut, bool onlyShowNonZero) { }

	private void ConvertToReadableFormat(String[] inputName, RuleInfoDebug flatBufferIn, ref RuleInfoDebug dataOut) { }

	public void SetArmyFuzzyTuning(AIFuzzyTuning fuzzy) { }

	public void Update(AIArmyDebug destPerArmy) { }

}

