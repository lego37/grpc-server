namespace Uncapped;

public interface IDllConfig
{
	internal enum DllProfile
	{
		ReleaseWithDebugInfo = 0,
		Release = 1,
		ReleaseProfile = 2,
		Debug = 3,
		ReleaseNoCheat = 4,
	}


	public DllProfile AIProgramDllConfigIndex
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public DllProfile SimulationDllConfigIndex
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool SimulationProfilingEnabled
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public DllProfile get_AIProgramDllConfigIndex() { }

	public DllProfile get_SimulationDllConfigIndex() { }

	public bool get_SimulationProfilingEnabled() { }

	public void set_AIProgramDllConfigIndex(DllProfile value) { }

	public void set_SimulationDllConfigIndex(DllProfile value) { }

	public void set_SimulationProfilingEnabled(bool value) { }

}

