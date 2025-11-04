namespace Febucci.UI.Core;

[AttributeUsage(AttributeTargets::Class (4))]
public class EffectInfoAttribute : TagInfoAttribute
{
	public readonly EffectCategory category; //Field offset: 0x18

	public EffectInfoAttribute(string tagID, EffectCategory category) { }

}

