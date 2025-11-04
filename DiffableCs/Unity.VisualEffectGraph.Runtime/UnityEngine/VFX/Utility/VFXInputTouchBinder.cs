namespace UnityEngine.VFX.Utility;

[AddComponentMenu("VFX/Property Binders/Input Touch Binder")]
[VFXBinder("Input/Touch")]
internal class VFXInputTouchBinder : VFXBinderBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<TouchControl, Boolean> <>9__20_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <GetTouchCount>b__20_0(TouchControl t) { }

	}

	[FormerlySerializedAs("m_TouchEnabledParameter")]
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"System.Boolean"}])]
	protected ExposedProperty m_TouchEnabledProperty; //Field offset: 0x28
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"UnityEditor.VFX.Position", "UnityEngine.Vector3"}])]
	protected ExposedProperty m_Parameter; //Field offset: 0x30
	[SerializeField]
	[VFXPropertyBinding(new IL2CPP_TYPE_STRING[] {"UnityEngine.Vector3"}])]
	protected ExposedProperty m_VelocityParameter; //Field offset: 0x38
	public int TouchIndex; //Field offset: 0x40
	public Camera Target; //Field offset: 0x48
	public float Distance; //Field offset: 0x50
	public bool SetVelocity; //Field offset: 0x54
	private Vector3 m_PreviousPosition; //Field offset: 0x58
	private bool m_PreviousTouch; //Field offset: 0x64

	public string Parameter
	{
		 get { } //Length: 27
		 set { } //Length: 103
	}

	public string TouchEnabledProperty
	{
		 get { } //Length: 27
		 set { } //Length: 103
	}

	public string VelocityParameter
	{
		 get { } //Length: 27
		 set { } //Length: 103
	}

	public VFXInputTouchBinder() { }

	public string get_Parameter() { }

	public string get_TouchEnabledProperty() { }

	public string get_VelocityParameter() { }

	private int GetTouchCount() { }

	private Vector2 GetTouchPosition(int touchIndex) { }

	public virtual bool IsValid(VisualEffect component) { }

	public void set_Parameter(string value) { }

	public void set_TouchEnabledProperty(string value) { }

	public void set_VelocityParameter(string value) { }

	public virtual string ToString() { }

	public virtual void UpdateBinding(VisualEffect component) { }

}

