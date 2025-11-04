namespace MagicaCloth2;

internal interface ITransform
{

	public void GetUsedTransform(HashSet<Transform> transformSet) { }

	public void ReplaceTransform(Dictionary<Int32, Transform> replaceDict) { }

}

