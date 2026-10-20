namespace MagicaCloth2;

public class CullingSettings : IDataValidate
{
	internal enum CameraCullingMethod
	{
		AutomaticRenderer = 0,
		ManualRenderer = 10,
	}

	internal enum CameraCullingMode
	{
		Off = 0,
		Reset = 10,
		Keep = 20,
		AnimatorLinkage = 30,
	}

	public CameraCullingMode cameraCullingMode; //Field offset: 0x10
	public CameraCullingMethod cameraCullingMethod; //Field offset: 0x14
	public List<Renderer> cameraCullingRenderers; //Field offset: 0x18

	public CullingSettings() { }

	public CullingSettings Clone() { }

	public override void DataValidate() { }

	public virtual int GetHashCode() { }

}

