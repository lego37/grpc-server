namespace Doozy.Sandbox.Bindy;

public class TestFileSize : MonoBehaviour
{
	public float FloatValue; //Field offset: 0x20

	public long longValue
	{
		 get { } //Length: 7
		 set { } //Length: 14
	}

	public TestFileSize() { }

	public long get_longValue() { }

	public void set_longValue(long value) { }

}

