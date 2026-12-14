using game;
using java.io;
using java.util;
using main;

namespace data;

public class WeaponData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string tag_;

	public string name_;

	public int xlsEva_;

	public int xls_appearImage_value_;

	public int spProcType_;

	public int weaponType_;

	public int[] iconParam_;

	public int imgId_;

	public int missibleObjImg_;

	public int[][] handleOffset_;

	public int rankQuest_;

	public int chargeType_;

	public int length_;

	public int chargeNumMax_;

	public int missRateMin_;

	public int missRateMax_;

	public int[] chargeSelectRate_;

	public int price_;

	public int[] eq_param_;

	public int presentType_;

	public int[][] weaponSkillParam_;

	public int older_;

	public int[] paramI_;

	public const int PARAMI_GAMEFLAG = 0;

	public const int PARAMI_HAVENUM = 1;

	public const int PARAMI_LV = 2;

	public const int PARAMI_MAX = 3;

	public const int GAMEFLAG_QUESTNEW = 1;

	public const int FLAG_INIT = 1;

	public const int FLAG_FIREST_QUESTTRESURE = 2;

	public const int FLAG_BONUS_PRESENT = 4;

	public const int FLAG_BONUS_MAGICPOT = 8;

	public const int FLAG_COST_DIAPOINT = 16;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int CHARGETYPE_SLASH = 0;

	public const int CHARGETYPE_BOW = 1;

	public const int CHARGETYPE_SPEAR = 2;

	public const int CHARGETYPE_GREATSWORD = 3;

	public const int CHARGETYPE_GUN = 4;

	public const int CHARGETYPE_PUNCH = 5;

	public int value1_;

	public static string[] WEAPON_CHARGETYPE_NAME;

	public static int[][][][] WEAPON_WALK_POS;

	public static int[][][][] WEAPON_SLASH_POS;

	public static int[][][][] WEAPON_SPEAR_POS;

	public static int[][][][] WEAPON_MAGIC_POS;

	public static int[] WEAPON_CHARGE_SEB;

	public static int MAGIC_LENGTH;

	public static int MAGIC_LENGTH_ADDRESS;

	public static int ITEM_LENGTH;

	public static int[][] WEAPON_CHARGEROLL_TIME;

	public const int WEAPONTYPE_SORD = 0;

	public const int WEAPONTYPE_AX = 1;

	public const int WEAPONTYPE_WAND = 2;

	public const int WEAPONTYPE_SPEAR = 3;

	public const int WEAPONTYPE_RAPIR = 4;

	public const int WEAPONTYPE_BOW = 5;

	public const int WEAPONTYPE_GUN = 6;

	public const int WEAPONTYPE_PUNCH = 7;

	public static string[] WEAPONTYPE_NAME;

	public static WeaponData data_firstQuestWeaponData;

	public static WeaponData data_punchData;

	public static int[][] data_paramInfo;

	public int[] workAry_;

	private static Vector buyListRankUp;

	private static Vector buyListRankSame;

	private static Vector buyList;

	public const int SPPROCTYPE_PUNCH = 2;

	public const int SPPROCTYPE_BIGWEAPON = 4;

	public const int SPPROCTYPE_PRESENT = 8;

	public const int SPPROCTYPE_NOTUSE = 16;

	public const int SPPROCTYPE_KINGSORD = 32;

	public const int EQP_HP = 0;

	public const int EQP_CHARGE = 1;

	public const int EQP_PROTECT = 2;

	public const int EQP_MAGIC = 3;

	public const int EQP_MAX = 4;

	private int[] work_equipParamAry_;

	public const int LV_MIN = 1;

	public const int LV_MAX = 99;

	public Vector<int[]> checkDataList;

	public const int WEAONTYPE_SORD = 0;

	public const int WEAONTYPE_AX = 1;

	public const int WEAONTYPE_WAND = 2;

	public const int WEAONTYPE_SPEAR = 3;

	public const int WEAONTYPE_RAPIA = 4;

	public const int WEAONTYPE_BOW = 5;

	public const int WEAONTYPE_GUN = 6;

	public const int WEAONTYPE_PUNCH = 7;

	public static int[][] WEAPON_XLS_SETDATA;

	public WeaponData()
	{
	}

	public WeaponData(string src)
	{
	}

	public static void Setting()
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

	public static int GetBuyItemDataId(int distinctionIndex, CharacterData characterData, int slot)
	{
		return 0;
	}

	public int Get_presentPrice()
	{
		return 0;
	}

	public bool IsSpProc(int spProcType)
	{
		return false;
	}

	public bool Is_punchData()
	{
		return false;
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

	public int Get_equipParam(int equipParamId)
	{
		return 0;
	}

	public int Get_equipParam(int equipParamId, int lv)
	{
		return 0;
	}

	public int[] Get_equipParamAry()
	{
		return null;
	}

	public int[] Get_equipParamAry(int lv)
	{
		return null;
	}

	public void Add_lv()
	{
	}

	public int Get_lv()
	{
		return 0;
	}

	public string Get_iconPicStr()
	{
		return null;
	}

	public string Get_name(bool pic = false)
	{
		return null;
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

	public void On_weaponFindOkFlag()
	{
	}

	public bool Is_weaponType(int weaponType)
	{
		return false;
	}

	public static void Set_weaponXlsEva()
	{
	}

	public bool Is_costTypeDiaPoint()
	{
		return false;
	}
}
