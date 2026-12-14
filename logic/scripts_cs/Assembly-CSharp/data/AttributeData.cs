using game;
using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace data;

public class AttributeData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string tag_;

	public string name_;

	public int spProcType_;

	public int itemDataId_;

	public int fileId_;

	public int[] iconParams_;

	public int eva_rare_;

	public int rareId_;

	public int[][] execsScript_;

	public int popularUpType_;

	public int[] paramI_;

	public const int PARAMI_ATTRIBUTEVALUE_MONTH_NOW = 0;

	public const int PARAMI_ATTRIBUTEVALUE_MONTH_PRI = 1;

	public const int PARAMI_BONUS_INDEX = 2;

	public const int PARAMI_BONUS_WINDOWNUM = 3;

	public const int PARAMI_MAX = 4;

	public const int FLAG_INIT = 1;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public Vector<int[]> elementList_;

	public int value1_;

	public static AttributeData data_danger;

	public const int SPPROCTYPE_DANGER = 1;

	public const int ELEMENTID_TENANT = 0;

	public const int ELEMENTID_TENANT_SERVICE = 1;

	public const int ELEMENTID_JOB = 2;

	public const int ELEMENTID_ITEM = 3;

	public const int ELEMENTID_ASEVENT = 4;

	public const int ELEMENTID_MAGICPOT = 5;

	public const int ELEMENTID_MONSTER = 6;

	public const int ELEMENTID_QUEST = 7;

	public const int ELEMENTID_ROAD = 8;

	public const int ELEMENTID_CHARADOWNNUM = 9;

	public const int ELEMENTID_MAX = 10;

	public static string[] ELEMENT_NAME;

	public const int ELEMENTINDEX_00_ELEMENTID = 0;

	public const int ELEMENTINDEX_01_DATAID = 1;

	public const int ELEMENTINDEX_02_POINT = 2;

	public const int ELEMENTINDEX_MAX = 3;

	private static int[] RANK_DATA;

	private static int[] RANKING_UPPOPULAR_DATA;

	public Vector<ContestData> work_contestDataList_;

	public Vector<AreaCharaData> work_areaCharaDataList_;

	public AttributeData()
	{
	}

	public AttributeData(string src)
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

	public bool IsSpProc(int spProcType)
	{
		return false;
	}

	public void Add_elementParam(int elementId, int dataId, int point)
	{
	}

	public int Get_elementPointSum()
	{
		return 0;
	}

	public void Draw_icon(Graphics g, int ox, int oy)
	{
	}

	public string Get_drawIconPic()
	{
		return null;
	}

	public static void Draw_elementIcon(Graphics g, int ox, int oy, int elementId)
	{
	}

	public static string Get_elementName(int elementId, int dataId)
	{
		return null;
	}

	public static void Adjust_xlsData(Vector<int[]> elementList, int multiValue)
	{
	}

	public static void Adjust_xlsData_element(int elementId, int multiValue, int dataId = -1)
	{
	}

	public static void Logout_townAttributeParam()
	{
	}

	private static void Logout_townAttributeParam_work(int elementId, ref int[][] attributeAry, ref string str_temp2)
	{
	}

	public void Proc_checkBonus()
	{
	}

	public int Get_attributeBonusValue(bool isDraw = false)
	{
		return 0;
	}

	public int Get_rankingScore()
	{
		return 0;
	}

	public static int Get_rankingScoreRank(int score)
	{
		return 0;
	}

	public static int Get_rankingUpPopular(int rank)
	{
		return 0;
	}

	public ItemData Get_itemData()
	{
		return null;
	}

	public static void Edit_multiAttributeDataTop(AttributeData attributeData, int multiValue)
	{
	}

	private static void Edit_multiAttributeData(int elementId, ref int[][] attributeAry, AttributeData attributeData, int multiValue)
	{
	}

	private static void Edit_multiAttributeData_info(int elementId, ref int[][] attributeAry, int multiValue)
	{
	}

	public static void Edit_multiAttributeDataTop_info(int elementId, int dataId, int multiValue)
	{
	}

	public void Init_attributeDataCheck()
	{
	}

	public void Add_contestDataList(ContestData contestData)
	{
	}

	public void Add_areaCharaDataList(AreaCharaData areaCharaData)
	{
	}

	public int Get_attributeDataCheck_elementNum()
	{
		return 0;
	}

	public string LogOut_attributeDataCheck()
	{
		return null;
	}

	public void Add_bonusWindowNum()
	{
	}

	public int Get_bonusWindowNum()
	{
		return 0;
	}

	public static int Get_bonusWindowTotalNum()
	{
		return 0;
	}
}
