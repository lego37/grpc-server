namespace Uncapped;

public interface ILabelRequirement
{

	public LabelFilter LabelFilter
	{
		 get { } //Length: 0
	}

	public PresentationLabelFilter PresentationLabelFilter
	{
		 get { } //Length: 0
	}

	public LabelFilter get_LabelFilter() { }

	public PresentationLabelFilter get_PresentationLabelFilter() { }

}

