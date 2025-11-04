namespace Uncapped;

public class CosmeticItemPortraitEmotions : ICosmeticItemMetadata
{
	internal class PortraitEmotion
	{
		public Emotion Emotion; //Field offset: 0x10
		public AssetReferenceT<Material> AssetReferenceMaterial; //Field offset: 0x18

		public PortraitEmotion() { }

	}

	public PortraitEmotion[] PortraitEmotions; //Field offset: 0x10

	public CosmeticItemPortraitEmotions() { }

}

