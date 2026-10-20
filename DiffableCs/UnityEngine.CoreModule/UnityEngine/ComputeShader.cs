namespace UnityEngine;

[NativeHeader("Runtime/Shaders/ComputeShader.h")]
[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[UsedByNativeCode]
public sealed class ComputeShader : object
{

	public LocalKeyword[] enabledKeywords
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	public LocalKeywordSpace keywordSpace
	{
		 get { } //Length: 97
	}

	public String[] shaderKeywords
	{
		 get { } //Length: 78
		 set { } //Length: 93
	}

	private ComputeShader() { }

	[FreeFunction("ComputeShaderScripting::DisableKeyword", HasExplicitThis = True)]
	public void DisableKeyword(string keyword) { }

	public void DisableKeyword(in LocalKeyword keyword) { }

	[FreeFunction("ComputeShaderScripting::DisableKeyword", HasExplicitThis = True)]
	private void DisableLocalKeyword(LocalKeyword keyword) { }

	private void DisableLocalKeyword_Injected(ref LocalKeyword keyword) { }

	[NativeName("DispatchComputeShader")]
	public void Dispatch(int kernelIndex, int threadGroupsX, int threadGroupsY, int threadGroupsZ) { }

	[ExcludeFromDocs]
	public void DispatchIndirect(int kernelIndex, GraphicsBuffer argsBuffer) { }

	public void DispatchIndirect(int kernelIndex, GraphicsBuffer argsBuffer, uint argsOffset) { }

	[ExcludeFromDocs]
	public void DispatchIndirect(int kernelIndex, ComputeBuffer argsBuffer) { }

	public void DispatchIndirect(int kernelIndex, ComputeBuffer argsBuffer, uint argsOffset) { }

	public void EnableKeyword(in LocalKeyword keyword) { }

	[FreeFunction("ComputeShaderScripting::EnableKeyword", HasExplicitThis = True)]
	public void EnableKeyword(string keyword) { }

	[FreeFunction("ComputeShaderScripting::EnableKeyword", HasExplicitThis = True)]
	private void EnableLocalKeyword(LocalKeyword keyword) { }

	private void EnableLocalKeyword_Injected(ref LocalKeyword keyword) { }

	[NativeMethod(Name = "ComputeShaderScripting::FindKernel", HasExplicitThis = True, IsFreeFunction = True, ThrowsException = True)]
	[RequiredByNativeCode]
	public int FindKernel(string name) { }

	public LocalKeyword[] get_enabledKeywords() { }

	public LocalKeywordSpace get_keywordSpace() { }

	private void get_keywordSpace_Injected(out LocalKeywordSpace ret) { }

	public String[] get_shaderKeywords() { }

	[FreeFunction("ComputeShaderScripting::GetEnabledKeywords", HasExplicitThis = True)]
	private LocalKeyword[] GetEnabledKeywords() { }

	[NativeMethod(Name = "ComputeShaderScripting::GetKernelThreadGroupSizes", HasExplicitThis = True, IsFreeFunction = True, ThrowsException = True)]
	public void GetKernelThreadGroupSizes(int kernelIndex, out uint x, out uint y, out uint z) { }

	[FreeFunction("ComputeShaderScripting::GetShaderKeywords", HasExplicitThis = True)]
	private String[] GetShaderKeywords() { }

	[FreeFunction(Name = "ComputeShaderScripting::HasKernel", HasExplicitThis = True)]
	public bool HasKernel(string name) { }

	[FreeFunction(Name = "ComputeShaderScripting::DispatchIndirect", HasExplicitThis = True)]
	private void Internal_DispatchIndirect(int kernelIndex, ComputeBuffer argsBuffer, uint argsOffset) { }

	[FreeFunction(Name = "ComputeShaderScripting::DispatchIndirect", HasExplicitThis = True)]
	private void Internal_DispatchIndirectGraphicsBuffer(int kernelIndex, GraphicsBuffer argsBuffer, uint argsOffset) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetBuffer", HasExplicitThis = True)]
	private void Internal_SetBuffer(int kernelIndex, int nameID, ComputeBuffer buffer) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetBuffer", HasExplicitThis = True)]
	private void Internal_SetGraphicsBuffer(int kernelIndex, int nameID, GraphicsBuffer buffer) { }

	public bool IsKeywordEnabled(in LocalKeyword keyword) { }

	[FreeFunction("ComputeShaderScripting::IsKeywordEnabled", HasExplicitThis = True)]
	public bool IsKeywordEnabled(string keyword) { }

	[FreeFunction("ComputeShaderScripting::IsKeywordEnabled", HasExplicitThis = True)]
	private bool IsLocalKeywordEnabled(LocalKeyword keyword) { }

	private bool IsLocalKeywordEnabled_Injected(ref LocalKeyword keyword) { }

	[FreeFunction("ComputeShaderScripting::IsSupported", HasExplicitThis = True)]
	public bool IsSupported(int kernelIndex) { }

	public void set_enabledKeywords(LocalKeyword[] value) { }

	public void set_shaderKeywords(String[] value) { }

	public void SetBool(int nameID, bool val) { }

	public void SetBool(string name, bool val) { }

	public void SetBuffer(int kernelIndex, int nameID, ComputeBuffer buffer) { }

	public void SetBuffer(int kernelIndex, string name, GraphicsBuffer buffer) { }

	public void SetBuffer(int kernelIndex, string name, ComputeBuffer buffer) { }

	public void SetBuffer(int kernelIndex, int nameID, GraphicsBuffer buffer) { }

	public void SetConstantBuffer(string name, GraphicsBuffer buffer, int offset, int size) { }

	public void SetConstantBuffer(int nameID, GraphicsBuffer buffer, int offset, int size) { }

	public void SetConstantBuffer(string name, ComputeBuffer buffer, int offset, int size) { }

	public void SetConstantBuffer(int nameID, ComputeBuffer buffer, int offset, int size) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetConstantBuffer", HasExplicitThis = True)]
	private void SetConstantComputeBuffer(int nameID, ComputeBuffer buffer, int offset, int size) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetConstantBuffer", HasExplicitThis = True)]
	private void SetConstantGraphicsBuffer(int nameID, GraphicsBuffer buffer, int offset, int size) { }

	[FreeFunction("ComputeShaderScripting::SetEnabledKeywords", HasExplicitThis = True)]
	private void SetEnabledKeywords(LocalKeyword[] keywords) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetValue<float>", HasExplicitThis = True)]
	public void SetFloat(int nameID, float val) { }

	public void SetFloat(string name, float val) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetArray<float>", HasExplicitThis = True)]
	private void SetFloatArray(int nameID, Single[] values) { }

	public void SetFloats(string name, Single[] values) { }

	public void SetFloats(int nameID, Single[] values) { }

	public void SetInt(string name, int val) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetValue<int>", HasExplicitThis = True)]
	public void SetInt(int nameID, int val) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetArray<int>", HasExplicitThis = True)]
	private void SetIntArray(int nameID, Int32[] values) { }

	public void SetInts(string name, Int32[] values) { }

	public void SetInts(int nameID, Int32[] values) { }

	public void SetKeyword(in LocalKeyword keyword, bool value) { }

	[FreeFunction("ComputeShaderScripting::SetKeyword", HasExplicitThis = True)]
	private void SetLocalKeyword(LocalKeyword keyword, bool value) { }

	private void SetLocalKeyword_Injected(ref LocalKeyword keyword, bool value) { }

	public void SetMatrix(string name, Matrix4x4 val) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetValue<Matrix4x4f>", HasExplicitThis = True)]
	public void SetMatrix(int nameID, Matrix4x4 val) { }

	private void SetMatrix_Injected(int nameID, ref Matrix4x4 val) { }

	public void SetMatrixArray(string name, Matrix4x4[] values) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetArray<Matrix4x4f>", HasExplicitThis = True)]
	public void SetMatrixArray(int nameID, Matrix4x4[] values) { }

	[NativeMethod(Name = "ComputeShaderScripting::SetRenderTexture", HasExplicitThis = True, IsFreeFunction = True, ThrowsException = True)]
	private void SetRenderTexture(int kernelIndex, int nameID, RenderTexture texture, int mipLevel, RenderTextureSubElement element) { }

	[FreeFunction("ComputeShaderScripting::SetShaderKeywords", HasExplicitThis = True)]
	private void SetShaderKeywords(String[] names) { }

	public void SetTexture(int kernelIndex, int nameID, Texture texture) { }

	[NativeMethod(Name = "ComputeShaderScripting::SetTexture", HasExplicitThis = True, IsFreeFunction = True, ThrowsException = True)]
	public void SetTexture(int kernelIndex, int nameID, Texture texture, int mipLevel) { }

	public void SetTexture(int kernelIndex, string name, RenderTexture texture, int mipLevel, RenderTextureSubElement element) { }

	public void SetTexture(int kernelIndex, int nameID, RenderTexture texture, int mipLevel, RenderTextureSubElement element) { }

	public void SetTexture(int kernelIndex, string name, Texture texture, int mipLevel) { }

	public void SetTexture(int kernelIndex, string name, Texture texture) { }

	[NativeMethod(Name = "ComputeShaderScripting::SetTextureFromGlobal", HasExplicitThis = True, IsFreeFunction = True, ThrowsException = True)]
	public void SetTextureFromGlobal(int kernelIndex, int nameID, int globalTextureNameID) { }

	public void SetTextureFromGlobal(int kernelIndex, string name, string globalTextureName) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetValue<Vector4f>", HasExplicitThis = True)]
	public void SetVector(int nameID, Vector4 val) { }

	public void SetVector(string name, Vector4 val) { }

	private void SetVector_Injected(int nameID, ref Vector4 val) { }

	[FreeFunction(Name = "ComputeShaderScripting::SetArray<Vector4f>", HasExplicitThis = True)]
	public void SetVectorArray(int nameID, Vector4[] values) { }

	public void SetVectorArray(string name, Vector4[] values) { }

}

