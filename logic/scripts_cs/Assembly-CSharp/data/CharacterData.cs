using game;
using java.io;
using java.util;
using main;

namespace data;

public class CharacterData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string tag_;

	private string xls_name_;

	public int xlsEva_;

	public int xls_appearImage_worldMap_;

	public int xls_appearImage_procType_;

	public int spProcType_;

	public int xls_gender_;

	public int xls_faceImgId_;

	public int init_jobId_;

	public int[][] initLv_;

	public int init_putUp_;

	public int needMyHomeHeart_;

	public int needMyHomeCost_;

	public int[][] execsScript_;

	public int[][] execsScript_work_;

	public int[][] execsScriptHope_;

	public int[][] termsScript_;

	public int[] init_equipDataId_;

	public int[] init_baseParam_;

	public string name_;

	public int[] equipDataId_;

	public int[] equipParam_;

	public int[] baseParam_;

	public int[] jobAddParam_;

	public int[] tenantAddParam_;

	public int[] equipDataIdMonth_;

	public int[] year_record_;

	public int[] myHouse_;

	public int[] lv_;

	public bool[] magicLearn_;

	public bool[] magicBattle_;

	public int[] jobChangeNum_;

	public int[] paramI_;

	private int[] imgInfo_;

	public const int DATA_NONE = -1;

	public const int LV_MIN = 1;

	public const int LV_MASTER = 10;

	public const int LV_MAX = 99;

	public const int PARAMVALUE_MAX = 99999;

	public const int NICONICO_MYHOMETERM = 50;

	public static int NOCKBACK_HPRATE;

	public const int YEARRECORD_M_NOCKNUM = 0;

	public const int YEARRECORD_TOWNPOINT = 1;

	public const int YEARRECORD_MONEY = 2;

	public const int YEARRECORD_END = 3;

	public static int STOCKEXP_WAIT;

	public static int STOCKEXP_CNTANIME;

	public static int STOCKEXP_WAIT2;

	public static int STOCKEXP_ENDTIME;

	public static int STOCKEXP_EXPWAIT;

	public static int STOCKEXP_EXPTIME;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int FLAG_INIT = 1;

	public const int FLAG_FIRST_HOPEMYHOME = 4;

	public const int FLAG_FIRSTCHARA = 8;

	public const int BASEPARAM_HP = 0;

	public const int BASEPARAM_CHARGE = 1;

	public const int BASEPARAM_DEX = 2;

	public const int BASEPARAM_DEFFENCE = 3;

	public const int BASEPARAM_MAGIC = 4;

	public const int BASEPARAM_LUCK = 5;

	public const int BASEPARAM_MAX = 6;

	public static readonly string[] BASEPARAM_NAME;

	public const int EQUIPPARAM_HP = 0;

	public const int EQUIPPARAM_CHARGE = 1;

	public const int EQUIPPARAM_DEFFENCE = 2;

	public const int EQUIPPARAM_MAGIC = 3;

	public const int EQUIPPARAM_MAX = 4;

	public static readonly string[] EQUIPPARAM_NAME;

	public static readonly string[] EQUIP_NAME;

	public const int EPID_WEAPOM = 0;

	public const int EPID_ARMOUR1 = 1;

	public const int EPID_ARMOUR2 = 2;

	public const int EPID_ACCESSORY = 3;

	public const int EQUIP_NONE = -1;

	public const int PRESENT_WEAPON = 0;

	public const int PRESENT_ARMOUR1 = 1;

	public const int PRESENT_ARMOUR2 = 2;

	public const int PRESENT_ACCESSORY = 3;

	public const int PRESENT_ITEM = 4;

	public const int PRESENT_MAX = 5;

	public static readonly int[] OLD_PRESENT_ICON;

	public static readonly int[] OLD_PRESENT_ICON_W;

	public static readonly int[] OLD_PRESENT_ICON_W_EN;

	public static Vector nightList_;

	public static Vector magicList_;

	public static int APPEAR_TEST;

	public const int EQUIPDATAIDMONTH_NUM = 6;

	public static readonly string[] GENDER_STR;

	public static readonly string[] INIT_NAME;

	public const int TAXRATE_NORMAL = 30;

	public const int TAXRATE_JBONUS = 60;

	public const int MONSTEREXP_RATE_STOCK = 50;

	public const int MONSTEREXP_RATE_AVERRAGE = 50;

	public const int PARAMI_GAMEFLAG = 0;

	public const int PARAMI_JOINQUEST_OBJID = 1;

	public const int PARAMI_FRIENDMONSTER_ID_SAVE = 2;

	public const int PARAMI_FRIENDMONSTER_ID_GAME = 3;

	public const int PARAMI_BEPARTNER_NUM = 4;

	public const int PARAMI_BEFRIEND_NUM = 5;

	public const int PARAMI_COMEBACKWEEKNUM = 6;

	public const int PARAMI_JOBDATAID = 7;

	public const int PARAMI_MENTALPOINT_SATISFY = 8;

	public const int PARAMI_MENTALPOINT_WORK = 9;

	public const int PARAMI_MEDALNUM = 10;

	public const int PARAMI_MONSTERMONEY = 11;

	public const int PARAMI_TAXMONEY = 12;

	public const int PARAMI_QUEST_NOCKOUTNUM = 13;

	public const int PARAMI_QUEST_DOWNNUM = 14;

	public const int PARAMI_MONSTER_DIE_EXP = 15;

	public const int PARAMI_MONSTER_DIE_NUM = 16;

	public const int PARAMI_EXP = 17;

	public const int PARAMI_STOCKEXP = 18;

	public const int PARAMI_STOCKEXPCNT = 19;

	public const int PARAMI_GETMYHOME_FLAG = 20;

	public const int PARAMI_GENDER = 21;

	public const int PARAMI_MAX = 22;

	public static CharacterData data_hero;

	public int contribute_;

	public int questJoinCost_;

	public int asEventOldParam_;

	public int[][] jobAddEParam;

	public int townOutMonth_;

	public int[] workAry_;

	public const int RUP_ACTID_INN = 0;

	public const int RUP_ACTID_SHOP = 1;

	public const int RUP_ACTID_ENEMY = 2;

	public static readonly int[][] RUP_VELU;

	private static ArmourData[] temp_armourData;

	private static AccessoryData temp_accessoryData;

	private const float W_TP = 0.5f;

	private const float W_MO = 0.5f;

	public static int[][][] charaEquipParam;

	public static int[][] charaJobParam;

	public const int AURA_START_QUEST = 0;

	public const int AURA_START_BATTLE = 1;

	public const int AURA_RATE_MAX_QUEST = 20;

	public const int AURA_RATE_MAX_BTTLE = 12;

	public const int AURA_EF_DAMAGE = 0;

	public const int AURA_EF_CHARGENUM = 1;

	public const int AURA_EF_DEFFENCE = 2;

	public const int AURA_EF_DUNGEON = 3;

	public const int AURA_EF_SPEED = 4;

	public static readonly float[] AURA_EF_MULTI;

	public static Vector jobAddList;

	public static int[] jobAddEParam_pri;

	public static int[] jobAddEParam_next;

	public static int[][] jobAddEParam_sub;

	private int[] work_imgInfo_;

	public bool rideAbleMonster_;

	public const int GAMEFLAG_FIND_ONCE = 1;

	public const int GAMEFLAG_BEFRIEND_BONUS = 2;

	public const int GAMEFLAG_RIDEMONSTER_NOTADMIT = 4;

	public const int GAMEFLAG_GET_MYHOMEBONUS = 8;

	public const int SPPROCTYPE_HERO = 1;

	public const int MENTALPARAM_SATISFY = 0;

	public const int MENTALPARAM_WORK = 1;

	public static string[] MENTALPARAM_NAME;

	public const int MENTALPARAM_SATISFY_MIN = 0;

	public const int MENTALPARAM_SATISFY_MAX = 100;

	public const int MENTALPARAM_SATISFY_MAX2 = 999;

	public const int MENTALPARAM_WORK_MIN = 0;

	public const int MENTALPARAM_WORK_MAX = 100;

	public const int MENTALPARAM_WORK_MAX2 = 999;

	public const int MP_FIRE = 0;

	public const int MP_ICE = 1;

	public const int MP_LIGHT = 2;

	public const int MP_RECOVER = 3;

	public const int MP_DARK = 4;

	public const int MP_MAX = 5;

	public static readonly string[] MAGIC_NAME;

	public static readonly string[] MAGIC_EXPLAIN;

	private static int[] MONSTER_BEPARTNER_UP_SATISFY;

	private static int[] MONSTER_BEPARTNER_UP_WORK;

	private static int MONSTER_BEPARTNER_REMOVE;

	private static int[] MONSTER_BEFRIEND_UP_SATISFY;

	private static int[] MONSTER_BEFRIEND_UP_WORK;

	private static int MONSTER_BEFRIEND_REMOVE;

	public Vector<int[]> checkDataList;

	public const int APPEARIMAGE_SPPROCTYPE_AREACHARA = 1;

	public const int APPEARIMAGE_SPPROCTYPE_ALIEN = 2;

	private static int[][] PARAMEVA_DATA;

	public const int MYHOME_STATE_YET = 0;

	public const int MYHOME_STATE_HAVE = 1;

	public const int MYHOME_STATE_NOTHAVE = 2;

	public const int MHP_AX = 0;

	public const int MHP_AY = 1;

	public const int MHP_STATE = 2;

	public const int MHP_MYHOMEDATAID = 3;

	public const int MHP_MAX = 4;

	public CharacterData()
	{
	}

	public CharacterData(string src)
	{
	}

	public void Init()
	{
	}

	public static void Setting()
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

	public void UpdateBattleParam()
	{
	}

	public void UpdateBattleParam(int putUpBonus, int jobId)
	{
	}

	public void Set_weapon(Character2 chara, int weaponDataId)
	{
	}

	public void SetArmour(Character2 chara, int slot, int armourId)
	{
	}

	public void Set_jobData(int jobDataId)
	{
	}

	public JobData Get_jobData()
	{
		return null;
	}

	public WeaponData Get_weaponData()
	{
		return null;
	}

	public ArmourData[] GetArmour()
	{
		return null;
	}

	public AccessoryData GetAccessory()
	{
		return null;
	}

	public int Get_hpMax()
	{
		return 0;
	}

	public void SetLv(int lv)
	{
	}

	public bool LvUp()
	{
		return false;
	}

	public bool AddExp(int add_exp, bool addLvUpPopUp)
	{
		return false;
	}

	public static int Get_nextLvUpExp(int nowLv, JobData jobData)
	{
		return 0;
	}

	public int Get_lv()
	{
		return 0;
	}

	public int Get_lv(int jobDataId)
	{
		return 0;
	}

	public bool Is_lvMax()
	{
		return false;
	}

	public bool Is_lvMax(int jobDataId)
	{
		return false;
	}

	public void NewGame()
	{
	}

	public void ChangeState(int state)
	{
	}

	public int GetSalary()
	{
		return 0;
	}

	public void AddYearRecordPoint(int recordId, int value)
	{
	}

	public void ResetYearRecord()
	{
	}

	public static void SetContributeParam()
	{
	}

	public static void Add_mental_satisfy_useTenant(TenantData tenantData, Character2 chara, bool popular, Tenant tenant)
	{
	}

	public void RegistEvent(bool isInTown, int type, int[] value)
	{
	}

	public static bool Proc_eventStart(Character2 chara)
	{
		return false;
	}

	public void ChangeMyHomeState(int state)
	{
	}

	public void AddTUseValue(int addType, int addValue)
	{
	}

	public void Stock_exp(int wait, int exp)
	{
	}

	public void Update_stockExp(Character2 chara)
	{
	}

	public static void SetCharaPutUpParam(CharacterData charaData, int oldPutUp, int nextPutUp)
	{
	}

	public static void SetCharaEquipParam(CharacterData charaData, int[] equipDataId, int[] nextEquipDataId)
	{
	}

	public static void SetCharaJobParam(CharacterData charaData, JobData nextJobData)
	{
	}

	public static void SetCharaPresentItemParam(CharacterData charaData, ItemData itemData, int itemNum = 1)
	{
	}

	public static void Aura_chStart(int startType, Character2 chara)
	{
	}

	public static int Aura_getEffect(int efType, int value, Character2 chara)
	{
		return 0;
	}

	public void Set_questJoinCost(int setValue = -1)
	{
	}

	public int Get_questJoinCost()
	{
		return 0;
	}

	public int Get_dungeonChargeNum()
	{
		return 0;
	}

	public void InitQuestParam()
	{
	}

	public void StockMonsterExp(MonsterData monsterData)
	{
	}

	public void InitStockMonsterExp()
	{
	}

	public void SetLvUpJobParam()
	{
	}

	public string Get_name()
	{
		return null;
	}

	public void Set_name(string name)
	{
	}

	public int[] Get_imgInfo()
	{
		return null;
	}

	public int[] Get_imgInfo(JobData jobData)
	{
		return null;
	}

	public void Set_imgInfoIndex(int index, int imgId)
	{
	}

	public void Init_imgInfo()
	{
	}

	public int[] Get_imgInfo_job(JobData jobData)
	{
		return null;
	}

	public bool Is_rideAble()
	{
		return false;
	}

	public void Set_joinQuestObjId(int questObjId = -1)
	{
	}

	public int Get_joinQuestObjId()
	{
		return 0;
	}

	public bool Is_joinQuest()
	{
		return false;
	}

	public void Set_breed_friendMonsterData(MonsterData monsterData, bool isSaveData)
	{
	}

	public void Remove_breed_friendMonsterData(bool isSaveData)
	{
	}

	public MonsterData Get_breed_friendMonsterData(bool isSaveData)
	{
		return null;
	}

	public bool Is_equalFriendMonsterData()
	{
		return false;
	}

	public Character2 Get_charaObj()
	{
		return null;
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

	public bool Is_registOk()
	{
		return false;
	}

	public void Add_mental_satisfy(int add)
	{
	}

	public int Get_mental_satisfy()
	{
		return 0;
	}

	public int Get_mental_satisfyEva()
	{
		return 0;
	}

	public void Add_mental_work(int add)
	{
	}

	public int Get_mental_work()
	{
		return 0;
	}

	public int Get_mental_workEva()
	{
		return 0;
	}

	public bool Is_learnMagic(int magicId)
	{
		return false;
	}

	public void Set_learnMagic(int magicId, bool ok)
	{
	}

	public bool Is_learnMagicBattle(int magicId)
	{
		return false;
	}

	public void Set_learnMagicBattle(int magicId, bool ok)
	{
	}

	private void Add_bePartnerNum()
	{
	}

	private int Get_bePartnerNum()
	{
		return 0;
	}

	public void Proc_bePartnerWindow(MonsterData monsterData)
	{
	}

	public void Proc_removePartner_decreSatisfy()
	{
	}

	private void Add_beFriendNum()
	{
	}

	private int Get_beFriendNum()
	{
		return 0;
	}

	public void Proc_beFriendWindow(MonsterData monsterData)
	{
	}

	public int Get_medalNum()
	{
		return 0;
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

	public bool Is_existAreaCharaData()
	{
		return false;
	}

	public int Get_jobLvUpNum()
	{
		return 0;
	}

	public bool Is_appearImageSpProc(int appearImage_spProcType)
	{
		return false;
	}

	public static int Get_heroFaceImgId(int gender)
	{
		return 0;
	}

	public static int Get_paramConvertEva(int value, bool isParamLuck = false)
	{
		return 0;
	}

	public TenantData Get_myHomeData()
	{
		return null;
	}

	public void On_getMyHomeFlag(int worldMapDataId)
	{
	}

	public bool Check_getMyHomeFlag(int worldMapDataId)
	{
		return false;
	}

	public void Check_getMyHome(bool popup, WorldMapData worldMapData)
	{
	}

	public bool Is_jobChangeAble()
	{
		return false;
	}

	public static int Get_myHomeNotHaveNum()
	{
		return 0;
	}

	public void Set_gender(int gender)
	{
	}

	public int Get_gender()
	{
		return 0;
	}

	public int Get_faceImgId()
	{
		return 0;
	}

	public int Get_moveInMyHomeCost()
	{
		return 0;
	}
}
