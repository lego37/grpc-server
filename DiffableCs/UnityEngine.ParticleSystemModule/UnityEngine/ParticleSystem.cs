namespace UnityEngine;

[NativeHeader("Modules/ParticleSystem/ParticleSystem.h")]
[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemModulesScriptBindings.h")]
[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemScriptBindings.h")]
[NativeHeader("Modules/ParticleSystem/ParticleSystem.h")]
[NativeHeader("ParticleSystemScriptingClasses.h")]
[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemScriptBindings.h")]
[NativeHeader("Modules/ParticleSystem/ParticleSystemGeometryJob.h")]
[NativeHeader("ParticleSystemScriptingClasses.h")]
[RequireComponent(typeof(Transform))]
[UsedByNativeCode]
public sealed class ParticleSystem : Component
{
	internal struct EmitParams
	{
		[NativeName("particle")]
		private Particle m_Particle; //Field offset: 0x0
		[NativeName("positionSet")]
		private bool m_PositionSet; //Field offset: 0x84
		[NativeName("velocitySet")]
		private bool m_VelocitySet; //Field offset: 0x85
		[NativeName("axisOfRotationSet")]
		private bool m_AxisOfRotationSet; //Field offset: 0x86
		[NativeName("rotationSet")]
		private bool m_RotationSet; //Field offset: 0x87
		[NativeName("rotationalSpeedSet")]
		private bool m_AngularVelocitySet; //Field offset: 0x88
		[NativeName("startSizeSet")]
		private bool m_StartSizeSet; //Field offset: 0x89
		[NativeName("startColorSet")]
		private bool m_StartColorSet; //Field offset: 0x8A
		[NativeName("randomSeedSet")]
		private bool m_RandomSeedSet; //Field offset: 0x8B
		[NativeName("startLifetimeSet")]
		private bool m_StartLifetimeSet; //Field offset: 0x8C
		[NativeName("meshIndexSet")]
		private bool m_MeshIndexSet; //Field offset: 0x8D
		[NativeName("applyShapeToPosition")]
		private bool m_ApplyShapeToPosition; //Field offset: 0x8E

	}

	internal struct MainModule
	{
		internal ParticleSystem m_ParticleSystem; //Field offset: 0x0

		public float duration
		{
			 get { } //Length: 78
		}

		public bool loop
		{
			 get { } //Length: 78
		}

		public int maxParticles
		{
			 get { } //Length: 78
			[NativeThrows]
			 set { } //Length: 91
		}

		public bool playOnAwake
		{
			 get { } //Length: 78
		}

		public ParticleSystemScalingMode scalingMode
		{
			 get { } //Length: 78
			[NativeThrows]
			 set { } //Length: 91
		}

		public ParticleSystemSimulationSpace simulationSpace
		{
			 get { } //Length: 78
		}

		internal MainModule(ParticleSystem particleSystem) { }

		public float get_duration() { }

		private static float get_duration_Injected(ref MainModule _unity_self) { }

		public bool get_loop() { }

		private static bool get_loop_Injected(ref MainModule _unity_self) { }

		public int get_maxParticles() { }

		private static int get_maxParticles_Injected(ref MainModule _unity_self) { }

		public bool get_playOnAwake() { }

		private static bool get_playOnAwake_Injected(ref MainModule _unity_self) { }

		public ParticleSystemScalingMode get_scalingMode() { }

		private static ParticleSystemScalingMode get_scalingMode_Injected(ref MainModule _unity_self) { }

		public ParticleSystemSimulationSpace get_simulationSpace() { }

		private static ParticleSystemSimulationSpace get_simulationSpace_Injected(ref MainModule _unity_self) { }

		[NativeThrows]
		public void set_maxParticles(int value) { }

		private static void set_maxParticles_Injected(ref MainModule _unity_self, int value) { }

		[NativeThrows]
		public void set_scalingMode(ParticleSystemScalingMode value) { }

		private static void set_scalingMode_Injected(ref MainModule _unity_self, ParticleSystemScalingMode value) { }

	}

	[NativeType(CodegenOptions::Custom (1), "MonoMinMaxCurve", Header = "Runtime/Scripting/ScriptingCommonStructDefinitions.h")]
	internal struct MinMaxCurve
	{
		[SerializeField]
		private ParticleSystemCurveMode m_Mode; //Field offset: 0x0
		[SerializeField]
		private float m_CurveMultiplier; //Field offset: 0x4
		[SerializeField]
		private AnimationCurve m_CurveMin; //Field offset: 0x8
		[SerializeField]
		private AnimationCurve m_CurveMax; //Field offset: 0x10
		[SerializeField]
		private float m_ConstantMin; //Field offset: 0x18
		[SerializeField]
		private float m_ConstantMax; //Field offset: 0x1C

		public float constant
		{
			 get { } //Length: 8
		}

		public AnimationCurve curve
		{
			 get { } //Length: 7
		}

		public AnimationCurve curveMin
		{
			 get { } //Length: 7
		}

		public float get_constant() { }

		public AnimationCurve get_curve() { }

		public AnimationCurve get_curveMin() { }

	}

	[RequiredByNativeCode("particleSystemParticle", Optional = True)]
	internal struct Particle
	{
		private Vector3 m_Position; //Field offset: 0x0
		private Vector3 m_Velocity; //Field offset: 0xC
		private Vector3 m_AnimatedVelocity; //Field offset: 0x18
		private Vector3 m_InitialVelocity; //Field offset: 0x24
		private Vector3 m_AxisOfRotation; //Field offset: 0x30
		private Vector3 m_Rotation; //Field offset: 0x3C
		private Vector3 m_AngularVelocity; //Field offset: 0x48
		private Vector3 m_StartSize; //Field offset: 0x54
		private Color32 m_StartColor; //Field offset: 0x60
		private uint m_RandomSeed; //Field offset: 0x64
		private uint m_ParentRandomSeed; //Field offset: 0x68
		private float m_Lifetime; //Field offset: 0x6C
		private float m_StartLifetime; //Field offset: 0x70
		private int m_MeshIndex; //Field offset: 0x74
		private float m_EmitAccumulator0; //Field offset: 0x78
		private float m_EmitAccumulator1; //Field offset: 0x7C
		private uint m_Flags; //Field offset: 0x80

		public Vector3 angularVelocity3D
		{
			 set { } //Length: 82
		}

		[Obsolete("Please use Particle.remainingLifetime instead. (UnityUpgradable) -> UnityEngine.ParticleSystem/Particle.remainingLifetime", False)]
		public float lifetime
		{
			 set { } //Length: 6
		}

		public Vector3 position
		{
			 get { } //Length: 18
			 set { } //Length: 15
		}

		public uint randomSeed
		{
			 get { } //Length: 6
			 set { } //Length: 4
		}

		public float remainingLifetime
		{
			 get { } //Length: 8
			 set { } //Length: 6
		}

		public float rotation
		{
			 get { } //Length: 16
		}

		public Vector3 rotation3D
		{
			 get { } //Length: 78
			 set { } //Length: 82
		}

		public Color32 startColor
		{
			 set { } //Length: 4
		}

		public float startLifetime
		{
			 get { } //Length: 8
			 set { } //Length: 6
		}

		public float startSize
		{
			 set { } //Length: 33
		}

		public Vector3 velocity
		{
			 set { } //Length: 16
		}

		public Vector3 get_position() { }

		public uint get_randomSeed() { }

		public float get_remainingLifetime() { }

		public float get_rotation() { }

		public Vector3 get_rotation3D() { }

		public float get_startLifetime() { }

		public Color32 GetCurrentColor(ParticleSystem system) { }

		public float GetCurrentSize(ParticleSystem system) { }

		public void set_angularVelocity3D(Vector3 value) { }

		public void set_lifetime(float value) { }

		public void set_position(Vector3 value) { }

		public void set_randomSeed(uint value) { }

		public void set_remainingLifetime(float value) { }

		public void set_rotation3D(Vector3 value) { }

		public void set_startColor(Color32 value) { }

		public void set_startLifetime(float value) { }

		public void set_startSize(float value) { }

		public void set_velocity(Vector3 value) { }

	}

	internal struct SubEmittersModule
	{
		internal ParticleSystem m_ParticleSystem; //Field offset: 0x0

		public int subEmittersCount
		{
			 get { } //Length: 78
		}

		internal SubEmittersModule(ParticleSystem particleSystem) { }

		public int get_subEmittersCount() { }

		private static int get_subEmittersCount_Injected(ref SubEmittersModule _unity_self) { }

		[NativeThrows]
		public ParticleSystem GetSubEmitterSystem(int index) { }

		private static ParticleSystem GetSubEmitterSystem_Injected(ref SubEmittersModule _unity_self, int index) { }

	}

	internal struct TextureSheetAnimationModule
	{
		internal ParticleSystem m_ParticleSystem; //Field offset: 0x0

		public ParticleSystemAnimationType animation
		{
			 get { } //Length: 78
		}

		public int cycleCount
		{
			 get { } //Length: 78
		}

		public bool enabled
		{
			 get { } //Length: 78
		}

		public MinMaxCurve frameOverTime
		{
			 get { } //Length: 106
		}

		public int numTilesX
		{
			 get { } //Length: 78
		}

		public int numTilesY
		{
			 get { } //Length: 78
		}

		public int rowIndex
		{
			 get { } //Length: 78
		}

		public ParticleSystemAnimationRowMode rowMode
		{
			 get { } //Length: 78
		}

		internal TextureSheetAnimationModule(ParticleSystem particleSystem) { }

		public ParticleSystemAnimationType get_animation() { }

		private static ParticleSystemAnimationType get_animation_Injected(ref TextureSheetAnimationModule _unity_self) { }

		public int get_cycleCount() { }

		private static int get_cycleCount_Injected(ref TextureSheetAnimationModule _unity_self) { }

		public bool get_enabled() { }

		private static bool get_enabled_Injected(ref TextureSheetAnimationModule _unity_self) { }

		public MinMaxCurve get_frameOverTime() { }

		private static void get_frameOverTime_Injected(ref TextureSheetAnimationModule _unity_self, out MinMaxCurve ret) { }

		public int get_numTilesX() { }

		private static int get_numTilesX_Injected(ref TextureSheetAnimationModule _unity_self) { }

		public int get_numTilesY() { }

		private static int get_numTilesY_Injected(ref TextureSheetAnimationModule _unity_self) { }

		public int get_rowIndex() { }

		private static int get_rowIndex_Injected(ref TextureSheetAnimationModule _unity_self) { }

		public ParticleSystemAnimationRowMode get_rowMode() { }

		private static ParticleSystemAnimationRowMode get_rowMode_Injected(ref TextureSheetAnimationModule _unity_self) { }

	}


	public MainModule main
	{
		 get { } //Length: 91
	}

	public uint randomSeed
	{
		[NativeName("SyncJobs(false)->SetRandomSeed")]
		 set { } //Length: 91
	}

	public SubEmittersModule subEmitters
	{
		 get { } //Length: 91
	}

	public TextureSheetAnimationModule textureSheetAnimation
	{
		 get { } //Length: 91
	}

	public float time
	{
		[NativeName("SyncJobs(false)->GetSecPosition")]
		 get { } //Length: 78
		[NativeName("SyncJobs(false)->SetSecPosition")]
		 set { } //Length: 94
	}

	public bool useAutoRandomSeed
	{
		[NativeName("GetAutoRandomSeed")]
		 get { } //Length: 78
		[NativeName("SyncJobs(false)->SetAutoRandomSeed")]
		 set { } //Length: 93
	}

	public ParticleSystem() { }

	[Obsolete("Emit with specific parameters is deprecated. Pass a ParticleSystem.EmitParams parameter instead, which allows you to override some/all of the emission properties", False)]
	public void Emit(Vector3 position, Vector3 velocity, float size, float lifetime, Color32 color) { }

	[Obsolete("Emit with a single particle structure is deprecated. Pass a ParticleSystem.EmitParams parameter instead, which allows you to override some/all of the emission properties", False)]
	public void Emit(Particle particle) { }

	[NativeName("SyncJobs()->EmitParticlesExternal")]
	public void Emit(EmitParams emitParams, int count) { }

	[RequiredByNativeCode]
	public void Emit(int count) { }

	private void Emit_Injected(ref EmitParams emitParams, int count) { }

	[NativeName("SyncJobs()->Emit")]
	private void Emit_Internal(int count) { }

	[NativeName("SyncJobs()->EmitParticleExternal")]
	private void EmitOld_Internal(ref Particle particle) { }

	public MainModule get_main() { }

	public SubEmittersModule get_subEmitters() { }

	public TextureSheetAnimationModule get_textureSheetAnimation() { }

	[NativeName("SyncJobs(false)->GetSecPosition")]
	public float get_time() { }

	[NativeName("GetAutoRandomSeed")]
	public bool get_useAutoRandomSeed() { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::GetParticleCurrentColor", HasExplicitThis = True)]
	internal Color32 GetParticleCurrentColor(ref Particle particle) { }

	private void GetParticleCurrentColor_Injected(ref Particle particle, out Color32 ret) { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::GetParticleCurrentSize", HasExplicitThis = True)]
	internal float GetParticleCurrentSize(ref Particle particle) { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::GetParticles", HasExplicitThis = True, ThrowsException = True)]
	public int GetParticles(out Particle[] particles, int size, int offset) { }

	public int GetParticles(out Particle[] particles, int size) { }

	public int GetParticles(out Particle[] particles) { }

	public void Play() { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::Play", HasExplicitThis = True)]
	public void Play(bool withChildren) { }

	[NativeName("SyncJobs(false)->SetRandomSeed")]
	public void set_randomSeed(uint value) { }

	[NativeName("SyncJobs(false)->SetSecPosition")]
	public void set_time(float value) { }

	[NativeName("SyncJobs(false)->SetAutoRandomSeed")]
	public void set_useAutoRandomSeed(bool value) { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::Simulate", HasExplicitThis = True)]
	public void Simulate(float t, bool withChildren, bool restart, bool fixedTimeStep) { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::Stop", HasExplicitThis = True)]
	public void Stop(bool withChildren, ParticleSystemStopBehavior stopBehavior) { }

	public void Stop() { }

	public void Stop(bool withChildren) { }

}

