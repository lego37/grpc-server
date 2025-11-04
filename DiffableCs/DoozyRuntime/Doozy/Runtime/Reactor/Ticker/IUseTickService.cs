namespace Doozy.Runtime.Reactor.Ticker;

public interface IUseTickService
{

	public void RegisterToTickService() { }

	public void Tick() { }

	public void UnregisterFromTickService() { }

}

