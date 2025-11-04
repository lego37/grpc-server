namespace UnityEngine.Rendering.HighDefinition;

[AttributeUsage(388, AllowMultiple = False, Inherited = False)]
internal class CopyFilterAttribute : Attribute
{
	internal enum Filter
	{
		Exclude = 1,
		CheckContent = 2,
	}


	protected CopyFilterAttribute(Filter test) { }

}

