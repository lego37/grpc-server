namespace Uncapped;

public interface IToProtoConverter
{

	public void Inject(ClientGlobalConfigDefinition clientGlobalConfig) { }

	public object ToProto(object source) { }

	public void UpdateDynamicConfig(DynamicGameConfig gameConfig, FrontServerIntegration frontServerIntegration, Cosmetics cosmetics) { }

}

