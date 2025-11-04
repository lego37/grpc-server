namespace Uncapped;

public class EmptyBar : MonoBehaviour
{
	[SerializeField]
	private SpriteRenderer _spriteRenderer; //Field offset: 0x20

	public Vector2 Pos
	{
		 set { } //Length: 400
	}

	public Vector2 Size
	{
		 set { } //Length: 400
	}

	public EmptyBar() { }

	public void set_Pos(Vector2 value) { }

	public void set_Size(Vector2 value) { }

	public void SetColor(Color col) { }

}

