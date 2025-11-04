namespace Doozy.Runtime.Common;

public struct FormattedLabel
{
	public TMP_Text Label; //Field offset: 0x0
	public string Format; //Field offset: 0x8

	public FormattedLabel(TMP_Text label = null, string format = "") { }

	public void SetText(DateTime value) { }

	public void SetText(TimeSpan value) { }

	public void SetText(string value) { }

	public void SetText(int value) { }

	public void SetText(float value) { }

	public void SetText(double value) { }

}

