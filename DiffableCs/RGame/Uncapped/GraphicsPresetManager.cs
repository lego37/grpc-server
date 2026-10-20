namespace Uncapped;

public static class GraphicsPresetManager
{
	private struct PresetValues
	{
		public int Low; //Field offset: 0x0
		public int Medium; //Field offset: 0x4
		public int High; //Field offset: 0x8
		public int Ultra; //Field offset: 0xC

		public GraphicsPreset DeterminePreset(int value) { }

		public bool IsMatchingPreset(int value, GraphicsPreset preset) { }

	}

	private static readonly Dictionary<Variable, PresetValues> PresetValueMap; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <IsApplyingChanges>k__BackingField; //Field offset: 0x8

	public private static bool IsApplyingChanges
	{
		[CompilerGenerated]
		 get { } //Length: 84
		[CompilerGenerated]
		private set { } //Length: 89
	}

	private static GraphicsPresetManager() { }

	public static void ApplyPreset(GraphicsPreset preset) { }

	public static GraphicsPreset CalculatePreset() { }

	[CompilerGenerated]
	public static bool get_IsApplyingChanges() { }

	[CompilerGenerated]
	private static void set_IsApplyingChanges(bool value) { }

}

