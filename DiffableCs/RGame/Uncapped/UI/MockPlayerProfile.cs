namespace Uncapped.UI;

[CreateAssetMenu(fileName = "MockPlayerProfile", menuName = "Scriptable Objects/MockData/MockPlayerProfile")]
public class MockPlayerProfile : ScriptableObject, IPlayerProfile
{
	[CompilerGenerated]
	[SerializeField]
	private int <TotalWins>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private int <TotalSeasonLevels>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[SerializeReference]
	private ISeasonStats <Stats1v1>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeReference]
	private ISeasonStats <Stats2v2>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeReference]
	private ISeasonStats <Stats2v2Arranged>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeReference]
	private ISeasonStats[] <PreviousSeasonStats>k__BackingField; //Field offset: 0x38

	public override ISeasonStats[] PreviousSeasonStats
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public override ISeasonStats Stats1v1
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public override ISeasonStats Stats2v2
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public override ISeasonStats Stats2v2Arranged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public override int TotalSeasonLevels
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override int TotalWins
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public MockPlayerProfile() { }

	[CompilerGenerated]
	public override ISeasonStats[] get_PreviousSeasonStats() { }

	[CompilerGenerated]
	public override ISeasonStats get_Stats1v1() { }

	[CompilerGenerated]
	public override ISeasonStats get_Stats2v2() { }

	[CompilerGenerated]
	public override ISeasonStats get_Stats2v2Arranged() { }

	[CompilerGenerated]
	public override int get_TotalSeasonLevels() { }

	[CompilerGenerated]
	public override int get_TotalWins() { }

	[CompilerGenerated]
	public void set_PreviousSeasonStats(ISeasonStats[] value) { }

	[CompilerGenerated]
	public void set_Stats1v1(ISeasonStats value) { }

	[CompilerGenerated]
	public void set_Stats2v2(ISeasonStats value) { }

	[CompilerGenerated]
	public void set_Stats2v2Arranged(ISeasonStats value) { }

	[CompilerGenerated]
	public void set_TotalSeasonLevels(int value) { }

	[CompilerGenerated]
	public void set_TotalWins(int value) { }

}

