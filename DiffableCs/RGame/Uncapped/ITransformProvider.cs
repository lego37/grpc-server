namespace Uncapped;

public interface ITransformProvider
{

	public Transform GetTransformByLabel(IntKey<TransformLabel> transformLabel, bool required = true) { }

}

