namespace Uncapped.UI;

[DisableRichText]
public class TagTextWithColorOperator : BindableOperator<String, IntKey`1<ColorType>, String>
{

	public TagTextWithColorOperator() { }

	protected virtual string PerformOperation(string text, IntKey<ColorType> colorTag) { }

}

