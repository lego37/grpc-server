namespace Uncapped;

public interface IScheduler
{

	public void Schedule(IScheduleTask task, float delay) { }

}

