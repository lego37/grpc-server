namespace Uncapped;

public class PIDController
{
	private const float MinSamplePeriodSeconds = 0,001; //Field offset: 0x0
	private float _currentOutput; //Field offset: 0x10
	private float _penultimateOutput; //Field offset: 0x14
	private float _antepenultimateOutput; //Field offset: 0x18
	private float _currentError; //Field offset: 0x1C
	private float _penultimateError; //Field offset: 0x20
	private float _antepenultimateError; //Field offset: 0x24
	private float _proportionalGain; //Field offset: 0x28
	private float _integralGain; //Field offset: 0x2C
	private float _derivativeGain; //Field offset: 0x30
	private float _derivativeFilterCoefficient; //Field offset: 0x34
	private float _minAllowedOutput; //Field offset: 0x38
	private float _maxAllowedOutput; //Field offset: 0x3C

	public PIDController(float proportionalGain, float integralGain, float derivativeGain, float derivativeFilterCoefficient, float minAllowedOutput, float maxAllowedOutput) { }

	public float Approach(float desiredOutputValue, float currentActualValue, float seconds) { }

}

