namespace Uncapped.OdinInspector;

[AttributeUsage(384)]
[Conditional("UNITY_EDITOR")]
[IncludeMyAttributes]
public sealed class PreviewCosmeticEditorAssetReferenceAttribute : Attribute
{

	public PreviewCosmeticEditorAssetReferenceAttribute() { }

}

