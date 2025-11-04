namespace BugsnagUnity;

public static class PostProcessBuild
{
	private class XcodeProjectInformation
	{
		[CompilerGenerated]
		private readonly LinkedList<String> <Lines>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private LinkedListNode<String> <CurrentLine>k__BackingField; //Field offset: 0x18

		public private LinkedListNode<String> CurrentLine
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 82
		}

		public LinkedList<String> Lines
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public XcodeProjectInformation(LinkedList<String> lines) { }

		public void AdvanceCurrentLine() { }

		[CompilerGenerated]
		public LinkedListNode<String> get_CurrentLine() { }

		[CompilerGenerated]
		public LinkedList<String> get_Lines() { }

		[CompilerGenerated]
		private void set_CurrentLine(LinkedListNode<String> value) { }

	}


	public static void Apply(LinkedList<String> lines) { }

	public static void Apply(LinkedList<String> lines, string symbolScriptUploadUuid) { }

	private static void ProcessBuildConfigurationSection(XcodeProjectInformation info) { }

}

