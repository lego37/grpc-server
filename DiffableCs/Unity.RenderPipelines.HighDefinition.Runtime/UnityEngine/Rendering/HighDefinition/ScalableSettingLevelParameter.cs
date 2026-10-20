namespace UnityEngine.Rendering.HighDefinition;

public sealed class ScalableSettingLevelParameter : NoInterpIntParameter
{
	internal enum Level
	{
		Low = 0,
		Medium = 1,
		High = 2,
	}

	public const int LevelCount = 3; //Field offset: 0x0

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"level", "useOverride"}])]
	public ValueTuple<Int32, Boolean> levelAndOverride
	{
		 get { } //Length: 136
		 set { } //Length: 36
	}

	public ScalableSettingLevelParameter(int level, bool useOverride, bool overrideState = false) { }

	public ValueTuple<Int32, Boolean> get_levelAndOverride() { }

	internal static int GetScalableSettingLevelParameterValue(int level, bool useOverride) { }

	public void set_levelAndOverride(ValueTuple<Int32, Boolean> value) { }

}

