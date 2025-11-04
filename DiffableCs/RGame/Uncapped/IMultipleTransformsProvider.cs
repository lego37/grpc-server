namespace Uncapped;

public interface IMultipleTransformsProvider : ITransformProvider
{

	public List<Transform> GetTransformsByLabel(IntKey<TransformLabel> transformLabel, bool required = true) { }

}

