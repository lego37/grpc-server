namespace Febucci.UI;

public struct ModifierInfo : IEquatable<ModifierInfo>
{
	public string name; //Field offset: 0x0
	public float value; //Field offset: 0x8

	public ModifierInfo(string name, float value) { }

	public override bool Equals(ModifierInfo other) { }

	public virtual string ToString() { }

}

