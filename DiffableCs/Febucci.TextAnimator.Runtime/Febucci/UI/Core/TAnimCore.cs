namespace Febucci.UI.Core;

[DisallowMultipleComponent]
[HelpURL("https://www.febucci.com/text-animator-unity/docs/how-to-add-effects-to-your-texts/")]
public abstract class TAnimCore : MonoBehaviour
{
	[CompilerGenerated]
	private struct <>c__DisplayClass119_0
	{
		public int i; //Field offset: 0x0

	}

	private struct DefaultRegion
	{
		public String[] tagWords; //Field offset: 0x0
		public AnimationRegion region; //Field offset: 0x8

		public DefaultRegion(string tagID, VisibilityMode visibilityMode, AnimationScriptableBase scriptable, String[] tagWords) { }

	}

	internal enum DefaultTagsMode
	{
		Fallback = 0,
		Constant = 1,
	}

	private enum ShowTextMode
	{
		Hidden = 0,
		Shown = 1,
		UserTyping = 2,
		Refresh = 3,
	}

	private bool initialized; //Field offset: 0x20
	private bool requiresTagRefresh; //Field offset: 0x21
	[Tooltip("If the source text changes, should the typewriter start automatically? Requires a Typewriter component if true.\nP.s. Previously, this option was called 'Use Easy Integration'.")]
	public bool typewriterStartsAutomatically; //Field offset: 0x22
	private TypewriterCore _typewriterCache; //Field offset: 0x28
	[Tooltip("Controls when this TextAnimator component should update its effects. Defaults in the 'Update' Loop.\nSet it to 'Manual' if you want to control the animations from your own loop instead.")]
	public AnimationLoop animationLoop; //Field offset: 0x30
	[Tooltip("Chooses which Time Scale to use when animating effects.\nSet it to 'Unscaled' if you want to animate effects even when the game is paused.")]
	public TimeScale timeScale; //Field offset: 0x34
	[HideInInspector]
	[SerializeField]
	[TextArea(4, 10)]
	private string _text; //Field offset: 0x38
	[CompilerGenerated]
	private string <textWithoutTextAnimTags>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <textWithoutAnyTag>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private CharacterData <latestCharacterShown>k__BackingField; //Field offset: 0x50
	private int charactersCount; //Field offset: 0x98
	private CharacterData[] characters; //Field offset: 0xA0
	private int wordsCount; //Field offset: 0xA8
	private WordInfo[] words; //Field offset: 0xB0
	[Tooltip("True if you want the animations to be uniform/consistent across different font sizes. Default/Suggested to leave this as true, and change the 'Reference Font Size'.\nOtherwise, effects will move more when the text is smaller (requires less space on screen)")]
	public bool useDynamicScaling; //Field offset: 0xB8
	[Tooltip("Font size that will be used as reference to keep animations consistent/uniform at different scales.")]
	public float referenceFontSize; //Field offset: 0xBC
	[FormerlySerializedAs("isResettingEffectsOnNewText")]
	[Tooltip("True if you want the animator's time to be reset on new text.")]
	public bool isResettingTimeOnNewText; //Field offset: 0xC0
	private bool isAnimatingBehaviors; //Field offset: 0xC1
	private bool isAnimatingAppearances; //Field offset: 0xC2
	[Tooltip("Lets you use the databases referenced in the 'TextAnimatorSettings' asset.\nSet to false if you'd like to specify which databases to use in this component.")]
	public bool useDefaultDatabases; //Field offset: 0xC3
	[SerializeField]
	private AnimationsDatabase databaseBehaviors; //Field offset: 0xC8
	[SerializeField]
	private AnimationsDatabase databaseAppearances; //Field offset: 0xD0
	public bool useDefaultStyleSheet; //Field offset: 0xD8
	[SerializeField]
	private StyleSheetScriptable styleSheet; //Field offset: 0xE0
	private AnimationRegion[] behaviors; //Field offset: 0xE8
	private AnimationRegion[] appearances; //Field offset: 0xF0
	private AnimationRegion[] disappearances; //Field offset: 0xF8
	private ActionMarker[] actions; //Field offset: 0x100
	[SerializeField]
	private ActionDatabase databaseActions; //Field offset: 0x108
	private EventMarker[] events; //Field offset: 0x110
	[SerializeField]
	private String[] defaultAppearancesTags; //Field offset: 0x118
	[SerializeField]
	private String[] defaultDisappearancesTags; //Field offset: 0x120
	[SerializeField]
	private String[] defaultBehaviorsTags; //Field offset: 0x128
	private bool requiresMeshUpdate; //Field offset: 0x130
	[HideInInspector]
	public TimeData time; //Field offset: 0x134
	[Tooltip("Controls how default tags should be applied.\n\"Fallback\" will apply the effects only to characters that don't have any.\n\"Constant\" will apply the default effects to all the characters, even if they already have other tags via text.")]
	public DefaultTagsMode defaultTagsMode; //Field offset: 0x13C
	private TextAnimatorSettings settings; //Field offset: 0x140
	private int _firstVisibleCharacter; //Field offset: 0x148
	private int _maxVisibleCharacters; //Field offset: 0x14C

	public ActionMarker[] Actions
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public bool allLettersShown
	{
		 get { } //Length: 133
	}

	public bool anyLetterVisible
	{
		 get { } //Length: 153
	}

	public AnimationRegion[] Appearances
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public AnimationRegion[] Behaviors
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public CharacterData[] Characters
	{
		 get { } //Length: 8
	}

	public int CharactersCount
	{
		 get { } //Length: 7
	}

	public ActionDatabase DatabaseActions
	{
		 get { } //Length: 51
		 set { } //Length: 92
	}

	public AnimationsDatabase DatabaseAppearances
	{
		 get { } //Length: 51
		 set { } //Length: 93
	}

	public AnimationsDatabase DatabaseBehaviors
	{
		 get { } //Length: 51
		 set { } //Length: 93
	}

	public String[] DefaultAppearancesTags
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public String[] DefaultBehaviorsTags
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public String[] DefaultDisappearancesTags
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public AnimationRegion[] Disappearances
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[Obsolete("Please change 'referenceFontSize' instead")]
	public float effectIntensityMultiplier
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	[Obsolete("Please use TextAnimatorSettings.Instance.appearances.enabled instead")]
	public static bool effectsAppearancesEnabled
	{
		 get { } //Length: 30
	}

	[Obsolete("Please use TextAnimatorSettings.Instance.behaviors.enabled instead")]
	public static bool effectsBehaviorsEnabled
	{
		 get { } //Length: 30
	}

	public EventMarker[] Events
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public int firstVisibleCharacter
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	private bool hasText
	{
		private get { } //Length: 11
	}

	[Obsolete("Please use 'isResettingTimeOnNewText' instead")]
	public bool isResettingEffectsOnNewText
	{
		 get { } //Length: 8
	}

	public private CharacterData latestCharacterShown
	{
		[CompilerGenerated]
		 get { } //Length: 51
		[CompilerGenerated]
		private set { } //Length: 114
	}

	public int maxVisibleCharacters
	{
		 get { } //Length: 7
		 set { } //Length: 22
	}

	[Obsolete("Events are now handled/stored by Typewriters instead.")]
	public MessageEvent onEvent
	{
		 get { } //Length: 30
	}

	public StyleSheetScriptable StyleSheet
	{
		 get { } //Length: 51
		 set { } //Length: 98
	}

	[Obsolete("Please use 'textFull' instead")]
	public string text
	{
		 get { } //Length: 5
	}

	public string textFull
	{
		 get { } //Length: 5
		 set { } //Length: 279
	}

	public private string textWithoutAnyTag
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private string textWithoutTextAnimTags
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private TypewriterCore typewriter
	{
		private get { } //Length: 538
	}

	[Obsolete("Please use 'animationLoop' instead")]
	public AnimationLoop updateMode
	{
		 get { } //Length: 4
	}

	public WordInfo[] Words
	{
		 get { } //Length: 8
	}

	public int WordsCount
	{
		 get { } //Length: 7
	}

	protected TAnimCore() { }

	[CompilerGenerated]
	private void <ConvertText>g__AddFallbackEffectsFor|119_6(ref AnimationRegion[] currentEffects, VisibilityMode visibilityMode, Database<T> database, String[] defaultEffectsTags) { }

	[CompilerGenerated]
	private float <ConvertText>g__CalculateRegionMaxDuration|119_7(AnimationRegion[] tags, ref <>c__DisplayClass119_0 unnamed_param_1) { }

	[CompilerGenerated]
	private void <ConvertText>g__CalculateWords|119_1() { }

	[CompilerGenerated]
	private void <ConvertText>g__HideAllCharactersTime|119_3() { }

	[CompilerGenerated]
	private void <ConvertText>g__HideCharacterTime|119_2(int charIndex) { }

	[CompilerGenerated]
	internal static bool <ConvertText>g__IsCharacterInsideAnyEffect|119_5(int charIndex, AnimationRegion[] regions) { }

	[CompilerGenerated]
	private void <ConvertText>g__PopulateCharacters|119_0(bool resetVisibility) { }

	[CompilerGenerated]
	private void <ConvertText>g__ShowCharacterTimes|119_4() { }

	[CompilerGenerated]
	private bool <get_anyLetterVisible>g__IsCharacterVisible|30_0(int index) { }

	public void Animate(float deltaTime) { }

	private void AnimateText() { }

	public void AppendText(string appendedText, bool hideText = false) { }

	private void Awake() { }

	private void ConvertText(string textToParse, ShowTextMode showTextMode) { }

	protected abstract void CopyMeshFromSource(ref CharacterData[] characters) { }

	[Obsolete("Use TextAnimatorSettings.SetAllEffectsActive instead")]
	public static void EnableAllEffects(bool enabled) { }

	[Obsolete("Use TextAnimatorSettings.SetAppearancesActive instead")]
	public static void EnableAppearances(bool enabled) { }

	[Obsolete("Use SetAppearancesActive instead")]
	public void EnableAppearancesLocally(bool value) { }

	[Obsolete("Use TextAnimatorSettings.SetBehaviorsActive instead")]
	public static void EnableBehaviors(bool enabled) { }

	[Obsolete("Use SetBehaviorsActive instead")]
	public void EnableBehaviorsLocally(bool value) { }

	public void ForceDatabaseRefresh() { }

	[Obsolete("Use 'ScheduleMeshRefresh' instead")]
	public void ForceMeshRefresh() { }

	private void ForceMeshUpdate() { }

	public ActionMarker[] get_Actions() { }

	public bool get_allLettersShown() { }

	public bool get_anyLetterVisible() { }

	public AnimationRegion[] get_Appearances() { }

	public AnimationRegion[] get_Behaviors() { }

	public CharacterData[] get_Characters() { }

	public int get_CharactersCount() { }

	public ActionDatabase get_DatabaseActions() { }

	public AnimationsDatabase get_DatabaseAppearances() { }

	public AnimationsDatabase get_DatabaseBehaviors() { }

	public String[] get_DefaultAppearancesTags() { }

	public String[] get_DefaultBehaviorsTags() { }

	public String[] get_DefaultDisappearancesTags() { }

	public AnimationRegion[] get_Disappearances() { }

	public float get_effectIntensityMultiplier() { }

	public static bool get_effectsAppearancesEnabled() { }

	public static bool get_effectsBehaviorsEnabled() { }

	public EventMarker[] get_Events() { }

	public int get_firstVisibleCharacter() { }

	private bool get_hasText() { }

	public bool get_isResettingEffectsOnNewText() { }

	[CompilerGenerated]
	public CharacterData get_latestCharacterShown() { }

	public int get_maxVisibleCharacters() { }

	public MessageEvent get_onEvent() { }

	public StyleSheetScriptable get_StyleSheet() { }

	public string get_text() { }

	public string get_textFull() { }

	[CompilerGenerated]
	public string get_textWithoutAnyTag() { }

	[CompilerGenerated]
	public string get_textWithoutTextAnimTags() { }

	private TypewriterCore get_typewriter() { }

	public AnimationLoop get_updateMode() { }

	public WordInfo[] get_Words() { }

	public int get_WordsCount() { }

	protected abstract int GetCharactersCount() { }

	protected override TagParserBase[] GetExtraParsers() { }

	public abstract string GetOriginalTextFromSource() { }

	public abstract string GetStrippedTextFromSource() { }

	protected abstract bool HasChangedRenderingSettings() { }

	protected abstract bool HasChangedText(string strippedText) { }

	private bool IsCharacterAppearing(int i) { }

	protected abstract bool IsReady() { }

	private void LateUpdate() { }

	protected override void OnEnable() { }

	protected abstract void OnForceMeshUpdate() { }

	protected override void OnInitialized() { }

	protected abstract void PasteMeshToSource(CharacterData[] characters) { }

	private void ProcessAnimationRegions(AnimationRegion[] regions) { }

	[Obsolete("To restart TextAnimator's time, please use 'time.RestartTime()'. To skip appearances effects please set 'SetVisibilityEntireText(true, false)' instead")]
	public void ResetEffectsTime(bool skipAppearances) { }

	public void ResetState() { }

	public void ScheduleMeshRefresh() { }

	public void set_Actions(ActionMarker[] value) { }

	public void set_Appearances(AnimationRegion[] value) { }

	public void set_Behaviors(AnimationRegion[] value) { }

	public void set_DatabaseActions(ActionDatabase value) { }

	public void set_DatabaseAppearances(AnimationsDatabase value) { }

	public void set_DatabaseBehaviors(AnimationsDatabase value) { }

	public void set_DefaultAppearancesTags(String[] value) { }

	public void set_DefaultBehaviorsTags(String[] value) { }

	public void set_DefaultDisappearancesTags(String[] value) { }

	public void set_Disappearances(AnimationRegion[] value) { }

	public void set_effectIntensityMultiplier(float value) { }

	public void set_Events(EventMarker[] value) { }

	public void set_firstVisibleCharacter(int value) { }

	[CompilerGenerated]
	private void set_latestCharacterShown(CharacterData value) { }

	public void set_maxVisibleCharacters(int value) { }

	public void set_StyleSheet(StyleSheetScriptable value) { }

	public void set_textFull(string value) { }

	[CompilerGenerated]
	private void set_textWithoutAnyTag(string value) { }

	[CompilerGenerated]
	private void set_textWithoutTextAnimTags(string value) { }

	public void SetAppearancesActive(bool isCategoryEnabled) { }

	public void SetBehaviorsActive(bool isCategoryEnabled) { }

	public void SetText(string text) { }

	public void SetText(string text, bool hideText) { }

	public abstract void SetTextToSource(string text) { }

	private void SetTypewriterText(string text) { }

	public void SetVisibilityChar(int index, bool isVisible) { }

	public void SetVisibilityEntireText(bool isVisible, bool canPlayEffects = true) { }

	public void SetVisibilityWord(int index, bool isVisible) { }

	[Obsolete("Use SetVisibilityEntireText instead")]
	public void ShowAllCharacters(bool skipAppearanceEffects) { }

	public void SwapText(string text) { }

	[Obsolete("Events are not tied to TextAnimators anymore, but to their Typewriters. Please invoke 'TriggerRemainingEvents' on the Typewriter component instead.")]
	public void TriggerRemainingEvents() { }

	[Obsolete("Events are not tied to TextAnimators anymore, but to their related typewriters. Please invoke 'TriggerVisibleEvents' on the Typewriter component instead.")]
	public void TriggerVisibleEvents() { }

	private void TryInitializing() { }

	private void Update() { }

	[Obsolete("Use 'Animate' instead.")]
	public void UpdateEffects() { }

	private void UpdateUniformIntensity() { }

}

