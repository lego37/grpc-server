namespace Uncapped.UI;

[CreateAssetMenu(fileName = "DamageModifierDisplayConfig", menuName = "Scriptable Objects/DamageModifierDisplayConfig")]
public class DamageModifierDisplayConfig : ScriptableObject
{
	public LocalizedString TargetRequirementSeparator; //Field offset: 0x18
	public LocalizedString UnitsTooltipSeparator; //Field offset: 0x20
	public LocalizedString TargetRequirementTooltipFormat; //Field offset: 0x28
	public string TooltipLineSeparator; //Field offset: 0x30
	public EnumFlagsToConcatenatedStringTransformer TraitsToStringTransformer; //Field offset: 0x38
	public EnumFlagsToLocalizedStringsTransformer TraitsToStringArrayTransformer; //Field offset: 0x40
	public LocalizedString TraitTooltipFormat; //Field offset: 0x48
	public LocalizedString TraitTooltipWithExclusionsFormat; //Field offset: 0x50
	[Tooltip("Used to join all exclusions to the last exclusion")]
	public LocalizedString LastExclusionConjunction; //Field offset: 0x58
	[Tooltip("Used to separate all exclusions before joining to the last exclusion")]
	public LocalizedString ExclusionSeperator; //Field offset: 0x60

	public DamageModifierDisplayConfig() { }

	public static DamageModifierSign GetModifiedDamageSign(float baseDamage, float modifiedDamage) { }

}

