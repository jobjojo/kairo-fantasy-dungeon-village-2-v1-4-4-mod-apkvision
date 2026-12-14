using game;
using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace data;

public class AsEventData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string tag_;

	public string name_;

	public int xlsEva_;

	public int xls_appearImage_value_;

	public int xls_appearImage_worldMap_;

	public int xls_appearImage_tenantDataId_;

	public int townRank_;

	public int spProcType_;

	public int icon_;

	public int iconBig_;

	public int type_;

	public int efType_;

	public int efDetail_;

	public int price_;

	public int efValue_;

	public string explain_;

	public string explain2_;

	public int[][] attributeParam_;

	public int drawOrder_;

	public int[] paramI_;

	public Vector<int[]> elementList_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int FLAG_INIT = 1;

	public const int FLAG_ONCE = 2;

	public const int FLAG_ACTASEVENT = 4;

	public const int FLAG_AUTOSETDATA = 8;

	public const int EFTYPE_NICONICO = 0;

	public const int EFTYPE_PARAM = 1;

	public const int EFTYPE_REPUTAION = 2;

	public const int EFTYPE_EXTEND = 3;

	public const int EFTYPE_FESTIVAL = 4;

	public const int EFTYPE_MPOT_EXTEND = 5;

	public const int EFTYPE_MPOT_INTRODUCE = 6;

	public const int EFTYPE_MONSTER_SATISFY = 7;

	public const int EFTYPE_BUILD_PORT = 8;

	public const int PARAMI_GAMEFLAG = 0;

	public const int PARAMI_ACTNUM = 1;

	public const int PARAMI_MAX = 2;

	public static AsEventData data_extend1;

	public static AsEventData data_buildPort;

	public const int ELEMENTINDEX_00_ATTRIBUTEID = 0;

	public const int ELEMENTINDEX_01_FIXVALUE = 1;

	public const int ELEMENTINDEX_02_TEMPVALUE = 2;

	public const int ELEMENTINDEX_03_UPMONTHNUM = 3;

	public const int ELEMENTINDEX_MAX = 4;

	private const int ATTRIBUTE_FIXRATE = 0;

	private const float ATTRIBUTE_TEMPVALUE_MONTHRATE = 0.85f;

	public const int ATTRIBUTE_UPMONTHNUM = 8;

	public const int ATTRIBUTE_UPMONTHNUM2 = 4;

	public const int GAMEFLAG_ACT = 1;

	public Vector<int[]> checkDataList;

	public const int SPPROCTYPE_MOVING_REFLESH = 1;

	public AsEventData()
	{
	}

	public AsEventData(string src)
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

	public void Set_asEventParam(CharacterData charaData)
	{
	}

	public void Set_asEventParam_friendMonster(MonsterData monsterData)
	{
	}

	public void Add_attributeParam()
	{
	}

	public void Update_attributeParamMonth()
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

	public int Get_cost()
	{
		return 0;
	}

	public static void Draw_bigIcon(Graphics g, int ox, int oy, int iconId)
	{
	}
}
