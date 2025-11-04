namespace BugsnagUnity.Payload;

[Nullable(0)]
[NullableContext(2)]
public class App : PayloadContainer, IApp
{
	[Nullable(1)]
	private const string BINARY_ARCH_KEY = "binaryArch"; //Field offset: 0x0
	[Nullable(1)]
	private const string BUILD_UUID_KEY = "buildUuid"; //Field offset: 0x0
	[Nullable(1)]
	private const string BUNDLE_VERSION_KEY = "bundleVersion"; //Field offset: 0x0
	[Nullable(1)]
	private const string CODE_BUNDLE_ID = "codeBundleId"; //Field offset: 0x0
	[Nullable(1)]
	private const string DSYM_UUID_KEY = "dsymUuid"; //Field offset: 0x0
	[Nullable(1)]
	private const string ID_KEY = "id"; //Field offset: 0x0
	[Nullable(1)]
	private const string RELEASESTAGE_KEY = "releaseStage"; //Field offset: 0x0
	[Nullable(1)]
	private const string TYPE_KEY = "type"; //Field offset: 0x0
	[Nullable(1)]
	private const string VERSION_KEY = "version"; //Field offset: 0x0
	[Nullable(1)]
	private const string VERSION_CODE_KEY = "versionCode"; //Field offset: 0x0

	public override string BinaryArch
	{
		 get { } //Length: 117
		 set { } //Length: 131
	}

	public override string BuildUuid
	{
		 get { } //Length: 117
		 set { } //Length: 131
	}

	public override string BundleVersion
	{
		 get { } //Length: 117
		 set { } //Length: 131
	}

	public override string CodeBundleId
	{
		 get { } //Length: 117
		 set { } //Length: 131
	}

	public override string DsymUuid
	{
		 get { } //Length: 117
		 set { } //Length: 131
	}

	public override string Id
	{
		 get { } //Length: 117
		 set { } //Length: 131
	}

	public override string ReleaseStage
	{
		 get { } //Length: 117
		 set { } //Length: 131
	}

	public override string Type
	{
		 get { } //Length: 117
		 set { } //Length: 131
	}

	public override string Version
	{
		 get { } //Length: 117
		 set { } //Length: 131
	}

	public override Nullable<Int32> VersionCode
	{
		 get { } //Length: 246
		 set { } //Length: 173
	}

	[NullableContext(1)]
	internal App(Dictionary<String, Object> cachedData) { }

	[NullableContext(1)]
	internal App(Configuration configuration) { }

	public override string get_BinaryArch() { }

	public override string get_BuildUuid() { }

	public override string get_BundleVersion() { }

	public override string get_CodeBundleId() { }

	public override string get_DsymUuid() { }

	public override string get_Id() { }

	public override string get_ReleaseStage() { }

	public override string get_Type() { }

	public override string get_Version() { }

	public override Nullable<Int32> get_VersionCode() { }

	[NullableContext(1)]
	private string GetAppType(Configuration configuration) { }

	public override void set_BinaryArch(string value) { }

	public override void set_BuildUuid(string value) { }

	public override void set_BundleVersion(string value) { }

	public override void set_CodeBundleId(string value) { }

	public override void set_DsymUuid(string value) { }

	public override void set_Id(string value) { }

	public override void set_ReleaseStage(string value) { }

	public override void set_Type(string value) { }

	public override void set_Version(string value) { }

	public override void set_VersionCode(Nullable<Int32> value) { }

}

