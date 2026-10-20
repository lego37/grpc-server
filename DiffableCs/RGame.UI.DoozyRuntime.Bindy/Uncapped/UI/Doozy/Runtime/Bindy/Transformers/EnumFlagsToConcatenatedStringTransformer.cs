namespace Uncapped.UI.Doozy.Runtime.Bindy.Transformers;

[CreateAssetMenu(fileName = "EnumFlagsToConcatenatedString", menuName = "Doozy/Bindy/Transformer/Uncapped/EnumFlagsToConcatenatedString", order = -950)]
public class EnumFlagsToConcatenatedStringTransformer : EnumFlagsToValueArrayTransformer<LocalizedString>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<LocalizedString, String> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <Transform>b__7_0(LocalizedString str) { }

	}

	[SerializeField]
	private LocalizedString _separator; //Field offset: 0x38

	public virtual string description
	{
		 get { } //Length: 49
	}

	protected virtual bool HasValidDefaultValueSet
	{
		 get { } //Length: 116
	}

	protected virtual Type[] toTypes
	{
		 get { } //Length: 284
	}

	public EnumFlagsToConcatenatedStringTransformer() { }

	public virtual string get_description() { }

	protected virtual bool get_HasValidDefaultValueSet() { }

	protected virtual Type[] get_toTypes() { }

	public virtual object Transform(object source, object target) { }

}

