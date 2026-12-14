using game;
using main;

namespace data;

public class CharaFukidashiData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string tag_;

	public int spProcType_;

	public int dispRate_;

	public int dispTime_;

	public int wait_;

	public string[] comment_;

	public const int FLAG_STRCOLOR_RED = 1;

	private static string work_translateStr;

	public CharaFukidashiData()
	{
	}

	public CharaFukidashiData(string src)
	{
	}

	public void Load(string src)
	{
	}

	public static void Setting()
	{
	}

	public void ChangeState(int nextState)
	{
	}

	public bool IsSpProc(int spProcType)
	{
		return false;
	}

	private static void Add_translateStr(string str)
	{
	}

	public static void LogOut_translateStr()
	{
	}
}
