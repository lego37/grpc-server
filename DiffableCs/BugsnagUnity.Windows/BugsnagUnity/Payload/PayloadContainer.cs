namespace BugsnagUnity.Payload;

[Nullable(0)]
[NullableContext(1)]
public class PayloadContainer
{
	internal PayloadDictionary Payload; //Field offset: 0x10

	internal PayloadContainer() { }

	internal void Add(string key, object value) { }

	internal void Add(Dictionary<String, Object> newValues) { }

	internal object Get(string key) { }

}

