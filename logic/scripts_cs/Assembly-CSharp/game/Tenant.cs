using data;
using java.io;
using java.util;
using kairo.unity.m3d4.util3d;
using kairo.unity.ui;
using main;

namespace game;

public class Tenant
{
	public static AppData apdat_;

	private static UserData udat_;

	public int objId_;

	public int tenantUId_;

	public int tenantDataId_;

	public int state_;

	public int stateCnt_;

	public int dungeonProgress_;

	public int dungeonCntMax_;

	public Vector<int[]> dungeonObjList_;

	public int treasureLv_;

	public int build_townPopular;

	public int flag_;

	public Vector<Character2> tenantUserList_;

	public Vector<int[]> tenantFukidashi;

	public int rotate_;

	public int[] baseAddress_;

	public int[] bonusValue_;

	public int myHomeCharaDataId_;

	public int buildMyHomeEvent_;

	public int[][] records_;

	public Vector<int[]> tenantBonusList_;

	public int buildTime_;

	public int[] strenBonusData;

	public int[] paramI_;

	public Mapchip[] mapchips_;

	public int value1_;

	public int tenantNum_;

	public const int STATE_BUILD = 0;

	public const int STATE_NORMAL = 1;

	public const int STATE_QUEST_CLEAR = 2;

	public const int FLG_NOT_GOTHROUGH = 1;

	public const int DUNGEON_DISP_TIME = 56;

	public const int DUNGEON_DISP_ANIME_TIME = 26;

	public const int DUNGEON_POINT_MAX = 1000;

	public const int DUNGEON_POINT_ADD = 142;

	public const int DUNGEON_LV_MIN = 1;

	public const int DUNGEON_LV_MAX = 9;

	public const int TFP_TYPE = 0;

	public const int TFP_CNT = 1;

	public const int TSTRENBONUS_ITEM = 0;

	public const int TSTRENBONUS_MONTH = 1;

	public const int TSTRENBONUS_MAX = 2;

	public const int TSTRENBONUS_ITEMNUM = 5;

	public const int TSTRENBONUS_MONTHNUM = 36;

	public int[] old_bonusValue_;

	public bool flg_bonus_;

	public int work_value_;

	public static readonly int[][] TF_DAT;

	public static readonly int[][] TF_DAT2;

	public const int PARAMI_STOPSHIPPLACE_FLAG = 0;

	public const int PARAMI_DUNGEON_GETTRESURE00 = 1;

	public const int PARAMI_DUNGEON_GETTRESURE01 = 2;

	public const int PARAMI_DUNGEON_CAMEARAPOS = 3;

	public const int PARAMI_DUNGEON_MOVESTATE = 4;

	public const int PARAMI_DUNGEON_MOVESTATECNT = 5;

	public const int PARAMI_DUNGEON_MOVEPOS1 = 6;

	public const int PARAMI_DUNGEON_MOVEPOS2 = 7;

	public const int PARAMI_WAITPLACE_STATE = 8;

	public const int PARAMI_WAITPLACE_STATECNT = 9;

	public const int PARAMI_WAITPLACE_RESERVE_CHARAID1 = 10;

	public const int PARAMI_WAITPLACE_RESERVE_CHARAID2 = 11;

	public const int PARAMI_WAITPLACE_TALKPREPARE_OK = 12;

	public const int PARAMI_TENANTUSE_STATE = 13;

	public const int PARAMI_TENANTUSE_STATECNT = 14;

	public const int PARAMI_TENANTUSE_RESULT = 15;

	public const int PARAMI_TENANTUSE_METER_VALUE = 16;

	public const int PARAMI_TENANTUSE_METER_VALUE_INIT = 17;

	public const int PARAMI_TENANTUSE_METER_ADD = 18;

	public const int PARAMI_TENANTUSE_METER_ADD_REST = 19;

	public const int PARAMI_TENANTUSE_GETBONUS_HAVENUM = 20;

	public const int PARAMI_TENANTUSE_GETBONUS_GETNUM = 21;

	public const int PARAMI_TENANTUSE_GETBONUS_CNT = 22;

	public const int PARAMI_TENANTUSE_GETPOINT_CNT = 23;

	public const int PARAMI_TENANTUSE_GETPOINT_ADD = 24;

	public const int PARAMI_GETBONUS_EFF_STATE = 25;

	public const int PARAMI_GETBONUS_EFF_STATECNT = 26;

	public const int PARAMI_GETBONUS_EFF_START_HAVENUM = 27;

	public const int PARAMI_DUNGEON_MONSTERRANK = 28;

	public const int PARAMI_FARM_ITEM = 29;

	public const int PARAMI_MAPCHIP_ROAD_DATAID = 30;

	public const int PARAMI_MAPCHIP_ROAD_FRAME = 31;

	public const int PARAMI_MAPCHIP_GROUND_DATAID = 32;

	public const int PARAMI_MAPCHIP_GROUND_FRAME = 33;

	public const int PARAMI_MAX = 34;

	public int[][] deserializeFinal_tenantUserParam_;

	private static int[] temp_cpos;

	private const int LVUP_ONE_TIME = 15;

	private const int LVUP_ONE_JAMPTIME = 10;

	private const int RESIDENT_ONE_TIME = 15;

	private const int RESIDENT_ONE_JAMPTIME = 10;

	private static readonly int[] MYHOME_TIME;

	private static readonly int[] MYHOME_FRAME;

	private static readonly int[][] MYHOME_OFF;

	private static int[] temp_centerSpos;

	public static int[][][][] GROUNDROAD_CH_ADDRESS;

	public static int[][][] GROUNDROAD_CH_ADDRESS_SIZE2_SP;

	public static int[] TENANTAURA_ANIME;

	public static int[] TENANTAURA_SEBF;

	private static int[] work_centerSpos;

	public static readonly int[] EFF_TENANT_OPEN_TIME;

	public static readonly int[] EFF_TENANT_TEFF_UP_TIME;

	public static readonly int[] EFF_TENANT_TEFF_DOWN_TIME;

	public const int TF_TYPE_OPEN = 0;

	public const int TF_TYPE_UP_PRICE = 1;

	public const int TF_TYPE_UP_QUALITY = 2;

	public const int TF_TYPE_UP_CHARM = 3;

	public const int TF_TYPE_DOWN_PRICE = 4;

	public const int TF_TYPE_DOWN_QUALITY = 5;

	public const int TF_TYPE_DOWN_CHARM = 6;

	public const int TF_TYPE_EQUIP_STOCK = 7;

	public static readonly int[] TF_END_TIME;

	private static int[][] TENANTFUKIDASHI_EFFDATA;

	private const int TENANTFUKIDASHI_INDEX_TIME = 0;

	private const int TENANTFUKIDASHI_INDEX_BACK_SEBF = 1;

	private const int TENANTFUKIDASHI_INDEX_BACK_AY = 2;

	private const int TENANTFUKIDASHI_INDEX_UP_SEBF = 3;

	private const int TENANTFUKIDASHI_INDEX_DRAWINFO = 4;

	private const int TENANTFUKIDASHI_INDEX_SHINEPATTERN = 5;

	private static int[][][] TENANTFUKIDASHI_SHINEPATTERN;

	private static Balloon tmpBalloon_eff_;

	private static Balloon tmpBalloon_;

	private Vector<int[]> vacantPierInfoList;

	public static int[] DUNGEONSEARCH_ITEM_ANIME;

	public static int[] QUESTCLEAR_FUKIDASHITIME;

	private static Vector3D work_monsterFarmPos;

	public const int MONSTERFARM_REGISTMAX = 5;

	private static Vector<Character2> work_registMonsterFarm_monsterList;

	private static Vector<Tenant> work_registMonsterFarm_farmList;

	public const int WAITPLACESTATE_NONE = 0;

	public const int WAITPLACESTATE_RESERVE1 = 1;

	public const int WAITPLACESTATE_RESERVE2 = 2;

	public const int WAITPLACESTATE_TALK = 3;

	public static int[] WAITPLACE_TALK_ANIME;

	private const int WAITPLACE_TALK_INDEX_00_WAIT = 0;

	private const int WAITPLACE_TALK_INDEX_01_STR = 1;

	private const int WAITPLACE_TALK_INDEX_02_WAIT = 2;

	private const int WAITPLACE_TALK_INDEX_03_STR = 3;

	private const int WAITPLACE_TALK_INDEX_04_WAIT = 4;

	public const int WAITINGPLACE_SELECTTYPE_FORCE = 0;

	public const int WAITINGPLACE_SELECTTYPE_TENANT = 1;

	public const int WAITINGPLACE_SELECTTYPE_NOTSELECT = 2;

	private static Vector3D work_waitPlace_standPos;

	public const int GETBONUS_EFFSTATE_NONE = 0;

	public const int GETBONUS_EFFSTATE_EFFECT = 1;

	public const int GETBONUS_EFFSTATE_WAIT = 2;

	public const int GETBONUS_EFF_CHECK_TIME = 5;

	private static Vector<ItemData> work_getBonusItemDataList;

	public static int[] TENANTUSE_ANIME_TIME;

	public const int TENANTUSE_ANIME_00_NONE = 0;

	public const int TENANTUSE_ANIME_01_WAIT = 1;

	public const int TENANTUSE_ANIME_02_METER = 2;

	public const int TENANTUSE_ANIME_03_WAIT = 3;

	public const int TENANTUSE_ANIME_04_METERADD = 4;

	public const int TENANTUSE_ANIME_05_WAIT = 5;

	public static int[] TENANTUSE_METERADD_BASE;

	public const int TENANTUSE_METER_MAX = 100;

	public const int TENANTUSE_METERNUM_MAX = 15;

	public static int[] TENANTUSE_GETPOINT_ANIME_TIME;

	public const int TENANTUSE_GETPOINT_ANIME_H = 17;

	private static int[] tenantUse_spos;

	public const int TENANTUSE_BONUSITEM_H = 4;

	public static readonly int[] TENANTUSE_BONUSITEM_ANIME;

	public static int[] TENANTUSE_BONUSITEM_OY_SPOS;

	public static int[] TENANTUSE_BONUSITEM_OY_CPOS;

	private static Balloon balloon_eff_ => null;

	private static Balloon balloon_ => null;

	public static void Setting()
	{
	}

	public void Init()
	{
	}

	public void Init_param(int tenantDataId, int[] baseAddress)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void Deserialize_final()
	{
	}

	public void Draw_dynamicRender_afterZSort(Graphics g)
	{
	}

	public void Draw_dungeonMeter(Graphics g, int dx, int dy)
	{
	}

	public static int Get_dungeonProgressRate(int value)
	{
		return 0;
	}

	public static int Get_dungeonProgressValue(int progressRate)
	{
		return 0;
	}

	public void ChangeState(int nextState)
	{
	}

	public static int GetTenantDataUniqueId(int tenantDataId)
	{
		return 0;
	}

	public bool Is_dungeon()
	{
		return false;
	}

	public void Update()
	{
	}

	public void Add_tenantUseChara(Character2 chara)
	{
	}

	public void Remove_tenantUseChara(Character2 chara)
	{
	}

	public TenantData Get_tenantData()
	{
		return null;
	}

	public int[] GetCenterSpos()
	{
		return null;
	}

	public string GetDungeonName()
	{
		return null;
	}

	public void RecordAddMoney(int value)
	{
	}

	public void RecordSubMoney(int value)
	{
	}

	public void RecordReset()
	{
	}

	public int GetRecordIncome()
	{
		return 0;
	}

	public bool Check_drawGroundRoad()
	{
		return false;
	}

	public void Set_objId(int objId)
	{
	}

	public int Get_objId()
	{
		return 0;
	}

	public static int Get_uniqueId()
	{
		return 0;
	}

	public static Tenant Get_tenant_fromObjId(int objId)
	{
		return null;
	}

	public void Set_tenantAuraInfo(ref int sebF, ref int balloonAy)
	{
	}

	public int[] Get_centerSpos()
	{
		return null;
	}

	public void Regist_fukidashi(int type)
	{
	}

	public void Regist_fukidashi(int type, int index)
	{
	}

	public void Update_fukidashi()
	{
	}

	private void Draw_fukidashi(Graphics g)
	{
	}

	private void Draw_tenantFukidashiEffect(Graphics g, int ox, int oy, int fukidashiId, int updateCnt)
	{
	}

	public static void Draw_fukidasi_cpos(Graphics g, int dx, int dy, string str, bool colorRed)
	{
	}

	public static void Draw_text_house_icon_fukidasi_cpos(Graphics g, int dx, int dy, string str, bool color)
	{
	}

	public static void Draw_text_none_fukidasi_cpos(Graphics g, string str, int dx, int dy, int dw, int color1, int color2, int fontSize, int anchor, int outlineQuality, float outlineWidth)
	{
	}

	public void Regist_pierStopPlace(int index)
	{
	}

	public void Reset_pierStopPlace(int index)
	{
	}

	public bool Is_existVacantPierStopPlace()
	{
		return false;
	}

	public Vector<int[]> Get_vacantPierInfoList()
	{
		return null;
	}

	private void Update_build()
	{
	}

	private void Update_normal_questDungeon()
	{
	}

	private void Update_quest_clear()
	{
	}

	public Vector3D Get_monsterFarmRandomPos()
	{
		return null;
	}

	public static void Proc_registMonsterFarmAll2(bool popup = false)
	{
	}

	public void Proc_removeMonsterFarm()
	{
	}

	public void Regist_monsterFarm(Character2 monster)
	{
	}

	public void Remove_monsterFarm(Character2 monster)
	{
	}

	public int Get_monsterFarm_registNum()
	{
		return 0;
	}

	public void Init_waitPlace()
	{
	}

	private void Change_waitingPlaceState(int waitingPlaceState)
	{
	}

	public void Update_waitPlace()
	{
	}

	public bool Regist_waitPlace(Character2 chara)
	{
		return false;
	}

	public int Get_waitPlace_selectType()
	{
		return 0;
	}

	public int Get_waitPlace_charaIndex(Character2 chara)
	{
		return 0;
	}

	public Vector3D Get_waitPlace_standPos(Character2 chara)
	{
		return null;
	}

	public int Get_waitPlace_direct(Character2 chara)
	{
		return 0;
	}

	public void Regist_waitPlace_talkPrepareOk(Character2 chara)
	{
	}

	public void Set_myHomeCharaData(CharacterData characterData)
	{
	}

	public CharacterData Get_myHomeCharaData()
	{
		return null;
	}

	public int Get_myHomeCharaDataId()
	{
		return 0;
	}

	public bool Is_myHomeCharaData(CharacterData charaData)
	{
		return false;
	}

	public void Proc_getTenantBonusItem()
	{
	}

	private void Change_getBonus_effState(int state)
	{
	}

	public void Update_getBonus_eff()
	{
	}

	public static void Proc_getBonusItem_collectAll()
	{
	}

	public void Init_tenantUse()
	{
	}

	public bool Update_tenantUse()
	{
		return false;
	}

	private void Change_tenantUseState(int nextState)
	{
	}

	private void Draw_tenantUse(Graphics g, int ox, int oy)
	{
	}

	public static int Get_tenantUse_meterRate(int value)
	{
		return 0;
	}

	public int Get_tenantUse_meterMapchipIndex()
	{
		return 0;
	}

	public ItemData Get_setUseGetItem()
	{
		return null;
	}

	public static int Get_tenantUseAnimeSumTime()
	{
		return 0;
	}

	public int Get_farmMonthCost()
	{
		return 0;
	}

	public int Get_farmMonthCost(ItemData itemData)
	{
		return 0;
	}

	public void Proc_checkDungeonObj()
	{
	}
}
