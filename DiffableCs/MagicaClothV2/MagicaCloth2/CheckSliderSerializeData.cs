namespace MagicaCloth2;

public class CheckSliderSerializeData
{
	public float value; //Field offset: 0x10
	public bool use; //Field offset: 0x14

	public CheckSliderSerializeData() { }

	public CheckSliderSerializeData(bool use, float value) { }

	public CheckSliderSerializeData Clone() { }

	public void DataValidate(float min, float max) { }

	public float GetValue(float unusedValue) { }

	public void SetValue(bool use, float value) { }

}

