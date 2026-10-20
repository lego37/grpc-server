namespace Uncapped;

public static class AudioUtil
{

	public static float ConvertDecibelToGainMultiplier(float decibel) { }

	public static float ConvertPlayspeedMultipliterToSemitone(float playbackSpeedMultiplier) { }

	public static float ConvertSemitoneToPlayspeedMultiplier(float semitones) { }

	public static float DecibelToSliderRange(float decibelMinValue, float decibelMaxValue, float decibelDefaultValue, float decibelCurrentValue, float sliderMinValue = -1, float sliderMaxValue = 1, float transferCurve = 0,75) { }

	public static float DecibelToSliderTransferFunctionCurvature(float realValue, float curveFactor, float minValue = -96) { }

	public static float FloatToMilliseconds(float input) { }

	public static AnimationCurve Logarithmic(float timeStart, float timeEnd, float logBase) { }

	public static float LogarithmicValue(float distance, float minDistance, float rolloffScale) { }

	public static float SliderRangeToDecible(float sliderValue, float decibelMinValue, float decibelMaxValue, float decibelDefaultValue, float sliderMinValue = -1, float sliderMaxValue = 1, float transferCurve = 0,75) { }

	public static float SliderToDecibelTransferFunctionCurvature(float sliderValue, float curveFactor, float minValue = -96) { }

}

