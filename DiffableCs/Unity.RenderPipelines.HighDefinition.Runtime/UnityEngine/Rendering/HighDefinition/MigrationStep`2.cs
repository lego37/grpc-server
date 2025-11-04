namespace UnityEngine.Rendering.HighDefinition;

public struct MigrationStep : IEquatable<MigrationStep`2<TVersion, TTarget>>
{
	private readonly Action<TTarget> m_MigrationAction; //Field offset: 0x0
	public readonly TVersion Version; //Field offset: 0x0

	public MigrationStep`2(TVersion version, Action<TTarget> action) { }

	public override bool Equals(MigrationStep<TVersion, TTarget> other) { }

	public void Migrate(TTarget target) { }

}

