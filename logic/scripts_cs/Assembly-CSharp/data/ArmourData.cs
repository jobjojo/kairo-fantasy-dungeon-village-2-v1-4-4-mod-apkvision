using game;
using java.io;
using java.util;
using main;

namespace data;

public class ArmourData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string tag_;

	public string name_;

	public int xlsEva_;

	public int xls_appearImage_value_;

	public int xls_appearImage_worldMap_;

	public int spProcType_;

	public int type_;

	public int[] iconParam_;

	public int rankQuest_;

	public int price_;

	public int[] eq_param_;

	public int presentType_;

	public int older_;

	public int[] paramI_;

	public const int PARAMI_GAMEFLAG = 0;

	public const int PARAMI_HAVENUM = 1;

	public const int PARAMI_MAX = 2;

	public const int GAMEFLAG_QUESTNEW = 1;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int FLAG_INIT = 1;

	public const int FLAG_BONUS_PRESENT = 2;

	public const int FLAG_BONUS_MAGICPOT = 4;

	public const int TYPE_HEAD = 0;

	public const int TYPE_SHIELD = 1;

	public const int TYPE_ARMOUR = 2;

	public int[] workAry_;

	public const int SPPROCTYPE_PRESENT = 1;

	public Vector<int[]> checkDataList;

	public ArmourData()
	{
	}

	public ArmourData(string src)
	{
	}

	public void Load(string src)
	{
	}

	public void NewGame()
	{
	}

	public void Init()
	{
	}

	public void ChangeState(int state)
	{
	}

	public override void Serialize(OutputStream os)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}

	public int GetPresentPrice()
	{
		return 0;
	}

	public int Get_haveNum()
	{
		return 0;
	}

	public void Add_haveNum(int add)
	{
	}

	public void Set_haveNum(int value)
	{
	}

	public string Get_iconPicStr()
	{
		return null;
	}

	public string Get_name(bool pic = false)
	{
		return null;
	}

	public bool IsSpProc(int spProcType)
	{
		return false;
	}

	public void Add_checkDataList(int type, params int[] ary)
	{
	}

	public void Reset_checkDataList()
	{
	}

	public string Get_checkDataStr()
	{
		return null;
	}
}
