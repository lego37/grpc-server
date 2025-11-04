namespace MagicaCloth2;

public class RenderManager : IManager, IDisposable, IValid
{
	private Dictionary<Int32, RenderData> renderDataDict; //Field offset: 0x10
	private bool isValid; //Field offset: 0x18

	public RenderManager() { }

	public int AddRenderer(Renderer ren) { }

	public override void Dispose() { }

	public void EndUse(ClothProcess cprocess, int handle) { }

	public override void EnterdEditMode() { }

	public RenderData GetRendererData(int handle) { }

	public override void InformationLog(StringBuilder allsb) { }

	public override void Initialize() { }

	public override bool IsValid() { }

	private void PreRenderingUpdate() { }

	public bool RemoveRenderer(int handle) { }

	public void StartUse(ClothProcess cprocess, int handle) { }

}

