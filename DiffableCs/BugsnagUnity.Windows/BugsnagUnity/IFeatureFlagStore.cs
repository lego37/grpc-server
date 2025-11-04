namespace BugsnagUnity;

public interface IFeatureFlagStore
{

	public void AddFeatureFlag(string name, string variant = null) { }

	public void AddFeatureFlags(FeatureFlag[] featureFlags) { }

	public void ClearFeatureFlag(string name) { }

	public void ClearFeatureFlags() { }

}

