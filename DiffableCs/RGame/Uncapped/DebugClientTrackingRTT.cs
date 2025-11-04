namespace Uncapped;

public struct DebugClientTrackingRTT
{
	public int DebugClientFrameMarker; //Field offset: 0x0
	public float TimeSent; //Field offset: 0x4
	public float TimeReceived; //Field offset: 0x8

	public float GetRTT() { }

}

