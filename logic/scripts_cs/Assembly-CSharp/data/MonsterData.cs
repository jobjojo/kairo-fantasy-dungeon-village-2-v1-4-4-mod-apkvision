using game;
using java.io;
using java.util;
using kairo.unity.m3d4.util3d;
using kairo.unity.ui;
using main;

namespace data;

public class MonsterData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string tag_;

	private string xls_name_;

	public string xls_friendMonsterShotName_;

	public int xlsEva_;

	public int monsterRank_;

	public int img_;

	public int size_;

	public int auraSize_;

	public int shadowFrame_;

	public int faceIconSeb_;

	public int spProcType_;

	public int appearMapFlag_;

	public int[] xls_paramRate_;

	public int[] xls_bonusMulti_;

	public int xls_hp_;

	public int xls_charge_;

	public int xls_deffence_;

	private int xls_monsterExp_;

	public int townPoint_;

	public int[] xls_questBossParam_;

	public int xls_bossQuestExp_;

	public int questWorldMapDataId_;

	public int questWorldMapIndex_;

	public int xls_dungeonHp_;

	private int dropMoney_;

	public int[][][] rideOffset_;

	public int rideAddDepthFront_;

	public int fukidashiAy_;

	public string explain_;

	public int[][] execsScript_;

	public int[][] attributeParam_;

	public int[] presentItemType_;

	public int beFriendRate_;

	public int[][] monsterSkillParam_;

	public int skillDeffenceFlag_;

	public int talkWindowAy_;

	public int talkWindowAy_down_;

	public int[] paramI_;

	public string friendMonsterName_;

	public int[] itemCombiFlagAry_;

	public int[] worldDieNum_;

	public int[] worldCharaNockOutNum_;

	public const int FLAG_INIT = 1;

	public const int PARAMI_OBJID = 0;

	public const int PARAMI_DATAID = 1;

	public const int PARAMI_APPEARTYPE = 2;

	public const int PARAMI_APPEARTYPECNT = 3;

	public const int PARAMI_DIENUM_MONTH = 4;

	public const int PARAMI_DIENUM_TOTAL = 5;

	public const int PARAMI_DIENUM_TOTAL_REVENGE = 6;

	public const int PARAMI_CHARA_NOCKOUTNUM = 7;

	public const int PARAMI_IS_APPEAR = 8;

	public const int PARAMI_PARAM_HP = 9;

	public const int PARAMI_PARAM_CHARGE = 10;

	public const int PARAMI_PARAM_DEFFENCE = 11;

	public const int PARAMI_PARAM_MAGIC = 12;

	public const int PARAMI_PARAM_LV = 13;

	public const int PARAMI_PARAM_EXP = 14;

	public const int PARAMI_ADDPARAM_HP = 15;

	public const int PARAMI_ADDPARAM_CHARGE = 16;

	public const int PARAMI_ADDPARAM_DEFFENCE = 17;

	public const int PARAMI_ADDPARAM_MAGIC = 18;

	public const int PARAMI_IS_FRIENDMONSTER = 19;

	public const int PARAMI_GAMEFLAG = 20;

	public const int PARAMI_BREEDCHARA_ID_SAVE = 21;

	public const int PARAMI_BREEDCHARA_ID_GAME = 22;

	public const int PARAMI_SATISFYPOINT = 23;

	public const int PARAMI_SATISFYPOINT_RECORD = 24;

	public const int PARAMI_STOCKEXP = 25;

	public const int PARAMI_STOCKEXPCNT = 26;

	public const int PARAMI_ASEVENT_OLDPARAM = 27;

	public const int PARAMI_REVENGE_LVUPNUM = 28;

	public const int PARAMI_MAX = 29;

	public const int APPEARTYPE_NORMAL = 0;

	public const int APPEARTYPE_NEW = 1;

	public const int APPEARTYPE_REVENGE = 2;

	public const int APPEARTYPE_REST = 3;

	public const int SIZE_S = 0;

	public const int SIZE_M = 1;

	public const int SIZE_L = 2;

	public const int SIZE_LL = 3;

	public const int SIZE_NUM = 4;

	public int value1_;

	public int[] workAry_;

	public static int MCL_S;

	public static int MCL_M;

	public static int MCL_L;

	public static int MCL_LL;

	public static int[] MONSTER_CHARGE_LENGTH;

	public static int[] MONSTER_CHARGE_INTARGET;

	public static int MONSTER_CHARGE_SPACE;

	public static readonly int[] MONSTER_IMGW;

	public static readonly int[] MONSTER_IMGH;

	public static int[] MONSTER_CHARGE_DAMAGE;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int NEXT_MONSTER_APPEAR_CNT = 8;

	public const int ACTTYPE_NORMAL = 0;

	public const int ACTTYPE_GOTOWN = 1;

	public const int ACTTYPE_WAIT = 2;

	public const int ACTTYPE_BOSSAROUND = 3;

	public const int ACTTYPE_CANNON = 4;

	public const int AURA_EF_DAMAGE = 0;

	public const int AURA_EF_DEFFENCE = 1;

	public static readonly float[] AURA_EF_MULTI;

	public const int DRAWFACEICON_16_16_R_WHITE = 1;

	public const int DARWFACEICON_16_16_W_BLUE = 2;

	public const int DARWFACEICON_16_16_W_GREEN = 3;

	public const int DARWFACEICON_16_16_R_GREEN = 4;

	public const int DARWFACEICON_32_32 = 5;

	public const int SPPROCTYPE_MOVEAIR = 1;

	public const int SPPROCTYPE_SIZE_L_ZAKOENEMY = 2;

	public const int SPPROCTYPE_GAMESTART_APPEAR = 4;

	public const int SPPROCTYPE_STARTMAP_BOSS = 8;

	public const int SPPROCTYPE_LASTMAP_BOSS = 16;

	public const int PARAM_HP = 0;

	public const int PARAM_CHARGE = 1;

	public const int PARAM_DEFFENCE = 2;

	public const int PARAM_MAGIC = 3;

	private static string[] FRIENDMONSTER_RANDOM_NAME;

	public const string MONSTER_SATISFYPOINT_STR = "友好";

	public const int MONSTER_BEFRIEND_TERM = 50;

	public static int[] WORK_ITEM_PARAM;

	public const int WORKITEM_SATISFY_ADD = 0;

	public const int WORKITEM_MAX = 1;

	public static int[] WORK_ITEMUP_PRI;

	public static int[] WORK_ITEMUP_NEXT;

	public static int[] WORK_ITEMUP_ADD;

	private static Vector3D work_ride_gpos1;

	private static Vector3D work_ride_gpos2;

	private static int[] work_ride_spos1;

	private static int[] work_ride_spos2;

	private static int[] work_ride_spos3;

	public const int GAMEFLAG_MONSTER_POWERUP = 1;

	public const int GAMEFLAG_DELETE_DATA = 2;

	public const int GAMEFLAG_BE_FRIEND_ONCE = 4;

	public const int GAMEFLAG_FIND_ONCE = 8;

	private static Vector<MonsterData> work_monsterDataList;

	public static Vector<int[]> jobAddList;

	public static int[] jobAddEParam_pri;

	public static int[] jobAddEParam_next;

	public static int[][] jobAddEParam_sub;

	public int[][] jobAddEParam;

	public static void SetMonsterChargeData()
	{
	}

	public MonsterData()
	{
	}

	public MonsterData(string src)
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

	public void Init_param()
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

	public static int Aura_getEffect(int efType, int value, Character2 monster)
	{
		return 0;
	}

	public int Get_exp()
	{
		return 0;
	}

	public int Get_dropMoney()
	{
		return 0;
	}

	public void Draw_faceIcon(Graphics g, int ox, int oy, int direct, int pattern = 1)
	{
	}

	public bool IsSpProc(int spProcType)
	{
		return false;
	}

	public void Update_month_appearType()
	{
	}

	public void Change_appearType(int nextAppearType)
	{
	}

	public bool Is_appearType(int appearType)
	{
		return false;
	}

	public bool Is_appearInfo()
	{
		return false;
	}

	public void Set_appearInfo(bool isAppear)
	{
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

	public static void Copy_xlsParam(MonsterData srcData, MonsterData dstData)
	{
	}

	public bool Is_friendMonster()
	{
		return false;
	}

	public void Set_friendMonster(bool isFriendMonster)
	{
	}

	public void Set_param(int paramId, int value)
	{
	}

	public int Get_param(int paramId)
	{
		return 0;
	}

	public void Check_powerUpWindow()
	{
	}

	public void Set_breed_charaData(CharacterData charaData, bool isSaveData)
	{
	}

	public CharacterData Get_breed_charaData(bool isSaveData)
	{
		return null;
	}

	public Character2 Get_friendMonsterObj()
	{
		return null;
	}

	public void Remove_breed_charaData(bool isSaveData)
	{
	}

	public string Get_name()
	{
		return null;
	}

	public void Set_friendMonsterName_random()
	{
	}

	public void Set_friendMonsterName(string name)
	{
	}

	public int Get_fukidashiAy(bool isSubForm = true)
	{
		return 0;
	}

	public QuestData Get_manyMonsterQuestData()
	{
		return null;
	}

	public void On_combiInfo(ItemData itemData)
	{
	}

	public bool Check_combiInfo(ItemData itemData)
	{
		return false;
	}

	public int Get_presentItemCombi(ItemData itemData)
	{
		return 0;
	}

	public void Add_satisfyPoint(int add)
	{
	}

	public int Get_satisfyPoint()
	{
		return 0;
	}

	public void Init_satisfyPoint()
	{
	}

	public void Set_presentItemParam(ItemData itemData, int itemNum)
	{
	}

	public void Set_lv(int lv)
	{
	}

	public int Get_lv()
	{
		return 0;
	}

	public void Add_lv(int addLv = 1)
	{
	}

	public void Set_battleParam()
	{
	}

	public int Get_lvBaseValue(int paramId, int lv)
	{
		return 0;
	}

	public static int Get_nextLvUpExp(int nowLv)
	{
		return 0;
	}

	public bool Add_exp(int add_exp, bool addLvUpPopUp = false)
	{
		return false;
	}

	public int Get_lvUpExp()
	{
		return 0;
	}

	public void Stock_exp(int wait, int exp)
	{
	}

	public void Update_stockExp(Character2 chara)
	{
	}

	public int[] Get_screenRidePos(int direct, int animeIndex)
	{
		return null;
	}

	public void Draw_satisfyIcon(Graphics g, int ox, int oy, int add = 0)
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

	public void Delete_friendMonsterData()
	{
	}

	public static MonsterData Get_randomMonsterData(int monsterRank, WorldMapData worldMapData)
	{
		return null;
	}

	public bool Is_belongWorldMap(WorldMapData worldMapData)
	{
		return false;
	}

	public void Set_appearMonsterParam(QuestData questData, bool isBoss)
	{
	}

	public void Add_addParam(int paramId, int add)
	{
	}

	public static bool Is_existNew()
	{
		return false;
	}

	public void Set_lvUpAddValue()
	{
	}

	public void Proc_appearEvent()
	{
	}

	public int Get_dungeonHp()
	{
		return 0;
	}
}
