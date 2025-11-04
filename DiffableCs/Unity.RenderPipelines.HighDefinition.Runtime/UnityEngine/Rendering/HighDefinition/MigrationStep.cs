namespace UnityEngine.Rendering.HighDefinition;

internal static class MigrationStep
{

	public static MigrationStep<TVersion, TTarget> New(TVersion version, Action<TTarget> action) { }

}

