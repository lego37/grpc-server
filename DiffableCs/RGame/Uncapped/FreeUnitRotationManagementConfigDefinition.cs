namespace Uncapped;

[CreateAssetMenu(fileName = "FreeUnitRotationManagementConfigDefinition", menuName = "Scriptable Objects/Free Unit Rotation Management Configuration")]
public class FreeUnitRotationManagementConfigDefinition : ScriptableObject
{
	[SerializeField]
	private FreeUnitRotationDefinition[] _freeUnitRotations; //Field offset: 0x18

	public FreeUnitRotationDefinition[] FreeUnitRotations
	{
		 get { } //Length: 5
	}

	public FreeUnitRotationManagementConfigDefinition() { }

	public FreeUnitRotationDefinition[] get_FreeUnitRotations() { }

	public FreeUnitRotationManagementConfig ToProto(ServiceDataConfig serviceConfig) { }

}

