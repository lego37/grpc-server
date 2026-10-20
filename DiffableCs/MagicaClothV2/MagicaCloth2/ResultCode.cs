namespace MagicaCloth2;

public struct ResultCode
{
	private Result result; //Field offset: 0x0
	private Result warning; //Field offset: 0x4

	public static ResultCode Empty
	{
		 get { } //Length: 25
	}

	public static ResultCode None
	{
		 get { } //Length: 17
	}

	public Result Result
	{
		 get { } //Length: 8
	}

	public ResultCode(Result initResult) { }

	public void Clear() { }

	[Conditional("MC2_DEBUG")]
	public void DebugLog(bool error = true, bool warning = true, bool normal = true) { }

	public static ResultCode get_Empty() { }

	public static ResultCode get_None() { }

	public Result get_Result() { }

	public string GetResultInformation() { }

	public string GetResultString() { }

	public string GetWarningInformation() { }

	public string GetWarningString() { }

	public bool IsCancel() { }

	public bool IsError() { }

	public bool IsFaild() { }

	public bool IsNone() { }

	public bool IsNormal() { }

	public bool IsProcess() { }

	public bool IsResult(Result code) { }

	public bool IsSuccess() { }

	public bool IsWarning() { }

	public void Merge(ResultCode src) { }

	public void SetCancel() { }

	public void SetError(Result code = 20000) { }

	public void SetProcess() { }

	public void SetResult(Result code) { }

	public void SetSuccess() { }

	public void SetWarning(Result code = 10000) { }

}

