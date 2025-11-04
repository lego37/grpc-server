namespace Doozy.Runtime.Reactor.Reactions;

public class ColorTargetReaction : ColorReaction
{
	[CompilerGenerated]
	private ReactorColorTarget <colorTarget>k__BackingField; //Field offset: 0x150
	[SerializeField]
	private bool Enabled; //Field offset: 0x158
	[SerializeField]
	private Color StartColor; //Field offset: 0x15C
	[SerializeField]
	private ReferenceValue FromReferenceValue; //Field offset: 0x16C
	[SerializeField]
	private ReferenceValue ToReferenceValue; //Field offset: 0x170
	[SerializeField]
	private Color FromCustomValue; //Field offset: 0x174
	[SerializeField]
	private Color ToCustomValue; //Field offset: 0x184
	[SerializeField]
	private float FromHueOffset; //Field offset: 0x194
	[SerializeField]
	private float ToHueOffset; //Field offset: 0x198
	[SerializeField]
	private float FromSaturationOffset; //Field offset: 0x19C
	[SerializeField]
	private float ToSaturationOffset; //Field offset: 0x1A0
	[SerializeField]
	private float FromLightnessOffset; //Field offset: 0x1A4
	[SerializeField]
	private float ToLightnessOffset; //Field offset: 0x1A8
	[SerializeField]
	private float FromAlphaOffset; //Field offset: 0x1AC
	[SerializeField]
	private float ToAlphaOffset; //Field offset: 0x1B0

	public private ReactorColorTarget colorTarget
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public Color currentColor
	{
		 get { } //Length: 65
		 set { } //Length: 55
	}

	public bool enabled
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public float fromAlphaOffset
	{
		 get { } //Length: 9
		 set { } //Length: 44
	}

	public Color fromCustomValue
	{
		 get { } //Length: 14
		 set { } //Length: 11
	}

	public float fromHueOffset
	{
		 get { } //Length: 9
		 set { } //Length: 44
	}

	public float fromLightnessOffset
	{
		 get { } //Length: 9
		 set { } //Length: 44
	}

	public ReferenceValue fromReferenceValue
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public float fromSaturationOffset
	{
		 get { } //Length: 9
		 set { } //Length: 44
	}

	public Color startColor
	{
		 get { } //Length: 14
		 set { } //Length: 11
	}

	public float toAlphaOffset
	{
		 get { } //Length: 9
		 set { } //Length: 44
	}

	public Color toCustomValue
	{
		 get { } //Length: 14
		 set { } //Length: 11
	}

	public float toHueOffset
	{
		 get { } //Length: 9
		 set { } //Length: 44
	}

	public float toLightnessOffset
	{
		 get { } //Length: 9
		 set { } //Length: 44
	}

	public ReferenceValue toReferenceValue
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	public float toSaturationOffset
	{
		 get { } //Length: 9
		 set { } //Length: 44
	}

	public ColorTargetReaction() { }

	[CompilerGenerated]
	private Color <SetTarget>b__64_0() { }

	[CompilerGenerated]
	private void <SetTarget>b__64_1(Color value) { }

	[CompilerGenerated]
	public ReactorColorTarget get_colorTarget() { }

	public Color get_currentColor() { }

	public bool get_enabled() { }

	public float get_fromAlphaOffset() { }

	public Color get_fromCustomValue() { }

	public float get_fromHueOffset() { }

	public float get_fromLightnessOffset() { }

	public ReferenceValue get_fromReferenceValue() { }

	public float get_fromSaturationOffset() { }

	public Color get_startColor() { }

	public float get_toAlphaOffset() { }

	public Color get_toCustomValue() { }

	public float get_toHueOffset() { }

	public float get_toLightnessOffset() { }

	public ReferenceValue get_toReferenceValue() { }

	public float get_toSaturationOffset() { }

	public Color GetValue(ReferenceValue referenceValue, Color refStartValue, Color refCurrentValue, Color refCustomValue, float hueOffset, float saturationOffset, float lightnessOffset, float alphaOffset) { }

	public virtual void Play(bool inReverse = false) { }

	public virtual void PlayFromProgress(float fromProgress) { }

	public virtual void Reset() { }

	[CompilerGenerated]
	private void set_colorTarget(ReactorColorTarget value) { }

	public void set_currentColor(Color value) { }

	public void set_enabled(bool value) { }

	public void set_fromAlphaOffset(float value) { }

	public void set_fromCustomValue(Color value) { }

	public void set_fromHueOffset(float value) { }

	public void set_fromLightnessOffset(float value) { }

	public void set_fromReferenceValue(ReferenceValue value) { }

	public void set_fromSaturationOffset(float value) { }

	public void set_startColor(Color value) { }

	public void set_toAlphaOffset(float value) { }

	public void set_toCustomValue(Color value) { }

	public void set_toHueOffset(float value) { }

	public void set_toLightnessOffset(float value) { }

	public void set_toReferenceValue(ReferenceValue value) { }

	public void set_toSaturationOffset(float value) { }

	public virtual void SetProgressAt(float targetProgress) { }

	public ColorTargetReaction SetTarget(ReactorColorTarget target) { }

	public void UpdateValues() { }

}

