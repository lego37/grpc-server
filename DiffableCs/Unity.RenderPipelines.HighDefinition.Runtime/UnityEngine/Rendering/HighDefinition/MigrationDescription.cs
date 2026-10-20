namespace UnityEngine.Rendering.HighDefinition;

internal static class MigrationDescription
{

	public static T LastVersion() { }

	public static MigrationDescription<TVersion, TTarget> New(MigrationStep<TVersion, TTarget>[] steps) { }

}

