namespace BugsnagUnity;

public class PayloadManager
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public string id; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal bool <RemovePendingPayload>b__0(PendingPayload item) { }

	}

	private class PendingPayload
	{
		public string Json; //Field offset: 0x10
		public string PayloadId; //Field offset: 0x18

		public PendingPayload(string json, string payloadId) { }

	}

	private static List<PendingPayload> _pendingPayloads; //Field offset: 0x0
	private CacheManager _cacheManager; //Field offset: 0x10

	private static PayloadManager() { }

	internal PayloadManager(CacheManager cacheManager) { }

	internal bool AddPendingPayload(IPayload payload) { }

	internal void CacheEvent(string reportId) { }

	internal void CacheSession(string reportId) { }

	private PendingPayload GetPendingPayload(string id) { }

	internal void RemoveCachedEvent(string id) { }

	internal void RemoveCachedSession(string id) { }

	internal void RemovePayload(IPayload payload) { }

	private void RemovePendingPayload(string id) { }

	internal void SendPayloadFailed(IPayload payload) { }

}

