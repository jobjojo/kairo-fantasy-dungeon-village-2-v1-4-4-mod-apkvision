using System;
using System.Collections.Generic;
using form;
using java.io;
using java.util;
using kairo.unity.form;
using kairo.unity.ui;
using kairo.unity.util;
using main;

namespace ext.util;

public class Lib
{
	public delegate double SortJudge(object obj);

	private static AppData apdat_;

	public const sbyte ERR_NUM = -1;

	public const sbyte NO = 1;

	public const sbyte YES = 0;

	public static SecureString host_;

	private static long processTime_;

	private static Vector<object[]> calTime_;

	private static int[] getTimeSplit_;

	public const int COMPARA_OVER_UP = 0;

	public const int COMPARA_OVER = 1;

	public const int COMPARA_UNDER = 2;

	public const int COMPARA_LESS = 3;

	public const int COMPARA_EQUAL = 4;

	public const int COMPARA_NOT_EQUAL = 5;

	public static string[] COMPARA_LIST;

	public const int COL_RND = 0;

	public const int COL_ADD = 1;

	public const int COL_SUB = 2;

	public const int COL_MUL = 3;

	public const int COL_DIV = 4;

	public const int COL_MOD = 5;

	public const sbyte DIR_UP = 0;

	public const sbyte DIR_RIGHT = 1;

	public const sbyte DIR_DOWN = 2;

	public const sbyte DIR_LEFT = 3;

	public static int[][] DIR_LIST;

	public static int[] DIR_BITS;

	public static string[] DIR_STR;

	public const sbyte DIR_EX_RIGHT_UP = 0;

	public const sbyte DIR_EX_RIGHT_DOWN = 1;

	public const sbyte DIR_EX_LEFT_DOWN = 2;

	public const sbyte DIR_EX_LEFT_UP = 3;

	public static int[][] DIR_EX_LIST;

	private static int[] sin_angle;

	private static JRandom random_;

	private static long nextTime_;

	private static int fpsCount_;

	private static int skipFps_;

	private static int fpsAveFocus_;

	private static int[] fpsAve_;

	private static bool frameSkip_;

	private static int aveFps_;

	private static int skipCount_;

	private static int frameSkipCount_;

	private static int[] frameSkipList_;

	private const int BUILD_TIMESTAMP_ALLOW = 21600;

	private static int[] ancPos_;

	public const int ANCHOR_WIDTH_CENTER = 256;

	public const int ANCHOR_HEIGHT_CENTER = 512;

	private static int[] clipAreaTmp_;

	public static void BeginSample(string tag)
	{
	}

	public static void EndSample()
	{
	}

	public static void LoadCount()
	{
	}

	public static void LoadEnd()
	{
	}

	public static void Setup(AppData apdat)
	{
	}

	public static void process()
	{
	}

	public static string CommaMoney(long value)
	{
		return null;
	}

	public static int GetLvParam(int lv, int lvMax, int def, int max)
	{
		return 0;
	}

	public static SubForm CreateTutorial(string text)
	{
		return null;
	}

	public static List<T> Sort<T>(bool upsort, List<T> list, SortJudge judge)
	{
		return null;
	}

	public static int[][][] GetCopySeb(Seb seb)
	{
		return null;
	}

	public static int GetSoundCurrentPosition(int bgm)
	{
		return 0;
	}

	public static void StartCalTime()
	{
	}

	public static void CheckCalTime(string tag)
	{
	}

	public static bool IsInstalledApplication(string appID)
	{
		return false;
	}

	public static void OpenNotesPage(FormBase form)
	{
	}

	public static string GetPlatform()
	{
		return null;
	}

	public static string GetNotesUrl()
	{
		return null;
	}

	public static string GetFAQUrl()
	{
		return null;
	}

	public static string GetDeclinedPaymentsUrl()
	{
		return null;
	}

	public static void SetHost(string host)
	{
	}

	public static byte[] ConnectPHP(string cgi)
	{
		return null;
	}

	public static void SetFontSize(Graphics g, int size)
	{
	}

	public static void SetFontSize(Graphics g, Font f, int size)
	{
	}

	public static string GetYesNoStr(sbyte flag)
	{
		return null;
	}

	public static int TagStringWidth(Graphics g, string value, string args = "")
	{
		return 0;
	}

	public static int TagStringWidth(Font font, string value, string args = "")
	{
		return 0;
	}

	public static string GetEraseTagStr(string value, string args = "")
	{
		return null;
	}

	public static int DrawTagString(Graphics g, string s, int x, int y, int color, int anchor)
	{
		return 0;
	}

	public static int[] GetTimeSplit(long time)
	{
		return null;
	}

	public static string GetTimeStr(long time)
	{
		return null;
	}

	public static bool Comp(long num1, int sign, long num2)
	{
		return false;
	}

	public static int Col(int ope, int original, int value)
	{
		return 0;
	}

	public static string GetDIRString(int dir)
	{
		return null;
	}

	public static int Pow(int loop, int value)
	{
		return 0;
	}

	public static void Gc()
	{
	}

	public static int Bezier(long x1, long x2, long x3, int t)
	{
		return 0;
	}

	public static bool CheckHitPointRect2(int x, int y, int rcx, int rcy, int rcw, int rch)
	{
		return false;
	}

	public static void ShowDialog(string str)
	{
	}

	public static void Log(object obj)
	{
	}

	public static void Log(long val)
	{
	}

	public static void Log()
	{
	}

	public static void Log(string str)
	{
	}

	public static sbyte GetDir(int x, int y)
	{
		return 0;
	}

	public static bool BitCheck(long value, long bit)
	{
		return false;
	}

	public static int BitON(int value, int bit)
	{
		return 0;
	}

	public static int BitOFF(int value, int bit)
	{
		return 0;
	}

	public static int GetPageMax(int size, int onePageMax)
	{
		return 0;
	}

	public static int GetRatioValue(int value, int minRatio, int maxRatio)
	{
		return 0;
	}

	public static int GetRatio(double now, double max)
	{
		return 0;
	}

	public static int GetRatio(long now, long max)
	{
		return 0;
	}

	public static int GetRatio(double now, double max, int range)
	{
		return 0;
	}

	public static int GetRatio(long now, long max, int range)
	{
		return 0;
	}

	public static int GetNumWidth(long num)
	{
		return 0;
	}

	public static long Length(long x1, long y1, long x2, long y2)
	{
		return 0L;
	}

	public static float Length(float x1, float y1, float x2, float y2)
	{
		return 0f;
	}

	public static void ArrayChange(int[] list, int index1, int index2)
	{
	}

	public static void ArrayChange(Vector list, int index1, int index2)
	{
	}

	public static int[] GetCopyIntArray(int[] ary)
	{
		return null;
	}

	public static float Sin(int angle)
	{
		return 0f;
	}

	public static float Cos(int angle)
	{
		return 0f;
	}

	public static double GetDegree(double x, double y, double x2, double y2)
	{
		return 0.0;
	}

	public static void setCalendar(JCalendar cal, int year, int month, int day, int hour, int min, int sec)
	{
	}

	private static int GetRand(int range)
	{
		return 0;
	}

	public static int Random(int range)
	{
		return 0;
	}

	public static T Random<T>(Array ary)
	{
		return default;
	}

	public static T Random<T>(List<T> list)
	{
		return default;
	}

	public static int GetRand(int range1, int range2)
	{
		return 0;
	}

	public static int GetRand(int[] range)
	{
		return 0;
	}

	public static int[] GetRandTable(int max)
	{
		return null;
	}

	public static int[] GetRandTable(int min, int max)
	{
		return null;
	}

	public static bool CheckLength(bool[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(bool[][] ary, int ix, int iy)
	{
		return false;
	}

	public static bool CheckLength(object[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(int[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(int[][] ary, int ix, int iy)
	{
		return false;
	}

	public static bool CheckLength(short[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(sbyte[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(sbyte[][] ary, int ix, int iy)
	{
		return false;
	}

	public static bool CheckLength(byte[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(byte[][] ary, int ix, int iy)
	{
		return false;
	}

	public static bool CheckLength(Vector ary, int index)
	{
		return false;
	}

	public static bool CheckLength(object[][] ary, int ix, int iy)
	{
		return false;
	}

	public static bool CheckLength<T>(Vector<T> ary, int index)
	{
		return false;
	}

	public static bool CheckLength<T>(List<T> ary, int index)
	{
		return false;
	}

	public static void WriteIntArray(OutputStream os, int[] ary)
	{
	}

	public static void WriteIntList(OutputStream os, List<int> ary)
	{
	}

	public static void WriteExIntArray(OutputStream os, SecureInt[] ary)
	{
	}

	public static int[] ReadIntArray(InputStream var_in)
	{
		return null;
	}

	public static List<int> ReadIntList(InputStream var_in)
	{
		return null;
	}

	public static SecureInt[] ReadExIntArray(InputStream var_in)
	{
		return null;
	}

	public static void WriteIntDoubleArray(OutputStream var_out, int[][] array)
	{
	}

	public static int[][] ReadIntDoubleArray(InputStream var_in)
	{
		return null;
	}

	public static void WriteLongArray(OutputStream var_out, long[] ary)
	{
	}

	public static void WriteExLongArray(OutputStream var_out, SecureLong[] ary)
	{
	}

	public static long[] ReadLongArray(InputStream var_in)
	{
		return null;
	}

	public static SecureLong[] ReadExLongArray(InputStream var_in)
	{
		return null;
	}

	public static void WriteLongDoubleArray(OutputStream var_out, long[][] ary)
	{
	}

	public static long[][] ReadLongDoubleArray(InputStream var_in)
	{
		return null;
	}

	public static void WriteByteArray(OutputStream os, sbyte[] ary)
	{
	}

	public static sbyte[] ReadByteArray(InputStream var_in)
	{
		return null;
	}

	public static void WriteByteDoubleArray(OutputStream os, sbyte[][] ary)
	{
	}

	public static sbyte[][] ReadByteDoubleArray(InputStream var_in)
	{
		return null;
	}

	public static void WriteShortArray(OutputStream os, short[] ary)
	{
	}

	public static short[] ReadShortArray(InputStream var_in)
	{
		return null;
	}

	public static void WriteIntArrayLength(OutputStream os, int[] ary)
	{
	}

	public static int[] ReadIntArrayLength(InputStream var_in, int[] def)
	{
		return null;
	}

	public static string ConvBlockWord(string str)
	{
		return null;
	}

	public static void InitFpsBoost()
	{
	}

	public static int GetFpsSkipNum()
	{
		return 0;
	}

	public static bool CheckFpsBoost()
	{
		return false;
	}

	public static void OpenGooglePlayBrowser(string destPackageName, string srcPackageName, string referrerName)
	{
	}

	public static void OpenAmazonStoreBrowser(string destPackageName, string srcPackageName, string referrerName)
	{
	}

	public static bool IsIllegalBuildTime()
	{
		return false;
	}

	public static long GetApkBuildTime()
	{
		return 0L;
	}

	public static string FormatDateString(long timeVal)
	{
		return null;
	}

	public static void GC()
	{
	}

	public static int[] SetOffsetPosCenter(Graphics g, int object_w, int object_h)
	{
		return null;
	}

	public static int[] SetOffsetPosCenter(Graphics g, int object_w, int object_h, int offSet_y)
	{
		return null;
	}

	public static int[] SetOffsetPosCenter(Graphics g, int object_w, int object_h, int offSet_y, int drawArea_h)
	{
		return null;
	}

	public static int[] GetAnchorPos(int object_w, int object_h, int offSet_x, int offSet_y, int drawArea_w, int drawArea_h, int anchor)
	{
		return null;
	}

	public static void SetOffsetPos(Graphics g, int x, int y)
	{
	}

	public static void FillBox2(Graphics g, int x, int y, int w, int h, int borderColor1, int bgColor)
	{
	}

	public static void FillBox3(Graphics g, int x, int y, int w, int h, int borderColor1, int borderColor2, int bgColor)
	{
	}

	public static int[] ClipArea(Graphics g, float x, float y, float w, float h)
	{
		return null;
	}

	public static int[] ClipArea(float clipX, float clipY, float clipW, float clipH, float x, float y, float w, float h)
	{
		return null;
	}
}
