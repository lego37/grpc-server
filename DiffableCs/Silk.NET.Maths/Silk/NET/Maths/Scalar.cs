namespace Silk.NET.Maths;

public static class Scalar
{
	internal const MethodImplOptions MaxOpt = 768; //Field offset: 0x0
	[Nullable(1)]
	private static UInt64[] __two_to_jby64; //Field offset: 0x0
	[Nullable(1)]
	private static UInt32[] _logTblLookup; //Field offset: 0x8
	[Nullable(1)]
	private static readonly Int64[] _piBits; //Field offset: 0x10

	public static bool IsHardwareAccelerated
	{
		 get { } //Length: 3
	}

	private static Scalar() { }

	[CompilerGenerated]
	internal static T <Abs>g__Byte|36_3(T x) { }

	[CompilerGenerated]
	internal static T <Abs>g__Decimal|36_10(T x) { }

	[CompilerGenerated]
	internal static T <Abs>g__Double|36_1(T x) { }

	[CompilerGenerated]
	internal static T <Abs>g__Float|36_0(T x) { }

	[CompilerGenerated]
	internal static T <Abs>g__Int|36_4(T x) { }

	[CompilerGenerated]
	internal static T <Abs>g__Long|36_6(T x) { }

	[CompilerGenerated]
	internal static T <Abs>g__SByte|36_2(T x) { }

	[CompilerGenerated]
	internal static T <Abs>g__Short|36_8(T x) { }

	[CompilerGenerated]
	internal static T <Abs>g__UInt|36_5(T x) { }

	[CompilerGenerated]
	internal static T <Abs>g__ULong|36_7(T x) { }

	[CompilerGenerated]
	internal static T <Abs>g__UShort|36_9(T x) { }

	[CompilerGenerated]
	internal static T <Acos>g__Byte|37_3(T x) { }

	[CompilerGenerated]
	internal static T <Acos>g__Decimal|37_10(T x) { }

	[CompilerGenerated]
	internal static T <Acos>g__Double|37_1(T x) { }

	[CompilerGenerated]
	internal static T <Acos>g__Float|37_0(T x) { }

	[CompilerGenerated]
	internal static T <Acos>g__Int|37_4(T x) { }

	[CompilerGenerated]
	internal static T <Acos>g__Long|37_6(T x) { }

	[CompilerGenerated]
	internal static T <Acos>g__SByte|37_2(T x) { }

	[CompilerGenerated]
	internal static T <Acos>g__Short|37_8(T x) { }

	[CompilerGenerated]
	internal static T <Acos>g__UInt|37_5(T x) { }

	[CompilerGenerated]
	internal static T <Acos>g__ULong|37_7(T x) { }

	[CompilerGenerated]
	internal static T <Acos>g__UShort|37_9(T x) { }

	[CompilerGenerated]
	internal static T <Acosh>g__Byte|38_3(T x) { }

	[CompilerGenerated]
	internal static T <Acosh>g__Decimal|38_10(T x) { }

	[CompilerGenerated]
	internal static T <Acosh>g__Double|38_1(T x) { }

	[CompilerGenerated]
	internal static T <Acosh>g__Float|38_0(T x) { }

	[CompilerGenerated]
	internal static T <Acosh>g__Int|38_4(T x) { }

	[CompilerGenerated]
	internal static T <Acosh>g__Long|38_6(T x) { }

	[CompilerGenerated]
	internal static T <Acosh>g__SByte|38_2(T x) { }

	[CompilerGenerated]
	internal static T <Acosh>g__Short|38_8(T x) { }

	[CompilerGenerated]
	internal static T <Acosh>g__UInt|38_5(T x) { }

	[CompilerGenerated]
	internal static T <Acosh>g__ULong|38_7(T x) { }

	[CompilerGenerated]
	internal static T <Acosh>g__UShort|38_9(T x) { }

	[CompilerGenerated]
	internal static T <Add>g__Byte|22_4(T left, T right) { }

	[CompilerGenerated]
	internal static T <Add>g__Decimal|22_2(T left, T right) { }

	[CompilerGenerated]
	internal static T <Add>g__Double|22_1(T left, T right) { }

	[CompilerGenerated]
	internal static T <Add>g__Float|22_0(T left, T right) { }

	[CompilerGenerated]
	internal static T <Add>g__Int|22_7(T left, T right) { }

	[CompilerGenerated]
	internal static T <Add>g__Long|22_9(T left, T right) { }

	[CompilerGenerated]
	internal static T <Add>g__SByte|22_3(T left, T right) { }

	[CompilerGenerated]
	internal static T <Add>g__Short|22_5(T left, T right) { }

	[CompilerGenerated]
	internal static T <Add>g__UInt|22_8(T left, T right) { }

	[CompilerGenerated]
	internal static T <Add>g__ULong|22_10(T left, T right) { }

	[CompilerGenerated]
	internal static T <Add>g__UShort|22_6(T left, T right) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromByteToByte|0_64(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromByteToDecimal|0_62(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromByteToDouble|0_61(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromByteToFloat|0_60(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromByteToHalf|0_59(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromByteToInt|0_67(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromByteToLong|0_69(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromByteToSbyte|0_63(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromByteToShort|0_65(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromByteToUint|0_68(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromByteToUlong|0_70(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromByteToUshort|0_66(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDecimalToByte|0_40(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDecimalToDecimal|0_38(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDecimalToDouble|0_37(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDecimalToFloat|0_36(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDecimalToHalf|0_35(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDecimalToInt|0_43(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDecimalToLong|0_45(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDecimalToSbyte|0_39(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDecimalToShort|0_41(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDecimalToUint|0_44(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDecimalToUlong|0_46(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDecimalToUshort|0_42(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDoubleToByte|0_28(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDoubleToDecimal|0_26(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDoubleToDouble|0_25(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDoubleToFloat|0_24(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDoubleToHalf|0_23(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDoubleToInt|0_31(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDoubleToLong|0_33(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDoubleToSbyte|0_27(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDoubleToShort|0_29(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDoubleToUint|0_32(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDoubleToUlong|0_34(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromDoubleToUshort|0_30(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromFloatToByte|0_16(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromFloatToDecimal|0_14(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromFloatToDouble|0_13(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromFloatToFloat|0_12(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromFloatToHalf|0_11(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromFloatToInt|0_19(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromFloatToLong|0_21(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromFloatToSbyte|0_15(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromFloatToShort|0_17(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromFloatToUint|0_20(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromFloatToUlong|0_22(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromFloatToUshort|0_18(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromHalfToByte|0_4(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromHalfToDecimal|0_2(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromHalfToDouble|0_1(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromHalfToFloat|0_0(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromHalfToInt|0_7(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromHalfToLong|0_9(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromHalfToSbyte|0_3(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromHalfToShort|0_5(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromHalfToUint|0_8(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromHalfToUlong|0_10(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromHalfToUshort|0_6(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromIntToByte|0_100(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromIntToDecimal|0_98(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromIntToDouble|0_97(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromIntToFloat|0_96(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromIntToHalf|0_95(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromIntToInt|0_103(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromIntToLong|0_105(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromIntToSbyte|0_99(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromIntToShort|0_101(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromIntToUint|0_104(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromIntToUlong|0_106(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromIntToUshort|0_102(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromLongToByte|0_124(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromLongToDecimal|0_122(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromLongToDouble|0_121(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromLongToFloat|0_120(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromLongToHalf|0_119(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromLongToInt|0_127(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromLongToLong|0_129(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromLongToSbyte|0_123(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromLongToShort|0_125(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromLongToUint|0_128(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromLongToUlong|0_130(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromLongToUshort|0_126(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromSbyteToByte|0_52(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromSbyteToDecimal|0_50(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromSbyteToDouble|0_49(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromSbyteToFloat|0_48(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromSbyteToHalf|0_47(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromSbyteToInt|0_55(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromSbyteToLong|0_57(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromSbyteToSbyte|0_51(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromSbyteToShort|0_53(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromSbyteToUint|0_56(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromSbyteToUlong|0_58(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromSbyteToUshort|0_54(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromShortToByte|0_76(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromShortToDecimal|0_74(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromShortToDouble|0_73(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromShortToFloat|0_72(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromShortToHalf|0_71(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromShortToInt|0_79(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromShortToLong|0_81(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromShortToSbyte|0_75(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromShortToShort|0_77(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromShortToUint|0_80(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromShortToUlong|0_82(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromShortToUshort|0_78(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUintToByte|0_112(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUintToDecimal|0_110(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUintToDouble|0_109(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUintToFloat|0_108(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUintToHalf|0_107(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUintToInt|0_115(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUintToLong|0_117(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUintToSbyte|0_111(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUintToShort|0_113(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUintToUint|0_116(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUintToUlong|0_118(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUintToUshort|0_114(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUlongToByte|0_136(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUlongToDecimal|0_134(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUlongToDouble|0_133(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUlongToFloat|0_132(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUlongToHalf|0_131(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUlongToInt|0_139(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUlongToLong|0_141(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUlongToSbyte|0_135(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUlongToShort|0_137(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUlongToUint|0_140(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUlongToUlong|0_142(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUlongToUshort|0_138(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUshortToByte|0_88(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUshortToDecimal|0_86(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUshortToDouble|0_85(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUshortToFloat|0_84(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUshortToHalf|0_83(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUshortToInt|0_91(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUshortToLong|0_93(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUshortToSbyte|0_87(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUshortToShort|0_89(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUshortToUint|0_92(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUshortToUlong|0_94(TFrom val) { }

	[CompilerGenerated]
	internal static TTo <As>g__FromUshortToUshort|0_90(TFrom val) { }

	[CompilerGenerated]
	internal static T <Asin>g__Byte|39_3(T x) { }

	[CompilerGenerated]
	internal static T <Asin>g__Decimal|39_10(T x) { }

	[CompilerGenerated]
	internal static T <Asin>g__Double|39_1(T x) { }

	[CompilerGenerated]
	internal static T <Asin>g__Float|39_0(T x) { }

	[CompilerGenerated]
	internal static T <Asin>g__Int|39_4(T x) { }

	[CompilerGenerated]
	internal static T <Asin>g__Long|39_6(T x) { }

	[CompilerGenerated]
	internal static T <Asin>g__SByte|39_2(T x) { }

	[CompilerGenerated]
	internal static T <Asin>g__Short|39_8(T x) { }

	[CompilerGenerated]
	internal static T <Asin>g__UInt|39_5(T x) { }

	[CompilerGenerated]
	internal static T <Asin>g__ULong|39_7(T x) { }

	[CompilerGenerated]
	internal static T <Asin>g__UShort|39_9(T x) { }

	[CompilerGenerated]
	internal static T <Asinh>g__Byte|40_3(T x) { }

	[CompilerGenerated]
	internal static T <Asinh>g__Decimal|40_10(T x) { }

	[CompilerGenerated]
	internal static T <Asinh>g__Double|40_1(T x) { }

	[CompilerGenerated]
	internal static T <Asinh>g__Float|40_0(T x) { }

	[CompilerGenerated]
	internal static T <Asinh>g__Int|40_4(T x) { }

	[CompilerGenerated]
	internal static T <Asinh>g__Long|40_6(T x) { }

	[CompilerGenerated]
	internal static T <Asinh>g__SByte|40_2(T x) { }

	[CompilerGenerated]
	internal static T <Asinh>g__Short|40_8(T x) { }

	[CompilerGenerated]
	internal static T <Asinh>g__UInt|40_5(T x) { }

	[CompilerGenerated]
	internal static T <Asinh>g__ULong|40_7(T x) { }

	[CompilerGenerated]
	internal static T <Asinh>g__UShort|40_9(T x) { }

	[CompilerGenerated]
	internal static T <Atan>g__Byte|41_3(T x) { }

	[CompilerGenerated]
	internal static T <Atan>g__Decimal|41_10(T x) { }

	[CompilerGenerated]
	internal static T <Atan>g__Double|41_1(T x) { }

	[CompilerGenerated]
	internal static T <Atan>g__Float|41_0(T x) { }

	[CompilerGenerated]
	internal static T <Atan>g__Int|41_4(T x) { }

	[CompilerGenerated]
	internal static T <Atan>g__Long|41_6(T x) { }

	[CompilerGenerated]
	internal static T <Atan>g__SByte|41_2(T x) { }

	[CompilerGenerated]
	internal static T <Atan>g__Short|41_8(T x) { }

	[CompilerGenerated]
	internal static T <Atan>g__UInt|41_5(T x) { }

	[CompilerGenerated]
	internal static T <Atan>g__ULong|41_7(T x) { }

	[CompilerGenerated]
	internal static T <Atan>g__UShort|41_9(T x) { }

	[CompilerGenerated]
	internal static T <Atan2>g__Byte|64_4(T x, T y) { }

	[CompilerGenerated]
	internal static T <Atan2>g__Decimal|64_2(T x, T y) { }

	[CompilerGenerated]
	internal static T <Atan2>g__Double|64_1(T x, T y) { }

	[CompilerGenerated]
	internal static T <Atan2>g__Float|64_0(T x, T y) { }

	[CompilerGenerated]
	internal static T <Atan2>g__Int|64_7(T x, T y) { }

	[CompilerGenerated]
	internal static T <Atan2>g__Long|64_9(T x, T y) { }

	[CompilerGenerated]
	internal static T <Atan2>g__SByte|64_3(T x, T y) { }

	[CompilerGenerated]
	internal static T <Atan2>g__Short|64_5(T x, T y) { }

	[CompilerGenerated]
	internal static T <Atan2>g__UInt|64_8(T x, T y) { }

	[CompilerGenerated]
	internal static T <Atan2>g__ULong|64_10(T x, T y) { }

	[CompilerGenerated]
	internal static T <Atan2>g__UShort|64_6(T x, T y) { }

	[CompilerGenerated]
	internal static T <Atanh>g__Byte|42_4(T x) { }

	[CompilerGenerated]
	internal static T <Atanh>g__Decimal|42_2(T x) { }

	[CompilerGenerated]
	internal static T <Atanh>g__Double|42_1(T x) { }

	[CompilerGenerated]
	internal static T <Atanh>g__Float|42_0(T x) { }

	[CompilerGenerated]
	internal static T <Atanh>g__Int|42_7(T x) { }

	[CompilerGenerated]
	internal static T <Atanh>g__Long|42_9(T x) { }

	[CompilerGenerated]
	internal static T <Atanh>g__SByte|42_3(T x) { }

	[CompilerGenerated]
	internal static T <Atanh>g__Short|42_5(T x) { }

	[CompilerGenerated]
	internal static T <Atanh>g__UInt|42_8(T x) { }

	[CompilerGenerated]
	internal static T <Atanh>g__ULong|42_10(T x) { }

	[CompilerGenerated]
	internal static T <Atanh>g__UShort|42_6(T x) { }

	[CompilerGenerated]
	internal static T <Cbrt>g__Byte|43_4(T x) { }

	[CompilerGenerated]
	internal static T <Cbrt>g__Decimal|43_2(T x) { }

	[CompilerGenerated]
	internal static T <Cbrt>g__Double|43_1(T x) { }

	[CompilerGenerated]
	internal static T <Cbrt>g__Float|43_0(T x) { }

	[CompilerGenerated]
	internal static T <Cbrt>g__Int|43_7(T x) { }

	[CompilerGenerated]
	internal static T <Cbrt>g__Long|43_9(T x) { }

	[CompilerGenerated]
	internal static T <Cbrt>g__SByte|43_3(T x) { }

	[CompilerGenerated]
	internal static T <Cbrt>g__Short|43_5(T x) { }

	[CompilerGenerated]
	internal static T <Cbrt>g__UInt|43_8(T x) { }

	[CompilerGenerated]
	internal static T <Cbrt>g__ULong|43_10(T x) { }

	[CompilerGenerated]
	internal static T <Cbrt>g__UShort|43_6(T x) { }

	[CompilerGenerated]
	internal static T <Ceiling>g__Byte|44_4(T x) { }

	[CompilerGenerated]
	internal static T <Ceiling>g__Decimal|44_2(T x) { }

	[CompilerGenerated]
	internal static T <Ceiling>g__Double|44_1(T x) { }

	[CompilerGenerated]
	internal static T <Ceiling>g__Float|44_0(T x) { }

	[CompilerGenerated]
	internal static T <Ceiling>g__Int|44_7(T x) { }

	[CompilerGenerated]
	internal static T <Ceiling>g__Long|44_9(T x) { }

	[CompilerGenerated]
	internal static T <Ceiling>g__SByte|44_3(T x) { }

	[CompilerGenerated]
	internal static T <Ceiling>g__Short|44_5(T x) { }

	[CompilerGenerated]
	internal static T <Ceiling>g__UInt|44_8(T x) { }

	[CompilerGenerated]
	internal static T <Ceiling>g__ULong|44_10(T x) { }

	[CompilerGenerated]
	internal static T <Ceiling>g__UShort|44_6(T x) { }

	[CompilerGenerated]
	internal static double <CoreFastExp>g__asdouble|31_4(ulong x) { }

	[CompilerGenerated]
	internal static float <CoreFastExp>g__asfloat|31_2(uint x) { }

	[CompilerGenerated]
	internal static uint <CoreFastExp>g__asuint32|31_1(float x) { }

	[CompilerGenerated]
	internal static ulong <CoreFastExp>g__asuint64|31_3(double x) { }

	[CompilerGenerated]
	internal static uint <CoreFastExp>g__top12f|31_0(float x) { }

	[CompilerGenerated]
	internal static float <CoreFastLog>g__asfloat|35_1(uint x) { }

	[CompilerGenerated]
	internal static uint <CoreFastLog>g__asuint|35_0(float x) { }

	[CompilerGenerated]
	internal static float <CoreFastLog>g__InlineLog1Pf|35_2(float x) { }

	[CompilerGenerated]
	internal static T <Cos>g__Byte|45_4(T x) { }

	[CompilerGenerated]
	internal static T <Cos>g__Decimal|45_2(T x) { }

	[CompilerGenerated]
	internal static T <Cos>g__Double|45_1(T x) { }

	[CompilerGenerated]
	internal static T <Cos>g__Float|45_0(T x) { }

	[CompilerGenerated]
	internal static T <Cos>g__Int|45_7(T x) { }

	[CompilerGenerated]
	internal static T <Cos>g__Long|45_9(T x) { }

	[CompilerGenerated]
	internal static T <Cos>g__SByte|45_3(T x) { }

	[CompilerGenerated]
	internal static T <Cos>g__Short|45_5(T x) { }

	[CompilerGenerated]
	internal static T <Cos>g__UInt|45_8(T x) { }

	[CompilerGenerated]
	internal static T <Cos>g__ULong|45_10(T x) { }

	[CompilerGenerated]
	internal static T <Cos>g__UShort|45_6(T x) { }

	[CompilerGenerated]
	internal static T <Cosh>g__Byte|46_4(T x) { }

	[CompilerGenerated]
	internal static T <Cosh>g__Decimal|46_2(T x) { }

	[CompilerGenerated]
	internal static T <Cosh>g__Double|46_1(T x) { }

	[CompilerGenerated]
	internal static T <Cosh>g__Float|46_0(T x) { }

	[CompilerGenerated]
	internal static T <Cosh>g__Int|46_7(T x) { }

	[CompilerGenerated]
	internal static T <Cosh>g__Long|46_9(T x) { }

	[CompilerGenerated]
	internal static T <Cosh>g__SByte|46_3(T x) { }

	[CompilerGenerated]
	internal static T <Cosh>g__Short|46_5(T x) { }

	[CompilerGenerated]
	internal static T <Cosh>g__UInt|46_8(T x) { }

	[CompilerGenerated]
	internal static T <Cosh>g__ULong|46_10(T x) { }

	[CompilerGenerated]
	internal static T <Cosh>g__UShort|46_6(T x) { }

	[CompilerGenerated]
	internal static T <Divide>g__Byte|25_4(T left, T right) { }

	[CompilerGenerated]
	internal static T <Divide>g__Decimal|25_2(T left, T right) { }

	[CompilerGenerated]
	internal static T <Divide>g__Double|25_1(T left, T right) { }

	[CompilerGenerated]
	internal static T <Divide>g__Float|25_0(T left, T right) { }

	[CompilerGenerated]
	internal static T <Divide>g__Int|25_7(T left, T right) { }

	[CompilerGenerated]
	internal static T <Divide>g__Long|25_9(T left, T right) { }

	[CompilerGenerated]
	internal static T <Divide>g__SByte|25_3(T left, T right) { }

	[CompilerGenerated]
	internal static T <Divide>g__Short|25_5(T left, T right) { }

	[CompilerGenerated]
	internal static T <Divide>g__UInt|25_8(T left, T right) { }

	[CompilerGenerated]
	internal static T <Divide>g__ULong|25_10(T left, T right) { }

	[CompilerGenerated]
	internal static T <Divide>g__UShort|25_6(T left, T right) { }

	[CompilerGenerated]
	internal static bool <Equal>g__Byte|16_4(T left, T right) { }

	[CompilerGenerated]
	internal static bool <Equal>g__Decimal|16_2(T left, T right) { }

	[CompilerGenerated]
	internal static bool <Equal>g__Double|16_1(T left, T right) { }

	[CompilerGenerated]
	internal static bool <Equal>g__Float|16_0(T left, T right) { }

	[CompilerGenerated]
	internal static bool <Equal>g__Int|16_5(T left, T right) { }

	[CompilerGenerated]
	internal static bool <Equal>g__Long|16_7(T left, T right) { }

	[CompilerGenerated]
	internal static bool <Equal>g__SByte|16_3(T left, T right) { }

	[CompilerGenerated]
	internal static bool <Equal>g__Short|16_9(T left, T right) { }

	[CompilerGenerated]
	internal static bool <Equal>g__UInt|16_6(T left, T right) { }

	[CompilerGenerated]
	internal static bool <Equal>g__ULong|16_8(T left, T right) { }

	[CompilerGenerated]
	internal static bool <Equal>g__UShort|16_10(T left, T right) { }

	[CompilerGenerated]
	internal static T <Exp>g__Byte|47_4(T x) { }

	[CompilerGenerated]
	internal static T <Exp>g__Decimal|47_2(T x) { }

	[CompilerGenerated]
	internal static T <Exp>g__Double|47_1(T x) { }

	[CompilerGenerated]
	internal static T <Exp>g__Float|47_0(T x) { }

	[CompilerGenerated]
	internal static T <Exp>g__Int|47_7(T x) { }

	[CompilerGenerated]
	internal static T <Exp>g__Long|47_9(T x) { }

	[CompilerGenerated]
	internal static T <Exp>g__SByte|47_3(T x) { }

	[CompilerGenerated]
	internal static T <Exp>g__Short|47_5(T x) { }

	[CompilerGenerated]
	internal static T <Exp>g__UInt|47_8(T x) { }

	[CompilerGenerated]
	internal static T <Exp>g__ULong|47_10(T x) { }

	[CompilerGenerated]
	internal static T <Exp>g__UShort|47_6(T x) { }

	[CompilerGenerated]
	internal static T <Floor>g__Byte|48_4(T x) { }

	[CompilerGenerated]
	internal static T <Floor>g__Decimal|48_2(T x) { }

	[CompilerGenerated]
	internal static T <Floor>g__Double|48_1(T x) { }

	[CompilerGenerated]
	internal static T <Floor>g__Float|48_0(T x) { }

	[CompilerGenerated]
	internal static T <Floor>g__Int|48_7(T x) { }

	[CompilerGenerated]
	internal static T <Floor>g__Long|48_9(T x) { }

	[CompilerGenerated]
	internal static T <Floor>g__SByte|48_3(T x) { }

	[CompilerGenerated]
	internal static T <Floor>g__Short|48_5(T x) { }

	[CompilerGenerated]
	internal static T <Floor>g__UInt|48_8(T x) { }

	[CompilerGenerated]
	internal static T <Floor>g__ULong|48_10(T x) { }

	[CompilerGenerated]
	internal static T <Floor>g__UShort|48_6(T x) { }

	[CompilerGenerated]
	internal static bool <GreaterThan>g__Byte|18_4(T left, T right) { }

	[CompilerGenerated]
	internal static bool <GreaterThan>g__Decimal|18_2(T left, T right) { }

	[CompilerGenerated]
	internal static bool <GreaterThan>g__Double|18_1(T left, T right) { }

	[CompilerGenerated]
	internal static bool <GreaterThan>g__Float|18_0(T left, T right) { }

	[CompilerGenerated]
	internal static bool <GreaterThan>g__Int|18_5(T left, T right) { }

	[CompilerGenerated]
	internal static bool <GreaterThan>g__Long|18_7(T left, T right) { }

	[CompilerGenerated]
	internal static bool <GreaterThan>g__SByte|18_3(T left, T right) { }

	[CompilerGenerated]
	internal static bool <GreaterThan>g__Short|18_9(T left, T right) { }

	[CompilerGenerated]
	internal static bool <GreaterThan>g__UInt|18_6(T left, T right) { }

	[CompilerGenerated]
	internal static bool <GreaterThan>g__ULong|18_8(T left, T right) { }

	[CompilerGenerated]
	internal static bool <GreaterThan>g__UShort|18_10(T left, T right) { }

	[CompilerGenerated]
	internal static bool <GreaterThanOrEqual>g__Byte|19_4(T left, T right) { }

	[CompilerGenerated]
	internal static bool <GreaterThanOrEqual>g__Decimal|19_2(T left, T right) { }

	[CompilerGenerated]
	internal static bool <GreaterThanOrEqual>g__Double|19_1(T left, T right) { }

	[CompilerGenerated]
	internal static bool <GreaterThanOrEqual>g__Float|19_0(T left, T right) { }

	[CompilerGenerated]
	internal static bool <GreaterThanOrEqual>g__Int|19_5(T left, T right) { }

	[CompilerGenerated]
	internal static bool <GreaterThanOrEqual>g__Long|19_7(T left, T right) { }

	[CompilerGenerated]
	internal static bool <GreaterThanOrEqual>g__SByte|19_3(T left, T right) { }

	[CompilerGenerated]
	internal static bool <GreaterThanOrEqual>g__Short|19_9(T left, T right) { }

	[CompilerGenerated]
	internal static bool <GreaterThanOrEqual>g__UInt|19_6(T left, T right) { }

	[CompilerGenerated]
	internal static bool <GreaterThanOrEqual>g__ULong|19_8(T left, T right) { }

	[CompilerGenerated]
	internal static bool <GreaterThanOrEqual>g__UShort|19_10(T left, T right) { }

	[CompilerGenerated]
	internal static T <IEEERemainder>g__Byte|59_4(T x, T y) { }

	[CompilerGenerated]
	internal static T <IEEERemainder>g__Decimal|59_2(T x, T y) { }

	[CompilerGenerated]
	internal static T <IEEERemainder>g__Double|59_1(T x, T y) { }

	[CompilerGenerated]
	internal static T <IEEERemainder>g__Float|59_0(T x, T y) { }

	[CompilerGenerated]
	internal static T <IEEERemainder>g__Int|59_7(T x, T y) { }

	[CompilerGenerated]
	internal static T <IEEERemainder>g__Long|59_9(T x, T y) { }

	[CompilerGenerated]
	internal static T <IEEERemainder>g__SByte|59_3(T x, T y) { }

	[CompilerGenerated]
	internal static T <IEEERemainder>g__Short|59_5(T x, T y) { }

	[CompilerGenerated]
	internal static T <IEEERemainder>g__UInt|59_8(T x, T y) { }

	[CompilerGenerated]
	internal static T <IEEERemainder>g__ULong|59_10(T x, T y) { }

	[CompilerGenerated]
	internal static T <IEEERemainder>g__UShort|59_6(T x, T y) { }

	[CompilerGenerated]
	internal static bool <IsFinite>g__Double|8_1(T f) { }

	[CompilerGenerated]
	internal static bool <IsFinite>g__Float|8_0(T f) { }

	[CompilerGenerated]
	internal static bool <IsFinite>g__Other|8_2(T f) { }

	[CompilerGenerated]
	internal static bool <IsInfinity>g__Double|9_1(T f) { }

	[CompilerGenerated]
	internal static bool <IsInfinity>g__Float|9_0(T f) { }

	[CompilerGenerated]
	internal static bool <IsInfinity>g__Other|9_2(T f) { }

	[CompilerGenerated]
	internal static bool <IsNaN>g__Double|10_1(T f) { }

	[CompilerGenerated]
	internal static bool <IsNaN>g__Float|10_0(T f) { }

	[CompilerGenerated]
	internal static bool <IsNaN>g__Other|10_2(T f) { }

	[CompilerGenerated]
	internal static bool <IsNegative>g__Decimal|11_5(T f) { }

	[CompilerGenerated]
	internal static bool <IsNegative>g__Double|11_1(T f) { }

	[CompilerGenerated]
	internal static bool <IsNegative>g__Float|11_0(T f) { }

	[CompilerGenerated]
	internal static bool <IsNegative>g__Int|11_3(T f) { }

	[CompilerGenerated]
	internal static bool <IsNegative>g__Long|11_4(T f) { }

	[CompilerGenerated]
	internal static bool <IsNegative>g__Other|11_7(T f) { }

	[CompilerGenerated]
	internal static bool <IsNegative>g__SByte|11_6(T f) { }

	[CompilerGenerated]
	internal static bool <IsNegative>g__Short|11_2(T f) { }

	[CompilerGenerated]
	internal static bool <IsNegativeInfinity>g__Double|12_1(T f) { }

	[CompilerGenerated]
	internal static bool <IsNegativeInfinity>g__Float|12_0(T f) { }

	[CompilerGenerated]
	internal static bool <IsNegativeInfinity>g__Other|12_2(T f) { }

	[CompilerGenerated]
	internal static bool <IsNormal>g__Double|13_1(T f) { }

	[CompilerGenerated]
	internal static bool <IsNormal>g__Float|13_0(T f) { }

	[CompilerGenerated]
	internal static bool <IsNormal>g__Other|13_2(T f) { }

	[CompilerGenerated]
	internal static bool <IsPositiveInfinity>g__Double|14_1(T f) { }

	[CompilerGenerated]
	internal static bool <IsPositiveInfinity>g__Float|14_0(T f) { }

	[CompilerGenerated]
	internal static bool <IsPositiveInfinity>g__Other|14_2(T f) { }

	[CompilerGenerated]
	internal static bool <IsSubnormal>g__Double|15_1(T f) { }

	[CompilerGenerated]
	internal static bool <IsSubnormal>g__Float|15_0(T f) { }

	[CompilerGenerated]
	internal static bool <LessThan>g__Byte|20_4(T left, T right) { }

	[CompilerGenerated]
	internal static bool <LessThan>g__Decimal|20_2(T left, T right) { }

	[CompilerGenerated]
	internal static bool <LessThan>g__Double|20_1(T left, T right) { }

	[CompilerGenerated]
	internal static bool <LessThan>g__Float|20_0(T left, T right) { }

	[CompilerGenerated]
	internal static bool <LessThan>g__Int|20_5(T left, T right) { }

	[CompilerGenerated]
	internal static bool <LessThan>g__Long|20_7(T left, T right) { }

	[CompilerGenerated]
	internal static bool <LessThan>g__SByte|20_3(T left, T right) { }

	[CompilerGenerated]
	internal static bool <LessThan>g__Short|20_9(T left, T right) { }

	[CompilerGenerated]
	internal static bool <LessThan>g__UInt|20_6(T left, T right) { }

	[CompilerGenerated]
	internal static bool <LessThan>g__ULong|20_8(T left, T right) { }

	[CompilerGenerated]
	internal static bool <LessThan>g__UShort|20_10(T left, T right) { }

	[CompilerGenerated]
	internal static bool <LessThanOrEqual>g__Byte|21_4(T left, T right) { }

	[CompilerGenerated]
	internal static bool <LessThanOrEqual>g__Decimal|21_2(T left, T right) { }

	[CompilerGenerated]
	internal static bool <LessThanOrEqual>g__Double|21_1(T left, T right) { }

	[CompilerGenerated]
	internal static bool <LessThanOrEqual>g__Float|21_0(T left, T right) { }

	[CompilerGenerated]
	internal static bool <LessThanOrEqual>g__Int|21_5(T left, T right) { }

	[CompilerGenerated]
	internal static bool <LessThanOrEqual>g__Long|21_7(T left, T right) { }

	[CompilerGenerated]
	internal static bool <LessThanOrEqual>g__SByte|21_3(T left, T right) { }

	[CompilerGenerated]
	internal static bool <LessThanOrEqual>g__Short|21_9(T left, T right) { }

	[CompilerGenerated]
	internal static bool <LessThanOrEqual>g__UInt|21_6(T left, T right) { }

	[CompilerGenerated]
	internal static bool <LessThanOrEqual>g__ULong|21_8(T left, T right) { }

	[CompilerGenerated]
	internal static bool <LessThanOrEqual>g__UShort|21_10(T left, T right) { }

	[CompilerGenerated]
	internal static T <Log>g__Byte|56_4(T x) { }

	[CompilerGenerated]
	internal static T <Log>g__Byte|60_4(T x, T y) { }

	[CompilerGenerated]
	internal static T <Log>g__Decimal|56_2(T x) { }

	[CompilerGenerated]
	internal static T <Log>g__Decimal|60_2(T x, T y) { }

	[CompilerGenerated]
	internal static T <Log>g__Double|56_1(T x) { }

	[CompilerGenerated]
	internal static T <Log>g__Double|60_1(T x, T y) { }

	[CompilerGenerated]
	internal static T <Log>g__Float|56_0(T x) { }

	[CompilerGenerated]
	internal static T <Log>g__Float|60_0(T x, T y) { }

	[CompilerGenerated]
	internal static T <Log>g__Int|56_7(T x) { }

	[CompilerGenerated]
	internal static T <Log>g__Int|60_7(T x, T y) { }

	[CompilerGenerated]
	internal static T <Log>g__Long|56_9(T x) { }

	[CompilerGenerated]
	internal static T <Log>g__Long|60_9(T x, T y) { }

	[CompilerGenerated]
	internal static T <Log>g__SByte|56_3(T x) { }

	[CompilerGenerated]
	internal static T <Log>g__SByte|60_3(T x, T y) { }

	[CompilerGenerated]
	internal static T <Log>g__Short|56_5(T x) { }

	[CompilerGenerated]
	internal static T <Log>g__Short|60_5(T x, T y) { }

	[CompilerGenerated]
	internal static T <Log>g__UInt|56_8(T x) { }

	[CompilerGenerated]
	internal static T <Log>g__UInt|60_8(T x, T y) { }

	[CompilerGenerated]
	internal static T <Log>g__ULong|56_10(T x) { }

	[CompilerGenerated]
	internal static T <Log>g__ULong|60_10(T x, T y) { }

	[CompilerGenerated]
	internal static T <Log>g__UShort|56_6(T x) { }

	[CompilerGenerated]
	internal static T <Log>g__UShort|60_6(T x, T y) { }

	[CompilerGenerated]
	internal static T <Log10>g__Byte|57_4(T x) { }

	[CompilerGenerated]
	internal static T <Log10>g__Decimal|57_2(T x) { }

	[CompilerGenerated]
	internal static T <Log10>g__Double|57_1(T x) { }

	[CompilerGenerated]
	internal static T <Log10>g__Float|57_0(T x) { }

	[CompilerGenerated]
	internal static T <Log10>g__Int|57_7(T x) { }

	[CompilerGenerated]
	internal static T <Log10>g__Long|57_9(T x) { }

	[CompilerGenerated]
	internal static T <Log10>g__SByte|57_3(T x) { }

	[CompilerGenerated]
	internal static T <Log10>g__Short|57_5(T x) { }

	[CompilerGenerated]
	internal static T <Log10>g__UInt|57_8(T x) { }

	[CompilerGenerated]
	internal static T <Log10>g__ULong|57_10(T x) { }

	[CompilerGenerated]
	internal static T <Log10>g__UShort|57_6(T x) { }

	[CompilerGenerated]
	internal static T <Max>g__Byte|61_4(T x, T y) { }

	[CompilerGenerated]
	internal static T <Max>g__Decimal|61_2(T x, T y) { }

	[CompilerGenerated]
	internal static T <Max>g__Double|61_1(T x, T y) { }

	[CompilerGenerated]
	internal static T <Max>g__Float|61_0(T x, T y) { }

	[CompilerGenerated]
	internal static T <Max>g__Int|61_7(T x, T y) { }

	[CompilerGenerated]
	internal static T <Max>g__Long|61_9(T x, T y) { }

	[CompilerGenerated]
	internal static T <Max>g__SByte|61_3(T x, T y) { }

	[CompilerGenerated]
	internal static T <Max>g__Short|61_5(T x, T y) { }

	[CompilerGenerated]
	internal static T <Max>g__UInt|61_8(T x, T y) { }

	[CompilerGenerated]
	internal static T <Max>g__ULong|61_10(T x, T y) { }

	[CompilerGenerated]
	internal static T <Max>g__UShort|61_6(T x, T y) { }

	[CompilerGenerated]
	internal static T <Min>g__Byte|62_4(T x, T y) { }

	[CompilerGenerated]
	internal static T <Min>g__Decimal|62_2(T x, T y) { }

	[CompilerGenerated]
	internal static T <Min>g__Double|62_1(T x, T y) { }

	[CompilerGenerated]
	internal static T <Min>g__Float|62_0(T x, T y) { }

	[CompilerGenerated]
	internal static T <Min>g__Int|62_7(T x, T y) { }

	[CompilerGenerated]
	internal static T <Min>g__Long|62_9(T x, T y) { }

	[CompilerGenerated]
	internal static T <Min>g__SByte|62_3(T x, T y) { }

	[CompilerGenerated]
	internal static T <Min>g__Short|62_5(T x, T y) { }

	[CompilerGenerated]
	internal static T <Min>g__UInt|62_8(T x, T y) { }

	[CompilerGenerated]
	internal static T <Min>g__ULong|62_10(T x, T y) { }

	[CompilerGenerated]
	internal static T <Min>g__UShort|62_6(T x, T y) { }

	[CompilerGenerated]
	internal static T <Multiply>g__Byte|24_4(T left, T right) { }

	[CompilerGenerated]
	internal static T <Multiply>g__Decimal|24_2(T left, T right) { }

	[CompilerGenerated]
	internal static T <Multiply>g__Double|24_1(T left, T right) { }

	[CompilerGenerated]
	internal static T <Multiply>g__Float|24_0(T left, T right) { }

	[CompilerGenerated]
	internal static T <Multiply>g__Int|24_7(T left, T right) { }

	[CompilerGenerated]
	internal static T <Multiply>g__Long|24_9(T left, T right) { }

	[CompilerGenerated]
	internal static T <Multiply>g__SByte|24_3(T left, T right) { }

	[CompilerGenerated]
	internal static T <Multiply>g__Short|24_5(T left, T right) { }

	[CompilerGenerated]
	internal static T <Multiply>g__UInt|24_8(T left, T right) { }

	[CompilerGenerated]
	internal static T <Multiply>g__ULong|24_10(T left, T right) { }

	[CompilerGenerated]
	internal static T <Multiply>g__UShort|24_6(T left, T right) { }

	[CompilerGenerated]
	internal static bool <NotEqual>g__Byte|17_4(T left, T right) { }

	[CompilerGenerated]
	internal static bool <NotEqual>g__Decimal|17_2(T left, T right) { }

	[CompilerGenerated]
	internal static bool <NotEqual>g__Double|17_1(T left, T right) { }

	[CompilerGenerated]
	internal static bool <NotEqual>g__Float|17_0(T left, T right) { }

	[CompilerGenerated]
	internal static bool <NotEqual>g__Int|17_5(T left, T right) { }

	[CompilerGenerated]
	internal static bool <NotEqual>g__Long|17_7(T left, T right) { }

	[CompilerGenerated]
	internal static bool <NotEqual>g__SByte|17_3(T left, T right) { }

	[CompilerGenerated]
	internal static bool <NotEqual>g__Short|17_9(T left, T right) { }

	[CompilerGenerated]
	internal static bool <NotEqual>g__UInt|17_6(T left, T right) { }

	[CompilerGenerated]
	internal static bool <NotEqual>g__ULong|17_8(T left, T right) { }

	[CompilerGenerated]
	internal static bool <NotEqual>g__UShort|17_10(T left, T right) { }

	[CompilerGenerated]
	internal static T <Pow>g__Byte|63_4(T x, T y) { }

	[CompilerGenerated]
	internal static T <Pow>g__Decimal|63_2(T x, T y) { }

	[CompilerGenerated]
	internal static T <Pow>g__Double|63_1(T x, T y) { }

	[CompilerGenerated]
	internal static T <Pow>g__Float|63_0(T x, T y) { }

	[CompilerGenerated]
	internal static T <Pow>g__Int|63_7(T x, T y) { }

	[CompilerGenerated]
	internal static T <Pow>g__Long|63_9(T x, T y) { }

	[CompilerGenerated]
	internal static T <Pow>g__SByte|63_3(T x, T y) { }

	[CompilerGenerated]
	internal static T <Pow>g__Short|63_5(T x, T y) { }

	[CompilerGenerated]
	internal static T <Pow>g__UInt|63_8(T x, T y) { }

	[CompilerGenerated]
	internal static T <Pow>g__ULong|63_10(T x, T y) { }

	[CompilerGenerated]
	internal static T <Pow>g__UShort|63_6(T x, T y) { }

	[CompilerGenerated]
	internal static T <Reciprocal>g__Byte|32_4(T x) { }

	[CompilerGenerated]
	internal static T <Reciprocal>g__Decimal|32_2(T x) { }

	[CompilerGenerated]
	internal static T <Reciprocal>g__Double|32_1(T x) { }

	[CompilerGenerated]
	internal static T <Reciprocal>g__Float|32_0(T x) { }

	[CompilerGenerated]
	internal static T <Reciprocal>g__Int|32_8(T x) { }

	[CompilerGenerated]
	internal static T <Reciprocal>g__Long|32_10(T x) { }

	[CompilerGenerated]
	internal static T <Reciprocal>g__SByte|32_3(T x) { }

	[CompilerGenerated]
	internal static T <Reciprocal>g__Short|32_6(T x) { }

	[CompilerGenerated]
	internal static T <Reciprocal>g__UInt|32_7(T x) { }

	[CompilerGenerated]
	internal static T <Reciprocal>g__ULong|32_9(T x) { }

	[CompilerGenerated]
	internal static T <Reciprocal>g__UShort|32_5(T x) { }

	[CompilerGenerated]
	internal static T <Round>g__Byte|58_4(T x) { }

	[CompilerGenerated]
	internal static T <Round>g__Byte|67_4(T x) { }

	[CompilerGenerated]
	internal static T <Round>g__Decimal|58_2(T x) { }

	[CompilerGenerated]
	internal static T <Round>g__Decimal|65_2(T x, int digits) { }

	[CompilerGenerated]
	internal static T <Round>g__Decimal|66_2(T x, int digits, MidpointRounding mode) { }

	[CompilerGenerated]
	internal static T <Round>g__Decimal|67_2(T x, MidpointRounding mode) { }

	[CompilerGenerated]
	internal static T <Round>g__Double|58_1(T x) { }

	[CompilerGenerated]
	internal static T <Round>g__Double|65_1(T x, int digits) { }

	[CompilerGenerated]
	internal static T <Round>g__Double|66_1(T x, int digits, MidpointRounding mode) { }

	[CompilerGenerated]
	internal static T <Round>g__Double|67_1(T x, MidpointRounding mode) { }

	[CompilerGenerated]
	internal static T <Round>g__Float|58_0(T x) { }

	[CompilerGenerated]
	internal static T <Round>g__Float|65_0(T x, int digits) { }

	[CompilerGenerated]
	internal static T <Round>g__Float|66_0(T x, int digits, MidpointRounding mode) { }

	[CompilerGenerated]
	internal static T <Round>g__Float|67_0(T x, MidpointRounding mode) { }

	[CompilerGenerated]
	internal static T <Round>g__Int|58_7(T x) { }

	[CompilerGenerated]
	internal static T <Round>g__Int|67_7(T x) { }

	[CompilerGenerated]
	internal static T <Round>g__Long|58_9(T x) { }

	[CompilerGenerated]
	internal static T <Round>g__Long|67_9(T x) { }

	[CompilerGenerated]
	internal static T <Round>g__Other|65_3(T x, int digits) { }

	[CompilerGenerated]
	internal static T <Round>g__Other|66_3(T x, int digits, MidpointRounding mode) { }

	[CompilerGenerated]
	internal static T <Round>g__SByte|58_3(T x) { }

	[CompilerGenerated]
	internal static T <Round>g__SByte|67_3(T x) { }

	[CompilerGenerated]
	internal static T <Round>g__Short|58_5(T x) { }

	[CompilerGenerated]
	internal static T <Round>g__Short|67_5(T x) { }

	[CompilerGenerated]
	internal static T <Round>g__UInt|58_8(T x) { }

	[CompilerGenerated]
	internal static T <Round>g__UInt|67_8(T x) { }

	[CompilerGenerated]
	internal static T <Round>g__ULong|58_10(T x) { }

	[CompilerGenerated]
	internal static T <Round>g__ULong|67_10(T x) { }

	[CompilerGenerated]
	internal static T <Round>g__UShort|58_6(T x) { }

	[CompilerGenerated]
	internal static T <Round>g__UShort|67_6(T x) { }

	[CompilerGenerated]
	internal static int <Sign>g__Byte|49_4(T x) { }

	[CompilerGenerated]
	internal static int <Sign>g__Decimal|49_2(T x) { }

	[CompilerGenerated]
	internal static int <Sign>g__Double|49_1(T x) { }

	[CompilerGenerated]
	internal static int <Sign>g__Float|49_0(T x) { }

	[CompilerGenerated]
	internal static int <Sign>g__Int|49_7(T x) { }

	[CompilerGenerated]
	internal static int <Sign>g__Long|49_9(T x) { }

	[CompilerGenerated]
	internal static int <Sign>g__SByte|49_3(T x) { }

	[CompilerGenerated]
	internal static int <Sign>g__Short|49_5(T x) { }

	[CompilerGenerated]
	internal static int <Sign>g__UInt|49_8(T x) { }

	[CompilerGenerated]
	internal static int <Sign>g__ULong|49_10(T x) { }

	[CompilerGenerated]
	internal static int <Sign>g__UShort|49_6(T x) { }

	[CompilerGenerated]
	internal static double <Sin_Ported>g__CosTaylorSeriesFourIterations|76_1(double x1) { }

	[CompilerGenerated]
	internal static double <Sin_Ported>g__CosTaylorSeriesOneIteration|76_0(double x1) { }

	[CompilerGenerated]
	internal static double <Sin_Ported>g__ReduceForLargeInput|76_2(double x, out int region) { }

	[CompilerGenerated]
	internal static double <Sin_Ported>g__SinTaylorSeriesFourIterations|76_4(double x1) { }

	[CompilerGenerated]
	internal static double <Sin_Ported>g__SinTaylorSeriesOneIteration|76_3(double x1) { }

	[CompilerGenerated]
	internal static T <Sin>g__Byte|50_4(T x) { }

	[CompilerGenerated]
	internal static T <Sin>g__Decimal|50_2(T x) { }

	[CompilerGenerated]
	internal static T <Sin>g__Double|50_1(T x) { }

	[CompilerGenerated]
	internal static T <Sin>g__Float|50_0(T x) { }

	[CompilerGenerated]
	internal static T <Sin>g__Int|50_7(T x) { }

	[CompilerGenerated]
	internal static T <Sin>g__Long|50_9(T x) { }

	[CompilerGenerated]
	internal static T <Sin>g__SByte|50_3(T x) { }

	[CompilerGenerated]
	internal static T <Sin>g__Short|50_5(T x) { }

	[CompilerGenerated]
	internal static T <Sin>g__UInt|50_8(T x) { }

	[CompilerGenerated]
	internal static T <Sin>g__ULong|50_10(T x) { }

	[CompilerGenerated]
	internal static T <Sin>g__UShort|50_6(T x) { }

	[CompilerGenerated]
	internal static T <Sinh>g__Byte|51_4(T x) { }

	[CompilerGenerated]
	internal static T <Sinh>g__Decimal|51_2(T x) { }

	[CompilerGenerated]
	internal static T <Sinh>g__Double|51_1(T x) { }

	[CompilerGenerated]
	internal static T <Sinh>g__Float|51_0(T x) { }

	[CompilerGenerated]
	internal static T <Sinh>g__Int|51_7(T x) { }

	[CompilerGenerated]
	internal static T <Sinh>g__Long|51_9(T x) { }

	[CompilerGenerated]
	internal static T <Sinh>g__SByte|51_3(T x) { }

	[CompilerGenerated]
	internal static T <Sinh>g__Short|51_5(T x) { }

	[CompilerGenerated]
	internal static T <Sinh>g__UInt|51_8(T x) { }

	[CompilerGenerated]
	internal static T <Sinh>g__ULong|51_10(T x) { }

	[CompilerGenerated]
	internal static T <Sinh>g__UShort|51_6(T x) { }

	[CompilerGenerated]
	internal static T <Sqrt>g__Byte|52_4(T x) { }

	[CompilerGenerated]
	internal static T <Sqrt>g__Decimal|52_2(T x) { }

	[CompilerGenerated]
	internal static T <Sqrt>g__Double|52_1(T x) { }

	[CompilerGenerated]
	internal static T <Sqrt>g__Float|52_0(T x) { }

	[CompilerGenerated]
	internal static T <Sqrt>g__Int|52_7(T x) { }

	[CompilerGenerated]
	internal static T <Sqrt>g__Long|52_9(T x) { }

	[CompilerGenerated]
	internal static T <Sqrt>g__SByte|52_3(T x) { }

	[CompilerGenerated]
	internal static T <Sqrt>g__Short|52_5(T x) { }

	[CompilerGenerated]
	internal static T <Sqrt>g__UInt|52_8(T x) { }

	[CompilerGenerated]
	internal static T <Sqrt>g__ULong|52_10(T x) { }

	[CompilerGenerated]
	internal static T <Sqrt>g__UShort|52_6(T x) { }

	[CompilerGenerated]
	internal static T <Subtract>g__Byte|23_4(T left, T right) { }

	[CompilerGenerated]
	internal static T <Subtract>g__Decimal|23_2(T left, T right) { }

	[CompilerGenerated]
	internal static T <Subtract>g__Double|23_1(T left, T right) { }

	[CompilerGenerated]
	internal static T <Subtract>g__Float|23_0(T left, T right) { }

	[CompilerGenerated]
	internal static T <Subtract>g__Int|23_7(T left, T right) { }

	[CompilerGenerated]
	internal static T <Subtract>g__Long|23_9(T left, T right) { }

	[CompilerGenerated]
	internal static T <Subtract>g__SByte|23_3(T left, T right) { }

	[CompilerGenerated]
	internal static T <Subtract>g__Short|23_5(T left, T right) { }

	[CompilerGenerated]
	internal static T <Subtract>g__UInt|23_8(T left, T right) { }

	[CompilerGenerated]
	internal static T <Subtract>g__ULong|23_10(T left, T right) { }

	[CompilerGenerated]
	internal static T <Subtract>g__UShort|23_6(T left, T right) { }

	[CompilerGenerated]
	internal static T <Tan>g__Byte|53_4(T x) { }

	[CompilerGenerated]
	internal static T <Tan>g__Decimal|53_2(T x) { }

	[CompilerGenerated]
	internal static T <Tan>g__Double|53_1(T x) { }

	[CompilerGenerated]
	internal static T <Tan>g__Float|53_0(T x) { }

	[CompilerGenerated]
	internal static T <Tan>g__Int|53_7(T x) { }

	[CompilerGenerated]
	internal static T <Tan>g__Long|53_9(T x) { }

	[CompilerGenerated]
	internal static T <Tan>g__SByte|53_3(T x) { }

	[CompilerGenerated]
	internal static T <Tan>g__Short|53_5(T x) { }

	[CompilerGenerated]
	internal static T <Tan>g__UInt|53_8(T x) { }

	[CompilerGenerated]
	internal static T <Tan>g__ULong|53_10(T x) { }

	[CompilerGenerated]
	internal static T <Tan>g__UShort|53_6(T x) { }

	[CompilerGenerated]
	internal static T <Tanh>g__Byte|54_4(T x) { }

	[CompilerGenerated]
	internal static T <Tanh>g__Decimal|54_2(T x) { }

	[CompilerGenerated]
	internal static T <Tanh>g__Double|54_1(T x) { }

	[CompilerGenerated]
	internal static T <Tanh>g__Float|54_0(T x) { }

	[CompilerGenerated]
	internal static T <Tanh>g__Int|54_7(T x) { }

	[CompilerGenerated]
	internal static T <Tanh>g__Long|54_9(T x) { }

	[CompilerGenerated]
	internal static T <Tanh>g__SByte|54_3(T x) { }

	[CompilerGenerated]
	internal static T <Tanh>g__Short|54_5(T x) { }

	[CompilerGenerated]
	internal static T <Tanh>g__UInt|54_8(T x) { }

	[CompilerGenerated]
	internal static T <Tanh>g__ULong|54_10(T x) { }

	[CompilerGenerated]
	internal static T <Tanh>g__UShort|54_6(T x) { }

	[CompilerGenerated]
	internal static T <Truncate>g__Byte|55_4(T x) { }

	[CompilerGenerated]
	internal static T <Truncate>g__Decimal|55_2(T x) { }

	[CompilerGenerated]
	internal static T <Truncate>g__Double|55_1(T x) { }

	[CompilerGenerated]
	internal static T <Truncate>g__Float|55_0(T x) { }

	[CompilerGenerated]
	internal static T <Truncate>g__Int|55_7(T x) { }

	[CompilerGenerated]
	internal static T <Truncate>g__Long|55_9(T x) { }

	[CompilerGenerated]
	internal static T <Truncate>g__SByte|55_3(T x) { }

	[CompilerGenerated]
	internal static T <Truncate>g__Short|55_5(T x) { }

	[CompilerGenerated]
	internal static T <Truncate>g__UInt|55_8(T x) { }

	[CompilerGenerated]
	internal static T <Truncate>g__ULong|55_10(T x) { }

	[CompilerGenerated]
	internal static T <Truncate>g__UShort|55_6(T x) { }

	public static T Abs(T x) { }

	public static T Acos(T x) { }

	public static T Acosh(T x) { }

	public static T Add(T left, T right) { }

	public static TTo As(TFrom val) { }

	public static T Asin(T x) { }

	public static T Asinh(T x) { }

	public static T Atan(T x) { }

	public static T Atan2(T y, T x) { }

	public static T Atanh(T x) { }

	public static T Cbrt(T x) { }

	public static T Ceiling(T x) { }

	private static double CoreAcosh(double x) { }

	private static double CoreAsinh(double x) { }

	private static double CoreAtanh(double x) { }

	private static double CoreCbrt(double x) { }

	private static float CoreFastExp(float x) { }

	private static float CoreFastLog(float x) { }

	private static float CoreFastPow(float x, float y) { }

	private static bool CoreIsFinite(float f) { }

	private static bool CoreIsNegative(float f) { }

	private static bool CoreIsNegative(double d) { }

	private static bool CoreIsSubnormal(float f) { }

	private static bool CoreIsSubnormal(double f) { }

	public static T Cos(T x) { }

	public static T Cosh(T x) { }

	public static T DegreesToRadians(T degrees) { }

	public static T Divide(T left, T right) { }

	public static bool Equal(T left, T right) { }

	public static T Exp(T x) { }

	public static T Floor(T x) { }

	public static bool get_IsHardwareAccelerated() { }

	private static long GetPiBits(int index) { }

	public static bool GreaterThan(T left, T right) { }

	public static bool GreaterThanOrEqual(T left, T right) { }

	public static T IEEERemainder(T x, T y) { }

	[NullableContext(1)]
	private static UInt64[] InitExp() { }

	[NullableContext(1)]
	private static UInt32[] InitLog() { }

	public static bool IsFinite(T f) { }

	public static bool IsInfinity(T f) { }

	public static bool IsNaN(T f) { }

	public static bool IsNegative(T f) { }

	public static bool IsNegativeInfinity(T f) { }

	public static bool IsNormal(T f) { }

	public static bool IsPositiveInfinity(T f) { }

	public static bool IsSubnormal(T f) { }

	public static bool LessThan(T left, T right) { }

	public static bool LessThanOrEqual(T left, T right) { }

	public static T Log(T x) { }

	public static T Log(T x, T y) { }

	public static T Log10(T x) { }

	private static double Log1P(double x) { }

	public static T Max(T x, T y) { }

	public static T Min(T x, T y) { }

	public static T Multiply(T left, T right) { }

	public static T Negate(T x) { }

	public static bool NotEqual(T left, T right) { }

	public static T Pow(T x, T y) { }

	public static T RadiansToDegrees(T radians) { }

	public static T Reciprocal(T x) { }

	public static T Round(T x, MidpointRounding mode) { }

	public static T Round(T x, int digits, MidpointRounding mode) { }

	public static T Round(T x, int digits) { }

	public static T Round(T x) { }

	public static int Sign(T x) { }

	public static T Sin(T x) { }

	internal static float Sin_Ported(float x) { }

	private static int SingleToInt(float f) { }

	public static T Sinh(T x) { }

	public static T Sqrt(T x) { }

	public static T Subtract(T left, T right) { }

	public static T Tan(T x) { }

	public static T Tanh(T x) { }

	private static void ThrowIndexOutOfRange() { }

	internal static void ThrowOpUnsupportedPrecision() { }

	internal static void ThrowOpUnsupportedType() { }

	internal static void ThrowUnsupportedType() { }

	public static T Truncate(T x) { }

}

