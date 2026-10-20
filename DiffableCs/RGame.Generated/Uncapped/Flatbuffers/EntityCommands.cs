namespace Uncapped.Flatbuffers;

public struct EntityCommands : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public int CommandsLength
	{
		 get { } //Length: 96
	}

	public Nullable<ArrayRange> Lookup
	{
		 get { } //Length: 303
	}

	public EntityCommands __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddCommands(FlatBufferBuilder builder, VectorOffset commandsOffset) { }

	public static void AddLookup(FlatBufferBuilder builder, Offset<ArrayRange> lookupOffset) { }

	public Nullable<SimCommand> Commands(int j) { }

	public static Offset<EntityCommands> CreateEntityCommands(FlatBufferBuilder builder, Offset<ArrayRange> lookupOffset = null, VectorOffset commandsOffset = null) { }

	public static Offset<EntityCommands> EndEntityCommands(FlatBufferBuilder builder) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_CommandsLength() { }

	public Nullable<ArrayRange> get_Lookup() { }

	public static EntityCommands GetRootAsEntityCommands(ByteBuffer _bb) { }

	public static EntityCommands GetRootAsEntityCommands(ByteBuffer _bb, EntityCommands obj) { }

	public static void StartCommandsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartEntityCommands(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

