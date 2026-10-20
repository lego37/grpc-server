namespace Uncapped;

public class FundSourceMeta : UnitMetaData
{
	public int PrimaryFundPerWorkerPerMinute; //Field offset: 0x10
	public int SecondaryFundPerWorkerPerMinute; //Field offset: 0x14
	public int TotalFundingTimePerWorker; //Field offset: 0x18
	public int MaxWorkerCount; //Field offset: 0x1C

	public FundSourceMeta() { }

}

