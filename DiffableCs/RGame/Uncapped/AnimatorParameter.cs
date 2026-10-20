namespace Uncapped;

public class AnimatorParameter : IntegerElement<AnimatorParameter, AnimatorParameterTable>
{
	[SerializeField]
	private string _animatorParameter; //Field offset: 0x18

	public string AnimatorParameterName
	{
		 get { } //Length: 5
	}

	public AnimatorParameter() { }

	public string get_AnimatorParameterName() { }

	public virtual string GetName() { }

}

