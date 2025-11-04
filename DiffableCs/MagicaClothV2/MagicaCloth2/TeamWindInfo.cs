namespace MagicaCloth2;

public struct TeamWindInfo : IValid
{
	public int windId; //Field offset: 0x0
	public float time; //Field offset: 0x4
	public float main; //Field offset: 0x8
	public float3 direction; //Field offset: 0xC

	public void DebugLog() { }

	public override bool IsValid() { }

	public virtual string ToString() { }

}

