namespace Febucci.UI.Core.Parsing;

public abstract class RegionBase
{
	public readonly string tagId; //Field offset: 0x10
	public TagRange[] ranges; //Field offset: 0x18

	public RegionBase(string tagId) { }

	public RegionBase(string tagId, TagRange[] ranges) { }

	public RegionBase(string tagId, Vector2Int[] ranges) { }

}

