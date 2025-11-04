namespace Uncapped;

public class LabelFilterPrereq : IEventRequirement, IEvaluateContext, ILabelRequirement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IntKey`1<EntityLabel>, String> <>9__13_0; //Field offset: 0x8
		public static Func<IntKey`1<PresentationLabel>, String> <>9__13_1; //Field offset: 0x10
		public static Func<IntKey`1<EntityLabel>, String> <>9__13_2; //Field offset: 0x18
		public static Func<IntKey`1<PresentationLabel>, String> <>9__13_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal string <Uncapped.IEventRequirement.get_Name>b__13_0(IntKey<EntityLabel> label) { }

		internal string <Uncapped.IEventRequirement.get_Name>b__13_1(IntKey<PresentationLabel> label) { }

		internal string <Uncapped.IEventRequirement.get_Name>b__13_2(IntKey<EntityLabel> label) { }

		internal string <Uncapped.IEventRequirement.get_Name>b__13_3(IntKey<PresentationLabel> label) { }

	}

	public LabelFilter LabelFilter; //Field offset: 0x10
	public PresentationLabelFilter PresentationLabelFilter; //Field offset: 0x18

	private string GetLabelFilterDisplayName
	{
		private get { } //Length: 147
	}

	private string GetPresentationLabelFilterDisplayName
	{
		private get { } //Length: 147
	}

	private override string Uncapped.IEventRequirement.Name
	{
		private get { } //Length: 3009
	}

	private override LabelFilter Uncapped.ILabelRequirement.LabelFilter
	{
		private get { } //Length: 5
	}

	private override PresentationLabelFilter Uncapped.ILabelRequirement.PresentationLabelFilter
	{
		private get { } //Length: 5
	}

	public LabelFilterPrereq() { }

	public override bool Evaluate(EventContext context) { }

	private bool EvaluatePureLabelTrigger(EventTriggerLabelSetIDContextData labelContextData) { }

	private string get_GetLabelFilterDisplayName() { }

	private string get_GetPresentationLabelFilterDisplayName() { }

	private override string Uncapped.IEventRequirement.get_Name() { }

	private override LabelFilter Uncapped.ILabelRequirement.get_LabelFilter() { }

	private override PresentationLabelFilter Uncapped.ILabelRequirement.get_PresentationLabelFilter() { }

}

