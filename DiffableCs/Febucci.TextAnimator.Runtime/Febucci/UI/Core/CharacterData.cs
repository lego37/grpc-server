namespace Febucci.UI.Core;

public struct CharacterData
{
	public CharInfo info; //Field offset: 0x0
	public int index; //Field offset: 0x14
	public int wordIndex; //Field offset: 0x18
	public bool isVisible; //Field offset: 0x1C
	public float passedTime; //Field offset: 0x20
	public float uniformIntensity; //Field offset: 0x24
	public MeshData source; //Field offset: 0x28
	public MeshData current; //Field offset: 0x38

	public void Hide() { }

	public void ResetAnimation() { }

	public void ResetInfo(int i, bool resetVisibility = true) { }

	public void UpdateIntensity(float referenceFontSize) { }

}

