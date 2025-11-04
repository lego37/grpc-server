namespace Uncapped.UI;

[RequireComponent(typeof(Image))]
[RequireComponent(typeof(AspectRatioFitter))]
public class UICropImage : MonoBehaviour
{
	private Image _image; //Field offset: 0x20
	private AspectRatioFitter _aspectRatioFitter; //Field offset: 0x28

	[Tooltip("Shown in inspector editor preview debugging only. This value will not be saved.")]
	public Sprite CroppedSprite
	{
		 get { } //Length: 43
		 set { } //Length: 927
	}

	public UICropImage() { }

	private void CropImage() { }

	public Sprite get_CroppedSprite() { }

	private void GetComponents() { }

	public void set_CroppedSprite(Sprite value) { }

}

