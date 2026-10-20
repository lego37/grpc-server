namespace Plugins.Animate_UI_Materials;

public abstract class BufferedMaterialModifier : MonoBehaviour, IMaterialModifier
{
	private Material _bufferedMaterial; //Field offset: 0x20

	protected BufferedMaterialModifier() { }

	public void DestroyBuffer() { }

	public override Material GetModifiedMaterial(Material baseMaterial) { }

	protected abstract void ModifyMaterial(Material modifiedMaterial) { }

	private void OnDestroy() { }

}

