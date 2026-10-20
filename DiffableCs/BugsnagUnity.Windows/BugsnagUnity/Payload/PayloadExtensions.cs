namespace BugsnagUnity.Payload;

[Extension]
internal static class PayloadExtensions
{

	[Extension]
	internal static void AddToPayload(IDictionary<String, T> dictionary, string key, T value) { }

	[Extension]
	internal static U Get(Dictionary<T, U> dictionary, T key) { }

}

