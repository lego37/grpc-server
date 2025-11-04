namespace UnityEngine.Rendering.HighDefinition;

internal static class AxFAPI
{
	private const string kIntPropAsFloatSuffix = "F"; //Field offset: 0x0
	private const string kMappingMode = "_MappingMode"; //Field offset: 0x0
	private const string kAxF_BRDFType = "_AxF_BRDFType"; //Field offset: 0x0
	private const string kCarPaint2_FlakeNumThetaI = "_CarPaint2_FlakeNumThetaI"; //Field offset: 0x0
	private const string kCarPaint2_FlakeNumThetaF = "_CarPaint2_FlakeNumThetaF"; //Field offset: 0x0
	private const string kCarPaint2_FlakeMaxThetaI = "_CarPaint2_FlakeMaxThetaI"; //Field offset: 0x0
	private const string kSVBRDF_BRDFVariants_BlinnType = "_SVBRDF_BRDFVariants_BlinnType"; //Field offset: 0x0
	private const string kMappingMask = "_MappingMask"; //Field offset: 0x0
	private const string kSVBRDF_BRDFVariants_WardType = "_SVBRDF_BRDFVariants_WardType"; //Field offset: 0x0
	private const string kSVBRDF_BRDFType_SpecularType = "_SVBRDF_BRDFType_SpecularType"; //Field offset: 0x0
	private const string kSVBRDF_BRDFType_DiffuseType = "_SVBRDF_BRDFType_DiffuseType"; //Field offset: 0x0
	private const string kSVBRDF_BRDFVariants = "_SVBRDF_BRDFVariants"; //Field offset: 0x0
	private const string kSVBRDF_BRDFType = "_SVBRDF_BRDFType"; //Field offset: 0x0
	private const string kFlagsB = "_FlagsB"; //Field offset: 0x0
	private const string kFlags = "_Flags"; //Field offset: 0x0
	private const string kSVBRDF_BRDFVariants_FresnelType = "_SVBRDF_BRDFVariants_FresnelType"; //Field offset: 0x0
	private const string kPlanarSpace = "_PlanarSpace"; //Field offset: 0x0

	public static Vector4 AxFMappingModeToMask(AxFMappingMode mappingMode) { }

	public static void ValidateMaterial(Material material) { }

}

