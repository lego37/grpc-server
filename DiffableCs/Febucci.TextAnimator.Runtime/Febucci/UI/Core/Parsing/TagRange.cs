namespace Febucci.UI.Core.Parsing;

public struct TagRange
{
	public Vector2Int indexes; //Field offset: 0x0
	public ModifierInfo[] modifiers; //Field offset: 0x8

	public TagRange(Vector2Int indexes, ModifierInfo[] modifiers) { }

	public virtual string ToString() { }

}

