using game;
using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace data;

public class ItemData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string tag_;

	public string name_;

	public int xlsEva_;

	public int xls_appearImageValue_;

	public int spProcType_;

	public int type_present_;

	public int type_paramUp_;

	public int[] iconParam_;

	public int iconBackId_;

	public int magicIndex_;

	public int rank_shop_;

	public int rank_quest_;

	public int[] xls_tenantItemRate_;

	public int[] tenantItemUp_;

	public int[] xls_mpotValueRate_;

	public int[] mpotValue_;

	public int presentValue_;

	public int init_haveNum_;

	public int init_restNum_;

	public int price_;

	public int priceDiamondPoint_;

	public int stockMax_;

	public int recoverValue_;

	public int older_;

	public string explain_;

	public int[][] attributeParam_;

	public int[] paramI_;

	public Vector<int[]> elementList_;

	public const int FLAG_INIT = 1;

	public const int FLAG_BONUS_PRESENT = 2;

	public const int FLAG_BONUS_MAGICPOT = 4;

	public const int PARAMI_GAMEFLAG = 0;

	public const int PARAMI_HAVE_NUM = 1;

	public const int PARAMI_REST_NUM = 2;

	public const int PARAMI_MAX = 3;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int PRESENTTYPE_HP = 0;

	public const int PRESENTTYPE_CHARGE = 1;

	public const int PRESENTTYPE_DEX = 2;

	public const int PRESENTTYPE_DEFFENCE = 3;

	public const int PRESENTTYPE_MAGIC = 4;

	public const int PRESENTTYPE_LUCK = 5;

	public const int PRESENTTYPE_MONEY = 6;

	public const int PRESENTTYPE_MPOT = 7;

	public const int PRESENTTYPE_RECOVER = 8;

	public const int PRESENTTYPE_MAGICLEARN = 9;

	public static ItemData data_farmObjDefault;

	public int[] workAry_;

	public const int ELEMENTINDEX_00_ATTRIBUTEID = 0;

	public const int ELEMENTINDEX_01_FIXVALUE = 1;

	public const int ELEMENTINDEX_02_TEMPVALUE = 2;

	public const int ELEMENTINDEX_03_UPMONTHNUM = 3;

	public const int ELEMENTINDEX_MAX = 4;

	private const int ATTRIBUTE_FIXRATE = 0;

	private const float ATTRIBUTE_TEMPVALUE_MONTHRATE = 0.85f;

	public const int ATTRIBUTE_UPMONTHNUM = 8;

	public const int ATTRIBUTE_UPMONTHNUM2 = 4;

	private static int[][] TENANTITEMUP_PLUSNUM;

	public const int GAMEFLAG_QUESTNEW = 1;

	public const int GAMEFLAG_SHOP_SEE = 2;

	public const int GAMEFLAG_FARM_FIND = 4;

	public const int SPPROCTYPE_FARM_OBJ = 1;

	public const int SPPROCTYPE_FARM_INIT = 2;

	public const int SPPROCTYPE_COSTTYPE_DIAMONDPOINT = 4;

	public const int SPPROCTYPE_PRESENT = 8;

	public const int SPPROCTYPE_FARM_DEFAULT = 16;

	public const int SPPROCTYPE_EXCHANGE_MONEY = 32;

	public Vector<int[]> checkDataList;

	private static bool[][] MONSTER_PARAMUP_DATA;

	public ItemData()
	{
	}

	public ItemData(string src)
	{
	}

	public void Load(string src)
	{
	}

	public static void Setting()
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

	public void AddItem()
	{
	}

	public void AddItem(int num)
	{
	}

	public void SubItem()
	{
	}

	public static void Draw_itemExplain(Graphics g, ItemData itemData, int dx, int dy)
	{
	}

	public void Add_attributeParam(int addNum, bool isMultiBonus = false)
	{
	}

	public void Update_attributeParamMonth()
	{
	}

	private int Get_addAttributeFixParam(int baseAddValue)
	{
		return 0;
	}

	public int Get_tenantItemUpPlusNum(int tenantParamId)
	{
		return 0;
	}

	public int Get_price(bool isBuy, int costType = 2)
	{
		return 0;
	}

	public int Get_buyCostType()
	{
		return 0;
	}

	public int Get_haveNum()
	{
		return 0;
	}

	public void Set_haveNum(int value)
	{
	}

	public void Add_haveNum(int add)
	{
	}

	public int Get_restNum()
	{
		return 0;
	}

	public void Set_restNum(int value)
	{
	}

	public void Add_restNum(int add)
	{
	}

	public bool Check_gameFlag(int flag)
	{
		return false;
	}

	public void On_gameFlag(int flag)
	{
	}

	public void Off_gameFlag(int flag)
	{
	}

	public bool IsSpProc(int spProcType)
	{
		return false;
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

	public int Get_monsterParamUpValue(int monsterParamId)
	{
		return 0;
	}
}
