namespace Sirenix.OdinInspector.Modules.Localization;

public class LocalizedStringFormatter : ReflectionOrEmittedBaseFormatter<LocalizedString>
{
	private static readonly FieldInfo m_LocalVariables_Field; //Field offset: 0x0

	private static LocalizedStringFormatter() { }

	public LocalizedStringFormatter() { }

	protected virtual void DeserializeImplementation(ref LocalizedString value, IDataReader reader) { }

	protected virtual LocalizedString GetUninitializedObject() { }

}

