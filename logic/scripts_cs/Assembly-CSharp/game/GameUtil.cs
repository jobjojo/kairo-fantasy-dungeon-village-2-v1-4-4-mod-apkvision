using java.util;
using kairo.unity.m3d4.util3d;

namespace game;

public class GameUtil
{
	public static readonly int[][] DRAW_DIRECT;

	public static readonly int[][] DIRECT;

	public static readonly int[][] BLOCK_4;

	public static readonly int[][] DIRECT_RECT;

	public static readonly int[][] DIRECT_RECT_NONCENTER;

	public static readonly int[][] DIRECT_RECT2;

	public static readonly int[][] DIRECT_PYRAMID;

	public const int UP = 0;

	public const int DOWN = 1;

	public const int LEFT = 2;

	public const int RIGHT = 3;

	public static int MAX_ANGLE;

	public static float MAX_ANGLEDATA_SIN;

	public static float MAX_ANGLEDATA_COS;

	public static int MAX_ANGLE2;

	public static float MAX_ANGLEDATA_SIN2;

	public static float MAX_ANGLEDATA_COS2;

	public static int MAX_ANGLE3;

	public static float MAX_ANGLEDATA_SIN3;

	public static float MAX_ANGLEDATA_COS3;

	private static JRandom random;

	public static float[] SIN;

	private static Vector3D temp1;

	private static Vector3D temp2;

	private static Vector3D temp3;

	private static int[] vec1;

	private static int[] vec2;

	private static Vector3D temp_vec1;

	private static Vector3D temp_vec2;

	private static Vector3D temp_vec3;

	private static Vector3D temp_pos1;

	private static Vector3D rotateVec;

	private static Vector3D chPos;

	public static int ConvertGameEva(int param)
	{
		return 0;
	}

	public static int RateConvert(int x, int c1min, int c1max, int c2min, int c2max, bool ch_limit)
	{
		return 0;
	}

	public static long RateConvert(long x, long c1min, long c1max, long c2min, long c2max, bool ch_limit)
	{
		return 0L;
	}

	public static float RateConvert(float x, float c1min, float c1max, float c2min, float c2max, bool ch_limit)
	{
		return 0f;
	}

	public static int RateConvert_countAnime(int x, int c1min, int c1max, int c2min, int c2max, bool ch_limit)
	{
		return 0;
	}

	public static int RateConvertArea(int x, int c1min, int c1max, int c2min, int c2max, bool ch_limit)
	{
		return 0;
	}

	public static int AddRand(int value, int rand_min, int rand_max, int ret_min, int ret_max)
	{
		return 0;
	}

	public static float RateChA(float a2, float b2, float X)
	{
		return 0f;
	}

	public static float RateChB(float a2, float b2, float X)
	{
		return 0f;
	}

	public int[] Bezier(long x1, long y1, long x2, long y2, long x3, long y3, int t, int[] result)
	{
		return null;
	}

	public static bool ChRectHitRect(int x1, int y1, int w1, int h1, int x2, int y2, int w2, int h2, bool directUp)
	{
		return false;
	}

	public static bool ChRectHitRect(float x1, float y1, float w1, float h1, float x2, float y2, float w2, float h2, bool directUp)
	{
		return false;
	}

	public static bool ChRectHitParallel(int leftTopX, int leftTopY, int w, int h, int p1X, int p1Y, int p2X, int p2Y)
	{
		return false;
	}

	public int Pow(int x, int y)
	{
		return 0;
	}

	public static int Random(int n)
	{
		return 0;
	}

	public static int Clamp(int val, int min, int max)
	{
		return 0;
	}

	public static long Clamp(long val, long min, long max)
	{
		return 0L;
	}

	public static int ClampMin(int val, int min)
	{
		return 0;
	}

	public static int ClampMax(int val, int max)
	{
		return 0;
	}

	public static long ClampMin(long val, long min)
	{
		return 0L;
	}

	public static long ClampMax(long val, long max)
	{
		return 0L;
	}

	public static int ConvertKeyToGameKey(int input_key)
	{
		return 0;
	}

	public static float SetAMSet(float dis, int t1, int t2)
	{
		return 0f;
	}

	public static float SetVStop(float dis, int t)
	{
		return 0f;
	}

	public static float SetAStop(float dis, int t)
	{
		return 0f;
	}

	public static float GetParabolaValue(float DIS, int TIME, int nowCnt, bool limitPy = true)
	{
		return 0f;
	}

	public static float SetVReturn(float dis, int t)
	{
		return 0f;
	}

	public static float SetAReturn(float dis, int t)
	{
		return 0f;
	}

	public static float SetVVelocity(float dis, int t)
	{
		return 0f;
	}

	public static float SetAVelocity(float dis, int t)
	{
		return 0f;
	}

	public static float Convert_return(float time, int TIME, float DIS)
	{
		return 0f;
	}

	public static float SetVdecreV(float decre_rate, float DIS, int TIME)
	{
		return 0f;
	}

	public static float SetAdecreV(float decre_rate, float DIS, int TIME)
	{
		return 0f;
	}

	public static float SetV(float a, float DIS, int TIME)
	{
		return 0f;
	}

	public static float GetA_fixV0DIS(float v0, float DIS, int TIME)
	{
		return 0f;
	}

	public static float Sin(int angle)
	{
		return 0f;
	}

	public static float Cos(int angle)
	{
		return 0f;
	}

	public static float GetDistanceFromPos(Vector3D a, Vector3D b, Vector3D c)
	{
		return 0f;
	}

	public static float Abs(Vector3D a, Vector3D b)
	{
		return 0f;
	}

	public static float Dot(Vector3D a, Vector3D b)
	{
		return 0f;
	}

	public static float Cross(Vector3D a, Vector3D b)
	{
		return 0f;
	}

	public static bool ChCrossLine(Vector3D a1, Vector3D a2, Vector3D b1, Vector3D b2)
	{
		return false;
	}

	public static Vector3D GetCrossPoint(Vector3D a1, Vector3D a2, Vector3D b1, Vector3D b2)
	{
		return null;
	}

	public static Vector3D GetCrossPoint(Vector3D a, Vector3D b, Vector3D c, bool limit)
	{
		return null;
	}

	public static bool ChOnLine(Vector3D p1, Vector3D p2, float h, Vector3D target_pos)
	{
		return false;
	}

	public static bool ChOnLine(int[] p1, int[] p2, int h, int[] target_pos)
	{
		return false;
	}

	public static void Sub(Vector3D a, Vector3D b, Vector3D var_out)
	{
	}

	public static int GetAryRateIndex2(int[] ary)
	{
		return 0;
	}

	public static int Get_degreeFromV(Vector3D v)
	{
		return 0;
	}

	public static float SetVStop(float dis, float t)
	{
		return 0f;
	}

	public static float SetAStop(float dis, float t)
	{
		return 0f;
	}

	public static float GetDistanceFromPos_xz(Vector3D a, Vector3D b, Vector3D c)
	{
		return 0f;
	}

	public static float Dot_xz(Vector3D a, Vector3D b)
	{
		return 0f;
	}

	public static float Cross_xz(Vector3D a, Vector3D b)
	{
		return 0f;
	}

	public static bool ChCrossLine_xz(Vector3D a1, Vector3D a2, Vector3D b1, Vector3D b2)
	{
		return false;
	}

	public static int GetAryRateIndex(int[] ary)
	{
		return 0;
	}

	public static bool Is_plane_cross(Vector3D p0, Vector3D p1, Vector3D centerPos, Vector3D normalVec)
	{
		return false;
	}

	public static float Get_plane_dis(Vector3D p0, Vector3D p1, Vector3D p0_normal)
	{
		return 0f;
	}

	public static Vector3D Get_plane_cross_pos(Vector3D p0, Vector3D p1, Vector3D centerPos, Vector3D normalVec)
	{
		return null;
	}

	public static float Get_posDis_xz(Vector3D p1, Vector3D p2)
	{
		return 0f;
	}

	public static float Get_triangleCos(Vector3D posA, Vector3D posB, Vector3D posC)
	{
		return 0f;
	}

	public static Vector3D Rotate_vec_xz(Vector3D vec, int angle)
	{
		return null;
	}

	public static float Get_sinRateValue(float minValue, float maxValue, int oneLoopTime, int cnt)
	{
		return 0f;
	}

	public static float Get_sinRateValue(float minValue, float maxValue, int oneLoopTime, int cnt, bool proc_cos)
	{
		return 0f;
	}

	public static Vector<int> Get_notOverLapPosList(Vector<int[]> existAddressList, int divNumW, int divNumH, int setNum, int dis)
	{
		return null;
	}

	public static Vector3D GetRotateVec(float vx, float vy, int rotateDegree)
	{
		return null;
	}

	public static bool Ch_movePointOver(Vector3D pos, Vector3D v, Vector3D chOverPos)
	{
		return false;
	}
}
