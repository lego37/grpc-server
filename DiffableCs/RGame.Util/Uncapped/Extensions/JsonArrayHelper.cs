namespace Uncapped.Extensions;

public static class JsonArrayHelper
{
	private class Wrapper
	{
		public T[] Items; //Field offset: 0x0

		public Wrapper`1() { }

	}


	public static T[] FromJson(string json) { }

	public static string ToJson(T[] array) { }

	public static string ToJson(T[] array, bool prettyPrint) { }

}

