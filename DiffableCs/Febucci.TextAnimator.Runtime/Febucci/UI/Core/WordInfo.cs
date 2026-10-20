namespace Febucci.UI.Core;

public struct WordInfo
{
	public readonly int firstCharacterIndex; //Field offset: 0x0
	public readonly int lastCharacterIndex; //Field offset: 0x4
	public readonly string text; //Field offset: 0x8

	public WordInfo(int firstCharacterIndex, int lastCharacterIndex, string text) { }

}

