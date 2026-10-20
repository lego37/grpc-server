namespace Grpc.Core.Utils;

public static class GrpcPreconditions
{

	public static void CheckArgument(bool condition) { }

	public static void CheckArgument(bool condition, string errorMessage) { }

	public static T CheckNotNull(T reference) { }

	public static T CheckNotNull(T reference, string paramName) { }

	public static void CheckState(bool condition) { }

	public static void CheckState(bool condition, string errorMessage) { }

}

