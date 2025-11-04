namespace Uncapped;

public class CosmeticEmoteAssetReference : ICosmeticItemMetadata
{
	public Emotion Emotion; //Field offset: 0x10
	public LocalizedString Text; //Field offset: 0x18
	public float LifeTime; //Field offset: 0x20
	public bool IsTypeWriter; //Field offset: 0x24
	public String[] TextEffects; //Field offset: 0x28
	public AssetReferenceT<AnimationClip> Animation; //Field offset: 0x30
	public AssetReferenceT<VisualEffectAsset> Vfx; //Field offset: 0x38

	public CosmeticEmoteAssetReference() { }

}

