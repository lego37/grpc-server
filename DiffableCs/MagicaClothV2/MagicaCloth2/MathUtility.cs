namespace MagicaCloth2;

public static class MathUtility
{

	public static float Angle(in float3 v1, in float3 v2) { }

	public static float Angle(in quaternion a, in quaternion b) { }

	public static quaternion AxisQuaternion(float3 dir) { }

	public static float3 AxisToEuler(in float3 axis) { }

	public static float3 Binormal(in float3 nor, in float3 tan) { }

	public static float CalcInverseMass(float friction, float depth) { }

	public static float CalcInverseMass(float friction) { }

	public static float CalcInverseMass(float friction, float depth, bool fix) { }

	public static float CalcMass(float depth) { }

	public static float CalcSelfCollisionInverseMass(float friction, bool fix, float clothMass) { }

	public static float Clamp1(float a) { }

	public static quaternion ClampAngle(quaternion from, quaternion to, float maxAngle) { }

	public static bool ClampAngle(in float3 dir, in float3 basedir, float maxAngle, out float3 outdir) { }

	public static float3 ClampDistance(float3 from, float3 to, float maxlength) { }

	public static float3 ClampVector(float3 v, float minlength, float maxlength) { }

	public static float3 ClampVector(float3 v, float maxlength) { }

	public static float3 ClosestPtPointSegment(float3 c, float3 a, float3 b) { }

	public static float3 ClosestPtPointSegmentNoClamp(float3 c, float3 a, float3 b) { }

	public static float ClosestPtPointSegmentRatio(in float3 c, in float3 a, in float3 b) { }

	public static float ClosestPtPointSegmentRatioNoClamp(float3 c, float3 a, float3 b) { }

	public static float3 ClosestPtPointTriangle(in float3 p, in float3 a, in float3 b, in float3 c, out float3 uvw) { }

	public static float ClosestPtSegmentSegment(in float3 p1, in float3 q1, in float3 p2, in float3 q2, out float s, out float t, out float3 c1, out float3 c2) { }

	public static bool CompareMatrix(in float4x4 m1, in float4x4 m2) { }

	public static bool CompareTransform(in float3 pos1, in quaternion rot1, in float3 scl1, in float3 pos2, in quaternion rot2, in float3 scl2) { }

	public static float DirectionPointTriangle(float3 p, float3 a, float3 b, float3 c) { }

	public static float DistanceTriangleCenter(float3 p, float3 p0, float3 p1, float3 p2) { }

	public static int3 FlipTriangle(in int3 tri) { }

	public static quaternion FromToRotation(in float3 from, in float3 to, float t = 1) { }

	public static quaternion FromToRotation(in quaternion from, in quaternion to) { }

	public static int2 GetCommonEdgeFromTrianglePair(int3 tri1, int3 tri2) { }

	public static int2 GetRestTriangleVertex(int3 tri1, int3 tri2, int2 edge) { }

	public static float GetTrianglePairAngle(float3 pos0, float3 pos1, float3 pos2, float3 pos3) { }

	public static int4 GetTrianglePairIndices(int3 tri1, int3 tri2) { }

	public static void GetTriangleSphere(float3 pos0, float3 pos1, float3 pos2, out float3 sc, out float sr) { }

	public static int GetUnuseTriangleIndex(int3 tri, int2 edge) { }

	public static float IntersectPointPlaneDist(in float3 planePos, in float3 planeDir, in float3 pos, out float3 outPos) { }

	public static bool IntersectRaySphere(in float3 p, in float3 d, in float3 sc, in float sr, ref float t, ref float3 q) { }

	public static bool IntersectSegmentTriangle(in float3 p, in float3 q, float3 a, float3 b, float3 c) { }

	public static bool IntersectSegmentTriangle(in float3 p, in float3 q, float3 a, float3 b, float3 c, bool doubleSide, out float u, out float v, out float w, out float t) { }

	public static float3 InverseTransformDirection(in float3 dir, in float4x4 worldToLocalMatrix) { }

	public static float3 InverseTransformPoint(in float3 pos, in float4x4 worldToLocalMatrix) { }

	public static float3 InverseTransformVector(in float3 vec, in quaternion rot) { }

	public static float3 InverseTransformVector(in float3 vec, in float4x4 worldToLocalMatrix) { }

	public static bool IsNaN(float3 v) { }

	public static bool IsNaN(float4 v) { }

	public static bool IsNaN(quaternion q) { }

	public static bool IsSafeTriangle(in float3 p0, in float3 p1, in float3 p2) { }

	public static float4x4 LocalToWorldMatrix(in float3 wpos, in quaternion wrot, in float3 wscl) { }

	public static bool PointInTriangleUVW(float3 uvw) { }

	public static float3 Project(in float3 v, in float3 n) { }

	public static float3 ProjectOnPlane(in float3 v, in float3 n) { }

	public static float3 ShiftPosition(in float3 oldPos, in float3 oldPivotPosition, in float3 shiftVector, in quaternion shiftRotation) { }

	public static float SqDistPointSegment(Vector3 a, Vector3 b, Vector3 c) { }

	public static void ToAngleAxis(in quaternion q, out float angle, out float3 axis) { }

	public static float3 ToBinormal(in quaternion rot) { }

	public static float3 ToNormal(in quaternion rot) { }

	public static void ToNormalTangent(in quaternion rot, out float3 nor, out float3 tan) { }

	public static quaternion ToRotation(in float3 nor, in float3 tan) { }

	public static float3 ToTangent(in quaternion rot) { }

	public static float4x4 Transform(in float4x4 fromLocalToWorldMatrix, in float4x4 toWorldToLocalMatrix) { }

	public static float3 TransformDirection(in float3 dir, in float4x4 localToWorldMatrix) { }

	public static float TransformDistance(in float dist, in float4x4 localToWorldMatrix) { }

	public static float TransformLength(float length, in float4x4 matrix) { }

	public static float3 TransformPoint(in float3 pos, in float4x4 localToWorldMatrix) { }

	public static void TransformPositionNormalTangent(in float3 tpos, in quaternion trot, in float3 tscl, ref float3 pos, ref float3 nor, ref float3 tan) { }

	public static float3 TransformVector(in float3 vec, in float4x4 localToWorldMatrix) { }

	public static float TriangleAngle(in float3 v0, in float3 v1, in float3 v2, in float3 v3) { }

	public static float TriangleArea(in float3 p0, in float3 p1, in float3 p2) { }

	public static float3 TriangleCenter(in float3 p0, in float3 p1, in float3 p2) { }

	public static quaternion TriangleCenterRotation(float3 p0, float3 p1, float3 p2, float3 p3) { }

	public static float3 TriangleNormal(in float3 p0, in float3 p1, in float3 p2) { }

	public static quaternion TriangleRotation(float3 p0, float3 p1, float3 p2) { }

	public static float3 TriangleTangent(in float3 p0, in float3 p1, in float3 p2, in float2 uv0, in float2 uv1, in float2 uv2) { }

	public static float4x4 WorldToLocalMatrix(in float3 wpos, in quaternion wrot, in float3 wscl) { }

}

