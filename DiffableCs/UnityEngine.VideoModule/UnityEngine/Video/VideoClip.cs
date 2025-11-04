namespace UnityEngine.Video;

[NativeHeader("Modules/Video/Public/VideoClip.h")]
[RequiredByNativeCode]
public sealed class VideoClip : object
{

	public ushort audioTrackCount
	{
		 get { } //Length: 78
	}

	public ulong frameCount
	{
		 get { } //Length: 78
	}

	public double frameRate
	{
		 get { } //Length: 78
	}

	public uint height
	{
		 get { } //Length: 78
	}

	[NativeName("Duration")]
	public double length
	{
		 get { } //Length: 78
	}

	public string originalPath
	{
		 get { } //Length: 78
	}

	public uint pixelAspectRatioDenominator
	{
		 get { } //Length: 78
	}

	public uint pixelAspectRatioNumerator
	{
		 get { } //Length: 78
	}

	public bool sRGB
	{
		[NativeName("IssRGB")]
		 get { } //Length: 78
	}

	public uint width
	{
		 get { } //Length: 78
	}

	private VideoClip() { }

	public ushort get_audioTrackCount() { }

	public ulong get_frameCount() { }

	public double get_frameRate() { }

	public uint get_height() { }

	public double get_length() { }

	public string get_originalPath() { }

	public uint get_pixelAspectRatioDenominator() { }

	public uint get_pixelAspectRatioNumerator() { }

	[NativeName("IssRGB")]
	public bool get_sRGB() { }

	public uint get_width() { }

	public ushort GetAudioChannelCount(ushort audioTrackIdx) { }

	public string GetAudioLanguage(ushort audioTrackIdx) { }

	public uint GetAudioSampleRate(ushort audioTrackIdx) { }

}

