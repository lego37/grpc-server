namespace UnityEngine.AI;

[HelpURL("https://docs.unity3d.com/Packages/com.unity.ai.navigation@1.1/manual/NavMeshAgent.html")]
[MovedFrom("UnityEngine")]
[NativeHeader("Modules/AI/Components/NavMeshAgent.bindings.h")]
[NativeHeader("Modules/AI/NavMesh/NavMesh.bindings.h")]
public sealed class NavMeshAgent : Behaviour
{

	public NavMeshPathStatus pathStatus
	{
		 get { } //Length: 78
	}

	public float remainingDistance
	{
		 get { } //Length: 78
	}

	public NavMeshPathStatus get_pathStatus() { }

	public float get_remainingDistance() { }

}

