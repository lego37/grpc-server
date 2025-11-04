namespace Uncapped;

public abstract class BaseToProto : IToProtoConverter
{

	protected BaseToProto`2() { }

	public override void Inject(ClientGlobalConfigDefinition clientGlobalConfig) { }

	public override void Inject(Cosmetics cosmetics) { }

	protected abstract T1 ToProto(T source) { }

	private override object Uncapped.IToProtoConverter.ToProto(object source) { }

	public override void UpdateDynamicConfig(DynamicGameConfig gameConfig, FrontServerIntegration frontServerIntegration, Cosmetics cosmetics) { }

}

