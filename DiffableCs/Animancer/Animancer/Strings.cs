namespace Animancer;

public static class Strings
{
	internal static class DocsURLs
	{
		public const string Documentation = "https://kybernetik.com.au/animancer"; //Field offset: 0x0
		public const string APIDocumentation = "https://kybernetik.com.au/animancer/api/Animancer"; //Field offset: 0x0
		public const string ExampleAPIDocumentation = "https://kybernetik.com.au/animancer/api/Animancer.Examples."; //Field offset: 0x0
		public const string DeveloperEmail = "animancer@kybernetik.com.au"; //Field offset: 0x0
		public const string LatestVersion = "https://kybernetik.com.au/animancer/latest-version.txt"; //Field offset: 0x0
		public const string OptionalWarning = "https://kybernetik.com.au/animancer/api/Animancer/OptionalWarning"; //Field offset: 0x0

	}

	internal static class Tooltips
	{
		public const string MiddleClickReset = "
• Middle Click = reset to default value"; //Field offset: 0x0
		public const string FadeDuration = "The amount of time the transition will take, e.g:
• 0s = Instant
• 0.25s = quarter of a second (Default)
• 0.25x = quarter of the animation length
• x = Normalized, s = Seconds, f = Frame
• Middle Click = reset to default value"; //Field offset: 0x0
		public const string Speed = "How fast the animation will play, e.g:
• 0x = paused
• 1x = normal speed
• -2x = double speed backwards"; //Field offset: 0x0
		public const string OptionalSpeed = "How fast the animation will play, e.g:
• 0x = paused
• 1x = normal speed
• -2x = double speed backwards
• Disabled = keep previous speed
• Middle Click = reset to default value"; //Field offset: 0x0
		public const string NormalizedStartTime = "• Enabled = use FadeMode.FromStart and always restart at this time.
• Disabled = use FadeMode.FixedSpeed and continue from the current time if already playing.
• x = Normalized, s = Seconds, f = Frame"; //Field offset: 0x0
		public const string EndTime = "The time when the End Callback will be triggered.
• x = Normalized, s = Seconds, f = Frame

Disabling the toggle automates the value:
• Speed >= 0 ends at 1x
• Speed < 0 ends at 0x"; //Field offset: 0x0
		public const string CallbackTime = "The time when the Event Callback will be triggered.
• x = Normalized, s = Seconds, f = Frame"; //Field offset: 0x0

	}

	public const string ProductName = "Animancer"; //Field offset: 0x0
	public const string MenuPrefix = "Animancer/"; //Field offset: 0x0
	public const string CreateMenuPrefix = "Assets/Create/Animancer/"; //Field offset: 0x0
	public const string ExamplesMenuPrefix = "Animancer/Examples/"; //Field offset: 0x0
	public const string AnimancerToolsMenuPath = "Window/Animation/Animancer Tools"; //Field offset: 0x0
	public const int AssetMenuOrder = 410; //Field offset: 0x0
	public const string UnityEditor = "UNITY_EDITOR"; //Field offset: 0x0
	public const string Assertions = "UNITY_ASSERTIONS"; //Field offset: 0x0
	public const string Indent = "    "; //Field offset: 0x0
	public const string ProOnlyTag = ""; //Field offset: 0x0
	public const string MustBeFinite = "must not be NaN or Infinity"; //Field offset: 0x0

}

