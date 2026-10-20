namespace Uncapped.UI;

public class WatermarkVM : ViewModel<PlayerProfileIdModel>, IInjectMenuDependencies
{
	private AccountService _accountService; //Field offset: 0x58
	private ulong _steamId64; //Field offset: 0x60
	private Color[] _blocks; //Field offset: 0x68

	public private Color Block0
	{
		 get { } //Length: 45
		private set { } //Length: 99
	}

	public private Color Block1
	{
		 get { } //Length: 45
		private set { } //Length: 102
	}

	public private Color Block2
	{
		 get { } //Length: 45
		private set { } //Length: 102
	}

	public private Color Block3
	{
		 get { } //Length: 45
		private set { } //Length: 102
	}

	public private Color Block4
	{
		 get { } //Length: 45
		private set { } //Length: 102
	}

	public private Color Block5
	{
		 get { } //Length: 45
		private set { } //Length: 102
	}

	public private Color Block6
	{
		 get { } //Length: 48
		private set { } //Length: 102
	}

	public private Color Block7
	{
		 get { } //Length: 48
		private set { } //Length: 102
	}

	public private uint SteamID32
	{
		 get { } //Length: 75
		private set { } //Length: 106
	}

	public string SteamID32Hex
	{
		 get { } //Length: 282
		 set { } //Length: 138
	}

	public string SteamID32HexObfuscated
	{
		 get { } //Length: 288
		 set { } //Length: 144
	}

	public uint SteamID32Obfuscated
	{
		 get { } //Length: 81
		 set { } //Length: 14
	}

	public private ulong SteamID64
	{
		 get { } //Length: 5
		private set { } //Length: 418
	}

	public private string SteamID64Hex
	{
		 get { } //Length: 229
		private set { } //Length: 140
	}

	public WatermarkVM() { }

	public Color get_Block0() { }

	public Color get_Block1() { }

	public Color get_Block2() { }

	public Color get_Block3() { }

	public Color get_Block4() { }

	public Color get_Block5() { }

	public Color get_Block6() { }

	public Color get_Block7() { }

	public uint get_SteamID32() { }

	public string get_SteamID32Hex() { }

	public string get_SteamID32HexObfuscated() { }

	public uint get_SteamID32Obfuscated() { }

	public ulong get_SteamID64() { }

	public string get_SteamID64Hex() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	protected virtual void RefreshViewModel() { }

	private void set_Block0(Color value) { }

	private void set_Block1(Color value) { }

	private void set_Block2(Color value) { }

	private void set_Block3(Color value) { }

	private void set_Block4(Color value) { }

	private void set_Block5(Color value) { }

	private void set_Block6(Color value) { }

	private void set_Block7(Color value) { }

	private void set_SteamID32(uint value) { }

	public void set_SteamID32Hex(string value) { }

	public void set_SteamID32HexObfuscated(string value) { }

	public void set_SteamID32Obfuscated(uint value) { }

	private void set_SteamID64(ulong value) { }

	private void set_SteamID64Hex(string value) { }

	private void SetColor(int index, Color newColor, string blockName = null) { }

}

