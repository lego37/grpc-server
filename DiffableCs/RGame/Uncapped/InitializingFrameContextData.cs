namespace Uncapped;

public class InitializingFrameContextData : IContextData
{

	public InitializingFrameContextData() { }

	private override void Uncapped.IContextData.Release() { }

}

