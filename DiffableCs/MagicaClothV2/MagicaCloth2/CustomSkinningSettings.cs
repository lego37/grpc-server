namespace MagicaCloth2;

public class CustomSkinningSettings : IValid, IDataValidate, ITransform
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Transform, Boolean> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <IsValid>b__3_0(Transform n) { }

	}

	public bool enable; //Field offset: 0x10
	public List<Transform> skinningBones; //Field offset: 0x18

	public CustomSkinningSettings() { }

	public CustomSkinningSettings Clone() { }

	public override void DataValidate() { }

	public virtual int GetHashCode() { }

	public override void GetUsedTransform(HashSet<Transform> transformSet) { }

	public override bool IsValid() { }

	public override void ReplaceTransform(Dictionary<Int32, Transform> replaceDict) { }

}

