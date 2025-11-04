namespace Uncapped;

public class AIDeckPreset : IntegerElement<AIDeckPreset, AIDeckPresetTable>
{
	public AIDeckPresetDefinition Definition; //Field offset: 0x18

	public string Name
	{
		 get { } //Length: 20
	}

	public AIDeckPreset() { }

	public string get_Name() { }

	public virtual string GetName() { }

}

