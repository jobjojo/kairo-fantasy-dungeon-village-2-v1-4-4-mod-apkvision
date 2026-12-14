using game;
using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace data;

public class TenantData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string tag_;

	public string name_;

	public int xlsEva_;

	public int xls_appearImage_value_;

	public int xls_appearImage_worldMap_;

	public int xls_appearImage_shopRank_;

	public int spProcType_;

	public int icon_;

	public int type_;

	public int role_;

	public int distinctionIndex_;

	public int specialEffect_;

	public int specialValue_;

	public int category_;

	public int[] mapchipDataId_;

	public int mapchipPattern_;

	public int mapchipIndex_;

	public int buyCost_;

	private int buildCost_;

	public int buildTime_;

	public int[][] xls_tenantParam_;

	public int[] lvUpNum_;

	public int useTime_;

	public int[] effectAroundTenantType_;

	public int[] effectAroundTenantValue_;

	public int[] effectTUseType_;

	public int[] effectTUseValue_;

	public string explain_;

	public int sellTownRank_;

	public int[][] execsScript_;

	public int[] presentItemType_;

	public int[] groundRoad_direct_;

	public int[][] groundRoad_offset_;

	public int[][] attributeParam_;

	public int[] buildWindow_offPos_;

	public int eventWindowAy_;

	public int[] myHomeBonus_;

	public int drawOrder_;

	public int[] paramI_;

	public int[] tenantParam_;

	public int[] tenantParamTUseUp_;

	public int[] itemCombiFlagAry_;

	public int work_tenantNum_;

	public bool work_isExist_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_NOTHAVE = 1;

	public const int STATE_HAVE = 2;

	public const int FLAG_INIT = 1;

	public const int FLAG_INIT_NEW = 2;

	public const int FLAG_BUILDABLE = 4;

	public const int FLAG_OUTTOWN = 8;

	public const int FLAG_ROTATE = 16;

	public const int FLAG_BUILDANIME = 32;

	public const int FLAG_NOT_INCOME = 64;

	public const int FLAG_BONUS_PRESENT = 128;

	public const int FLAG_BONUS_MAGICPOT = 256;

	public const int PARAMI_GAMEFLAG = 0;

	public const int PARAMI_LV = 1;

	public const int PARAMI_HAVENUM = 2;

	public const int PARAMI_TENANTUSERNUM = 3;

	public const int PARAMI_BUILD_TOWNPOPULAR = 4;

	public const int PARAMI_MAX = 5;

	public static int tenantBuildId;

	public static int tenantBuildMode;

	public static int tenantBuildRotate;

	public static int[] firstSelectAddress;

	public const int TBMODE_B_TENANT = 0;

	public const int TBMODE_B_ROAD1 = 1;

	public const int TBMODE_B_ROAD2 = 2;

	public const int TBMODE_D_TENANT = 3;

	public const int TBMODE_D_ROAD1 = 4;

	public const int TBMODE_D_ROAD2 = 5;

	public const int TBMODE_M_TENANT1 = 6;

	public const int TBMODE_M_TENANT2 = 7;

	public static string tbmode_helpMsg;

	public static int tbmode_helpMsgCnt;

	public static readonly string[] TBMODE_HELPMSGS;

	public const string TBMODE_HELPMSG_OUTMAP = "マップ内を選択してください";

	public const string TBMODE_HELPMSG_OUTTOWN = "街内を選択してください";

	public const string TBMODE_HELPMSG_EXISTTENANT = "建設物があります";

	public const string TBMODE_HELPMSG_NOMONEY = "お金が足りません";

	public const string TBMODE_HELPMSG_NOTSELECT = "そこは建設できません";

	public const string TBMODE_HELPMSG_DESTRUCT = "撤去しました";

	public const string TBMODE_HELPMSG_BUILD = "建設しました";

	public const string TBMODE_HELPMSG_BUILD_ROAD = "道を敷きました";

	public const string TBMODE_HELPMSG_PORT = "港は海岸沿いに建設できます";

	public const int TYPE_ELSE = 0;

	public const int TYPE_DUNGEON = 1;

	public const int TYPE_MAPOBJ = 2;

	public const int TYPE_TENANT = 3;

	public const int TYPE_ROAD = 6;

	public const int TYPE_PLAIN = 7;

	public const int TYPE_SEA = 10;

	public const int TYPE_BACKGROUND_OBJ = 11;

	public const int TYPE_MYHOME = 12;

	public const int TYPE_RESIDENT = 13;

	public const int TYPE_RIVER = 14;

	public const int TYPE_BRIDGE = 15;

	public const int TYPE_PORT = 16;

	public const int ROLE_OBJ = 0;

	public const int ROLE_TENANT = 1;

	public const int ROLE_INN = 2;

	public const int ROLE_RETURN = 3;

	public const int ROLE_OUTTOWN = 4;

	public const int ROLE_DUNGEON = 5;

	public const int ROLE_GIMIC = 6;

	public const int ROLE_ITEMCOLLECT = 7;

	public const int ROLE_FORT = 8;

	public const int ROLE_MYHOME = 9;

	public const int ROLE_RESIDENT = 10;

	public const int ROLE_FARM = 12;

	public const int ROLE_MAX = 13;

	public const int DISTINCTION_WEAPON = 1;

	public const int DISTINCTION_FORT = 2;

	public const int DISTINCTION_CANNON = 3;

	public const int DISTINCTION_ARMOUR = 4;

	public const int DISTINCTION_ACCESSORY = 5;

	public const int DISTINCTION_RESIDENT = 6;

	public const int ICON_SETTING = 0;

	public const int ICON_STORE = 1;

	public const int ICON_COOK = 2;

	public const int ICON_OLD_BATTLE1 = 3;

	public const int ICON_PLANT = 4;

	public const int ICON_INN = 5;

	public const int ICON_MYHOME = 6;

	public const int ICON_ENTERTAINMENT = 7;

	public const int ICON_BATTLE = 8;

	public const int ICON_SPECIAL = 9;

	public const int ICON_STUDY = 10;

	public const int ICON_CASTLE = 11;

	public const int SPEFF_RECOVER = 1;

	public const int CATEGORY_TENANT = 0;

	public const int CATEGORY_OBJECT = 1;

	public const int CATEGORY_GETITEM = 2;

	public const int TENANTINFO_TYPE_MYHOME = 0;

	public const int TENANTINFO_TYPE_EQUIP = 1;

	public const int TENANTINFO_TYPE_RESIDENT = 2;

	public const int TENANTINFO_TYPE_TENANT = 3;

	public const int TENANTINFO_TYPE_PLANT = 4;

	public const int TENANTINFO_TYPE_INN = 5;

	public const int TENANTINFO_TYPE_WAITINGPLACE = 6;

	public const int TENANTINFO_TYPE_FARM = 7;

	public const int TENANTINFO_TYPE_VEHICLEPLACE = 8;

	public const int TENANTINFO_TYPE_MONSTERFARM = 9;

	public const int TENANTLV_MIN = 1;

	public const int TENANTLV_MAX = 10;

	public const int DESTRUCT_TENANTID = -10;

	public const int DESTRUCT_COST = 50;

	public const string DESTRUCT_NAME = "撤去";

	public const int TENANTMOVE_TENANTID = -11;

	public const int TENANTMOVE_COST = 200;

	public const string TENANTMOVE_NAME = "配置替え";

	public const int MAPCHIPPATTERN_1_1 = 0;

	public const int MAPCHIPPATTERN_1_2 = 1;

	public const int MAPCHIPPATTERN_2_2 = 2;

	public const int MAPCHIPPATTERN_2_3 = 3;

	public static readonly int[][][][] SETMAPCHIP_ADDRESS;

	public static readonly int[] SETMAPCHIP_SIZE;

	public static readonly int[][] TENANT_POS_OFFSET;

	public const int INN_USETIME = 200;

	public static readonly int INN_RECOVERTIME;

	public const int TENANTPARAM_PRICE = 0;

	public const int TENANTPARAM_QUALITY = 1;

	public const int TENANTPARAM_CHARM = 2;

	public const int TENANTPARAM_UPKEEP = 3;

	public const int TENANTPARAM_MAX = 4;

	public static readonly string[] TENANTPARAM_NAME;

	public const int BUILDTP_TENANT = 20;

	public const int BUILDTP_PLANT = 30;

	public static int[] effect_pos;

	public static TenantData tenantData_road;

	public static TenantData tenantData_sea;

	public static TenantData tenantData_canon;

	public static Vector<TenantData> tenantData_dungeons;

	public static Vector<TenantData> tenantData_myhomes;

	public static TenantData data_port;

	public static TenantData data_monsterFarm;

	public static TenantData data_waitingPlace;

	public static TenantData data_farm;

	public static TenantData data_vehiclePlace_horse;

	public static TenantData data_vehiclePlace_balloon;

	public static TenantData data_vehiclePlace_airship;

	public static TenantData data_inn;

	public static TenantData data_road;

	public static TenantData data_river;

	public static TenantData data_bridge;

	public static TenantData data_library;

	public int value1_;

	private static Vector<Mapchip> buildRoadMapchipList;

	private static int[] RD_ADDRESS1;

	private static int[] RD_ADDRESS2;

	private static int[] RO_SPOS;

	private static int[] RD_CPOS;

	private static int[] RD_ADDRESS_EFFECT;

	public static int[][] work_tenantItemParam;

	public static int[] work_tenantItemTUserUp;

	public static int work_tenantItemCombi;

	public const int TICOMBI_NORMAL = 0;

	public const int TICOMBI_FAIL = 1;

	public const int TICOMBI_SUCCESS = 2;

	public const int TICOMBI_ALL0 = -1;

	public const float COMBIRATE_SUCCESS = 2f;

	public const float COMBIRATE_FAIL = 0.5f;

	private static int[] WORK_ADDVALUE;

	private static Vector<int[]> work_tenantAroundBonus;

	private const int JBBONUS_RATE1 = 20;

	private const int JBBONUS_RATE2 = 10;

	public static Tenant copyMoveTenant;

	public const int EQUIPSTOCK_WEAPON = 0;

	public const int EQUIPSTOCK_ARMOUR = 1;

	public const int EQUIPSTOCK_ACCESSORY = 2;

	public const int SPPROCTYPE_MONSTERFARM = 1;

	public const int SPPROCTYPE_WAITINGPLACE = 2;

	public const int SPPROCTYPE_FARM = 4;

	public const int SPPROCTYPE_NUMTENANT = 8;

	public const int SPPROCTYPE_PRESENT = 16;

	public const int SPPROCTYPE_FLOWERSHOP = 32;

	public const int SPPROCTYPE_NOTUSE = 64;

	public const int SPPROCTYPE_SIZE2_SPROUTE = 128;

	public const int SPPROCTYPE_VEHICLEPLACE_HORSE = 256;

	public const int SPPROCTYPE_VEHICLEPLACE_BALLOON = 512;

	public const int SPPROCTYPE_VEHICLEPLACE_AIRSHIP = 1024;

	public const int SPPROCTYPE_TENANT_SORD = 2048;

	public const int SPPROCTYPE_TENANT_MAGIC = 4096;

	public const int SPPROCTYPE_TENANT_SWEET = 8192;

	public const int SPPROCTYPE_TENANT_CASINO = 16384;

	public const int SPPROCTYPE_TENANT_MUSEUM = 32768;

	public const int SPPROCTYPE_TENANT_CASTLE = 65536;

	public const int SPPROCTYPE_VEHICLEPLACE_PORT = 131072;

	public const int SPPROCTYPE_TENANT_ROAD = 262144;

	public const int SPPROCTYPE_TENANT_RIVER = 524288;

	public const int SPPROCTYPE_TENANT_BRIDGE = 1048576;

	public const int SPPROCTYPE_TENANT_LIBRARY = 2097152;

	public const int GAMEFLAG_IS_LVUP = 1;

	public const int GAMEFLAG_IS_RESIDENT = 2;

	public const int GAMEFLAG_IS_SHOPSEE = 4;

	public const int GAMEFLAG_IS_BUILDNOW = 8;

	public Vector<int[]> checkDataList;

	public TenantData()
	{
	}

	public TenantData(string src)
	{
	}

	public static void Setting()
	{
	}

	public void Init()
	{
	}

	public void Load(string src)
	{
	}

	public override void Serialize(OutputStream os)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}

	public void NewGame()
	{
	}

	public void ChangeState(int state)
	{
	}

	public void LvUp()
	{
	}

	public void Set_lv(int lv)
	{
	}

	public int Get_lv()
	{
		return 0;
	}

	public bool IsNew()
	{
		return false;
	}

	public static Tenant Build(int[] address, int tenantDataId, int rotate, bool mapRefresh, bool processBuild)
	{
		return null;
	}

	public static void Build_backGroundObj(int[] address, int tenantDataId, int rotate, bool mapRefresh)
	{
	}

	public static int Build_road(int[] address_end, int tenantDataId, bool mapRefresh, bool isOutOK)
	{
		return 0;
	}

	public static void Draw_roadDestructLine(Graphics g, int[] address_end)
	{
	}

	public static void BuildRoadFirstSelect(int[] address)
	{
	}

	public static void Destruct_tenant(int[] address, bool effect)
	{
	}

	public static int Destruct_road(int[] address_end)
	{
		return 0;
	}

	public static void DestructRoadFirstSelect(int[] address)
	{
	}

	public static void Destruct_backGroundObj(int[] address, bool effect)
	{
	}

	public static void MoveTenantFirstSelect(int[] address)
	{
	}

	public static void ChangeTBMode(int nextMode)
	{
	}

	public static void SetHelpMsg(string helpMsg)
	{
	}

	public static void SetHelpMsgInit()
	{
	}

	public static void UpdateHelpMsg()
	{
	}

	public static void Set_tenantItemParam(Tenant tenant, ItemData itemData, int itemNum)
	{
	}

	public static void Set_tenantLvUpParam(Tenant tenant)
	{
	}

	public static void Update_tenantAroundBonus(bool effect)
	{
	}

	public static void EnumerateMyHomeChara(ref Vector out_list)
	{
	}

	public static void Set_myHomeParam(Tenant myHome, CharacterData charaData)
	{
	}

	public static void Remove_myHomeParam(Tenant myHome)
	{
	}

	public int GetTenantParam(int TP_INDEX)
	{
		return 0;
	}

	public int GetTenantParamAndBonus(int TP_INDEX, Tenant tenant)
	{
		return 0;
	}

	public int Get_tenantParamLimit(int TP_INDEX)
	{
		return 0;
	}

	public int GetNextLvUpNum()
	{
		return 0;
	}

	public void AddTenantUserNum()
	{
	}

	public void UpdateTenantParam()
	{
	}

	public void UpdateTenantParam(int[] tenantParamTUserUp)
	{
	}

	public static void UpdateAllTenantParam()
	{
	}

	public static void ProcMoveTenant1(Tenant src_tenant)
	{
	}

	public static void ProcMoveTenant2(Tenant dst_tenant)
	{
	}

	public static void Set_buildTownPopular(Tenant tenant, TenantData tenantData)
	{
	}

	public static void Set_destructTownPopular(Tenant tenant)
	{
	}

	public static void UpdateTownPopular()
	{
	}

	public int Get_buildCost()
	{
		return 0;
	}

	public static void SetNewEquipStock(int equipStock_id)
	{
	}

	public MapchipData Get_buildBaseMapchipData()
	{
		return null;
	}

	public static TenantData Get_buildTenantData()
	{
		return null;
	}

	public static void Set_buildTenantDataId(int tenantDataId)
	{
	}

	public static int Get_buildTenantDataId()
	{
		return 0;
	}

	public bool IsSpProc(int spProcType)
	{
		return false;
	}

	public int Get_defaultDispDirect()
	{
		return 0;
	}

	public bool Is_data_monsterFarm()
	{
		return false;
	}

	public bool Is_data_waitingPlace()
	{
		return false;
	}

	public bool Is_data_farm()
	{
		return false;
	}

	public static void Proc_updateExistInfo()
	{
	}

	public void Draw_size(Graphics g, int ox, int oy)
	{
	}

	public void On_combiInfo(ItemData itemData)
	{
	}

	public bool Check_combiInfo(ItemData itemData)
	{
		return false;
	}

	public static void Draw_buildRoad(Graphics g, int ox, int oy)
	{
	}

	public static bool Is_existNew()
	{
		return false;
	}

	public static void Remove_newMark()
	{
	}

	public bool Is_new()
	{
		return false;
	}

	public bool Is_lvUpOk()
	{
		return false;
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

	public void Draw_buildArrow(Graphics g, int ox, int oy, int direct)
	{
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

	public bool Is_icon(int iconId)
	{
		return false;
	}

	public bool Is_myHomeData()
	{
		return false;
	}

	public static int Get_myHomeHaveNumAll()
	{
		return 0;
	}

	public static int Get_myHomeHaveRootNum(TenantData exclude_tenantData = null)
	{
		return 0;
	}
}
