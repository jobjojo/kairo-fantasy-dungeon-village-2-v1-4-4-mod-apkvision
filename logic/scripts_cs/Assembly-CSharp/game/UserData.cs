using data;
using form;
using java.io;
using java.util;
using kairo.unity.m3d4.util3d;
using kairo.unity.ui;
using main;

namespace game;

public class UserData
{
	public static AppData apdat_;

	public Canvas canvas_;

	private FormManager formMan_;

	private static UserData instance;

	public int[] researchPoint_;

	public int townPopuarPoint_;

	public int townPopuarPointStock_;

	public int townPopuarMaxRecord_;

	public int townPopuarMaxRecord_old_;

	public Vector<Tenant> tenantList_;

	public int medalNum_;

	public int townRank_;

	public int[] mpotParam_;

	public int townExtendIndex_;

	public int cnt_dungeonBar_;

	public int asEventNumSeason_;

	public int monthWindowState_;

	public int monthWindowStateCnt_;

	public int monthCnt_;

	public int questClearNum_;

	public int quest_normalDungeonCnt_;

	public int questRank_;

	public int[][][] records_;

	public int monthSellTop;

	public int[][] tpplay_stock;

	public int downNum_;

	public int itemDiscoverNum_;

	public int asEventNum_;

	public int questPoint_;

	public int residentWeekCnt_;

	public Vector<int[]> addTPPList_;

	public int[][][] tpClear_;

	public int[] monthWindowData_;

	public int[] monthDispDataHigh_;

	public bool[] monthDispDataHighFlg_;

	public Vector<int> monthDieDataList_;

	public int[] monthDieDatasAry_;

	public int[] paramI_;

	public string[] paramS_;

	public Vector<AttributeData> townAttributeList_;

	public Vector<int[]> townAttributeTrendList_;

	public Vector<MonsterData> appearMonsterDataList_;

	public Vector<MonsterData> friendMonsterDataList_;

	public Vector<int[]> timeEventList_;

	public Vector<int[]> bonusReportList_;

	public Vector<CharacterData> movingCharaDataList_;

	private Vector<Quest> quest_monsterList_;

	private Vector<Quest> quest_dungeonList_;

	public string testLog_;

	public int[] testLogParam_;

	public Vector<int[]> testLog_attribute_;

	public Vector<int[]> effBtmBarList_;

	public bool townPopularBarLock_;

	public bool isExistInn_;

	public const int EVA_MAX = 1000;

	public const int TOWNPOPULARPOINT_MAX = 100;

	public const int TOWNPOINT_MAX = 999;

	public const int QUESTRANK_MAX = 5;

	public const int QUESTACTWEEK_CONTINUE = 12;

	public const int ITEMEXPLAIN_NUM = 10;

	public int frame_;

	public static Character2 dispHuman_;

	public static Character2 dispMonster_;

	public static int HUMAN_MAX;

	public static int MONSTER_MAX;

	public static int HUMAN_MAX2;

	public static Vector3D temp_gpos;

	public static int[] temp_cpos;

	public static int[] temp_cpos_shadow;

	public static int flg_procDamage;

	public static int flg_procHumanNockBack;

	public static int flg_procMonsterNockBack;

	public static int efDamagePatern;

	public const float COLLISION_H = 4f;

	public const float COLLISION_H_BATTLE = 30f;

	public const float COLLISION_M = 4f;

	public const float COLLISION_MONSTER_S = 30f;

	public const float COLLISION_MONSTER_M = 30f;

	public const float COLLISION_MONSTER_L = 30f;

	public const float COLLISION_MONSTER_LL = 40f;

	public const float COLLISION_WEAPON00 = 60f;

	public const float COLLISION_W_ARROW_W = 30f;

	public const float COLLISION_W_ARROW_H = 20f;

	public const float COLLISION_W_MAGIC = 240f;

	public static readonly float[][] COLLISION_DATA;

	public static Vector3D[][] COLLISION_GPOS;

	public static int[][][] COLLISION_SPOS;

	public const int COLLISIONID_PLAYER = 0;

	public const int COLLISIONID_PLAYER_BATTLE = 1;

	public const int COLLISIONID_MOVEPOINT = 2;

	public const int COLLISIONID_MONSTER_S = 3;

	public const int COLLISIONID_MONSTER_M = 4;

	public const int COLLISIONID_MONSTER_L = 5;

	public const int COLLISIONID_MONSTER_LL = 6;

	public const int COLLISIONID_WEAPON00 = 7;

	public const int COLLISIONID_W_ARROW = 8;

	public const int COLLISIONID_W_MAGIC = 9;

	public static readonly int[][] PRESENT_MENTAL_UP;

	public static readonly int[] TPP_ADDPOINT;

	public static readonly int[] TPP_ADDPOINT_PLANT;

	public const int CHARADOWN_POINT = -3;

	public const int MPOTP_KNOWLEDGE = 0;

	public const int MPOTP_MATERIAL = 1;

	public const int MPOTP_LOSTMATERIAL = 2;

	public const int MPOTP_M1 = 3;

	public const int MPOTP_M2 = 4;

	public const int MPOTP_M3 = 5;

	public const int MPOTP_M4 = 6;

	public const int MPOTP_M1_ADD = 7;

	public const int MPOTP_M2_ADD = 8;

	public const int MPOTP_M3_ADD = 9;

	public const int MPOTP_M4_ADD = 10;

	public const int MPOTP_POTLV = 11;

	public const int MPOTP_LASTSEE = 12;

	public const int MPOTP_MAX = 13;

	public const int MPOTP_ELEMENTNUM = 4;

	public static readonly int[] MPOTP_CAPACITY;

	public const int MPOTLV_MAX = 3;

	public static readonly string[] MPOTP_ELEMENTNAME;

	public const int MYHOMETAX = 30;

	public static int FLG_CONTROL_DISPPANEL;

	public static int TEST_VALUE1;

	public static int TEST_VALUE2;

	public static int TEST_VALUE3;

	public static int rankup_ok;

	public static readonly int[] QUEST_NUM;

	public const int ASEVENT_SEASON_NUM = 5;

	public const int TPPLAY_ID_TOWNRANK = 0;

	public const int TPPLAY_ID_POPULAR = 1;

	public const int TPPLAY_ID_CHARANUM = 2;

	public const int TPPLAY_ID_TENANTNUM = 3;

	public const int TPPLAY_ID_QUESTNUM = 4;

	public const int TPPLAY_ID_DOWNNUM = 5;

	public const int TPPLAY_ID_MPOTNUM = 6;

	public const int TPPLAY_ID_INCOME_TENANT = 7;

	public const int TPPLAY_ID_INCOME_MONSTER = 8;

	public const int TPPLAY_ID_INCOME_CHARA = 9;

	public const int TPPLAY_ID_END = 10;

	public const int TPPLAY_STOCK_NUM = 30;

	public const int TPCLEAR_TRANK = 0;

	public const int TPCLEAR_QRANK = 1;

	public const int TPCLEAR_MAX = 2;

	public const int QUEST_ADDPOINT_DUNGEON = 45;

	public const int QUEST_ADDPOINT_MONSTER = 90;

	public const int QUEST_POINT_BOSS = 500;

	public static readonly string[] QUESTJOIN_FUKIDASHI;

	public static int DEBUG_DISPFPS;

	public const int PARAMI_GAMEFLAG = 0;

	public const int PARAMI_WORLDMAPDATAID = 1;

	public const int PARAMI_EVENTACTFLAG = 2;

	public const int PARAMI_MENUOPENFLAG = 3;

	public const int PARAMI_POPULARBONUS_EFFSTATE = 4;

	public const int PARAMI_POPULARBONUS_EFFSTATECNT = 5;

	public const int PARAMI_POPULARBONUS_REST_ADD = 6;

	public const int PARAMI_CONTEST_ENTRYDATAID = 7;

	public const int PARAMI_CONTEST_APPEAR_JUDGENUM = 8;

	public const int PARAMI_PRESENT_NUM = 9;

	public const int PARAMI_BOSSQUEST_INDEX = 10;

	public const int PARAMI_BOSSQUEST_LOOPNUM = 11;

	public const int PARAMI_MOVING_NEXTWORLDMAPDATA = 12;

	public const int PARAMI_MOVING_FIRSTEVENT = 13;

	public const int PARAMI_ATTRIBUTE_REPORT_PRI_DATAID = 14;

	public const int PARAMI_ATTRIBUTE_REPORT_CONTINUENUM = 15;

	public const int PARAMI_TENANT_BOUNSITEM_GETNUM = 16;

	public const int PARAMI_ACTBUILD_NUM = 17;

	public const int PARAMI_MONTHUPDATE_CNT = 18;

	public const int PARAMI_MONTHUPDATE_SKIPCNT = 19;

	public const int PARAMI_BUILD_MYHOMENUM = 20;

	public const int PARAMI_PRESIDENT_GENDER = 21;

	public const int PARAMI_AUTOEQUIP = 22;

	public const int PARAMI_TOWNEXTEND_NUM = 23;

	public const int PARAMI_CONTEST_PASSNUM = 24;

	public const int PARAMI_GET_FRIENDMONSTERNUM = 25;

	public const int PARAMI_APPEARCNT_CHARA = 26;

	public const int PARAMI_APPEARCNT_GUEST = 27;

	public const int PARAMI_APPEARCNT_VEHICLE = 28;

	public const int PARAMI_FIRSTMINUSEVENT_MONTHNUM = 29;

	public const int PARAMI_LOG_MONTHSELL_SUM = 30;

	public const int PARAMI_SORT_ID = 31;

	public const int PARAMI_SORT_ORDER = 32;

	public const int PARAMI_ATTRIBUTE_CHARADOWNNUM = 33;

	public const int PARAMI_MAX = 34;

	public const int PARAMS_TEST_MERGE_GROUP_LOG = 0;

	public const int PARAMS_TEST_TAKEAPART_GROUP_HUMAN_LOG = 1;

	public const int PARAMS_TEST_ROUTESEARCH_LOG = 2;

	public const int PARAMS_TEST_MONTHSELL_LOG = 3;

	public const int PARAMS_MAX = 4;

	public int[] deserializeFinal_quest_monsterListId_;

	public int[] deserializeFinal_quest_dungeonListId_;

	private int[] APPEAR_RATE;

	private int[] APPEAR_RATE2;

	private int[] APPEAR_RATE3;

	private int[] appearWorkAry_;

	private int vehicleAppearCnt;

	private static Vector appearCharaDataList;

	private static Vector appearCharaDataList2;

	private static Vector<Tenant> work_drawTenantList;

	private int dispHumanDirect;

	private static Vector3D work_scp;

	private int[][] temp_collisionData;

	public const int PUPID_LVUP = 0;

	public const int PUPID_LVUP_MONSTER = 1;

	public const int PUPID_GET_TOWNPOINT = 2;

	public const int PUPID_GET_DIAPOINT = 3;

	public const int PUPID_GET_ITEM = 4;

	public const int PUPID_KEEPCOST = 5;

	public const int PUPID_GET_MYHOME = 6;

	public const int PUPID_CHARA = 7;

	public const int PUPID_GUEST = 8;

	public const int PUPID_FRIENDMONSTER = 9;

	public const int PUPID_ASEVENT = 10;

	public const int PUPID_ADVERTISE = 11;

	public const int PUPID_TENANT = 12;

	public const int PUPID_GET_NICONICO = 13;

	public const int PUPID_GET_WEAPON = 14;

	public const int PUPID_GET_ARMOUR = 15;

	public const int PUPID_GET_ACCESSRY = 16;

	public const int PUPID_QUEST_DUNGEON = 17;

	public const int PUPID_QUEST_MONSTER = 18;

	public const int PUPID_QUEST_START = 19;

	public const int PUPID_SHOP_STOCK = 20;

	public const int PUPID_SHOP_NEW = 21;

	public const int PUPID_SHOP_TENANT = 22;

	public const int PUPID_BUILD_RESIDENT = 23;

	public const int PUPID_RESIDENT_UP = 24;

	public const int PUPID_GET_MEDAL = 25;

	public const int PUPID_TOWNPOPULAR = 26;

	public const int PUPID_ADD_SHOP = 27;

	public const int PUPID_QUEST_MONSTER_START = 28;

	public const int PUPID_QUEST_CONTINUE = 29;

	public const int PUPID_QUEST_CONTINUE_NOT = 30;

	public const int PUPID_QUEST_REST_1MONTH = 31;

	public const int PUPID_TAXINCOME = 32;

	public const int PUPID_BOSS_APPEAR1 = 33;

	public const int PUPID_BOSS_APPEAR2 = 34;

	public const int PUPID_BOSS_APPEAR3 = 35;

	public const int PUPID_BOSS_EXIST = 36;

	public const int PUPID_GET_JOB = 37;

	public const int PUPID_GET_MONEY = 38;

	public const int PUPID_ADD_MENU = 39;

	public const int PUPID_CONTEST_ENTRY = 40;

	public const int PUPID_CONTEST_FIND = 41;

	public const int PUPID_NOTENOUGH_FARM = 42;

	public const int POPUPID_GET_ITEM = 43;

	public const int POPUPID_GET_ITEM_MULTI = 44;

	public const int POPUPID_GET_ITEM_ALL = 45;

	public const int PUPID_GET_ITEM_FROMDUNGEON = 46;

	public const int PUPID_FIND_WORLDMAP = 47;

	public const int PUPID_FIND_CONTESTDATA = 48;

	public const int PUPID_ADD_MAGICPOT = 49;

	public const int PUPID_MAGICPOT_DONE = 50;

	public const int PUPID_NEED_MONSTERFARM = 51;

	public const int PUPID_NOTENTER_ENTRANCE = 52;

	public const int PUPID_GET_MEDAL2 = 53;

	private static Vector3D charge_gpos;

	private static int[] charge_spos;

	public const int RECORD_ID_TENANT = 0;

	public const int RECORD_ID_MONSTER = 1;

	public const int RECORD_ID_CHARA = 2;

	public const int RECORD_ID_SHOP = 3;

	public const int RECORD_ID_ELSE = 4;

	public const int RECORD_ID_END = 5;

	public static readonly string[] RECORD_NAME;

	public static readonly int[] RECORD_MONTH_ID;

	public const int TPP_CNT = 0;

	public const int TPP_ADD = 1;

	public const int TPP_EFF = 2;

	public const int TPP_MAX = 3;

	public const int TPPID_CHARA = 0;

	public const int TPPID_TENANT_BUILD = 1;

	public const int TPPID_TENANT_DESTRUCT = 2;

	public const int TPPID_BOSSQUEST = 3;

	public const int TPPID_ASE_NICONICO = 4;

	public const int TPPID_ASE_POPULAR = 5;

	public const int TPPID_TSTREN_BONUS = 6;

	public const int TPPID_CHARA_DOWN = 7;

	public const int TPPID_EVENT_STOCK = 8;

	public const int TPPID_EVENT = 9;

	public const int TPPID_CONTEST = 10;

	public const int TPPID_ATTRIBUTE_BONUS = 11;

	public static readonly int[] TPP_WAIT;

	public const int OBJMODE_TREASURE = 0;

	public const int OBJMODE_ORE = 1;

	public const int OBJMODE_MONSTER = 2;

	public const int OBJMODE_GOAL = 3;

	public const int OBJSTATE_NORMAL = 0;

	public const int OBJSTATE_FADEOUT = 1;

	public const int OBJSTATE_ITEM_OPEN1 = 2;

	public const int OBJSTATE_ITEM_OPEN2 = 3;

	public const int OBJSTATE_BATTLE = 4;

	public const int DP_EVENT_CNT = 0;

	public const int DP_MODE = 1;

	public const int DP_STATE = 2;

	public const int DP_STATECNT = 3;

	public const int DP_ITEM_TYPE = 4;

	public const int DP_ITEM_DATA = 5;

	public const int DP_MONSTER_DATA = 4;

	public const int DP_MONSTER_HP = 5;

	public const int DP_AX = 6;

	public const int DP_ANIMEINDEX = 7;

	public static int[][] medalParam;

	public const int M_NICONICO = 0;

	public const int M_PUTUP = 1;

	public Vector btmBarMsgList_;

	public const int BTMBARMSG_MODE_ARRIVE = 0;

	public const int BTMBARMSG_MODE_DEPART = 1;

	public bool isDrawAbleBtmBar;

	public static int drawAbleBtmBarCnt;

	public const int DISPBTMBAR_ANIME = 6;

	public const int EFFBTMBAR_EFF_TIME = 50;

	public const int EFFBTMBAR_EFF_JUMPTIME = 4;

	private const int EFFBTMBAR_INDEX_TYPE = 0;

	private const int EFFBTMBAR_INDEX_WAIT = 1;

	private const int EFFBTMBAR_INDEX_ADD = 2;

	private const int EFFBTMBAR_INDEX_OLD_TOWNPOPULARPOINT = 3;

	private const int EFFBTMBAR_INDEX_NOW_TOWNPOPULARPOINT = 4;

	private static Vector questList;

	private static Vector manyMonsterQuestList;

	private static readonly int[] QUESTDUNGEON_RARE_RATE;

	private static Vector itemList;

	private static Vector itemListRare;

	private static Vector equipList;

	private static Vector equipListRare;

	public const int GETID_ITEM = 0;

	public const int GETID_WEAPON = 1;

	public const int GETID_ARMOUR = 2;

	public const int GETID_ACCESSORY = 3;

	public const int GETID_MONEY = 4;

	public const int GETID_ORE = 5;

	public const int GETID_MAX = 6;

	public static readonly int[] GETEQUIP_RATE;

	public static int[][] mpParam;

	public const int TI_M1 = 0;

	public const int TI_M2 = 1;

	public const int TI_M3 = 2;

	public const int TI_M4 = 3;

	public const int TI_KL = 4;

	public const int MPPARAM_MAX = 999;

	public static string MPOT_FUKIDASHI;

	public static int MPOT_FUKIDASHI_SEB;

	public static readonly string[][] MPOT_FUKIDASHIS;

	public static int[] mpotOpenUpParam;

	public const int EOT00 = 0;

	public const int EOT01 = 500;

	public const int EOT02 = 1000;

	public static readonly int[][] EVA_OBJTYPE;

	public static readonly string[][] PRESENET_MSG;

	private const float w_upRank = 0.8f;

	private const float w_type = 0.2f;

	private const float w_combi = 0.5f;

	private const float w_evaItem = 0.5f;

	private static int[] gup_ret;

	public static readonly int[] MENTALUP_MEDAL;

	public static readonly int[] MENTALUP_JOBCHANGE;

	public const int BTMBAR_TYPE_QUEST = 0;

	public const int BTMBAR_TYPE_BAR = 1;

	public const int BTMBAR_TYPE_TUTORIAL = 2;

	public const int BTMBAR_TYPE_POPUP = 3;

	public static bool[] isBuildNew;

	private static int[][] POPULARITY_IMGDATA;

	private const int POPULARITY_IMGDATA_INDEX_POPULAR = 0;

	private const int POPULARITY_IMGDATA_INDEX_BAR1_BACK = 1;

	private const int POPULARITY_IMGDATA_INDEX_BAR1_BAR = 2;

	private const int POPULARITY_IMGDATA_INDEX_BAR2_BACK = 3;

	private const int POPULARITY_IMGDATA_INDEX_BAR2_BAR = 4;

	public const int MOA_DIRECT = 0;

	public const int MOA_FROM_X = 1;

	public const int MOA_TO_X = 2;

	public const int MOA_TIME = 3;

	public const int MANIME_TIME_WAIT = 20;

	public const int MANIME_TIME_MOVE = 30;

	public const int MANIME_PX_LEFT = 75;

	public const int MANIME_PX_RIGHT = 98;

	public static readonly int[][] MOVE_DATA;

	public static readonly int[] MPOTINDEX;

	private static readonly int[][] MP_LADDER_OFF;

	private static readonly int[][] MP_CHARA_OFF;

	private static readonly int[][] MP_BAR_OFF;

	private static readonly int[][] MP_POT_OFF;

	private static readonly int[][] MP_FIRE_OFF;

	private static readonly int[][] MP_STEAM_OFF;

	public const int MP_MODE_NORMAL = 0;

	public const int MP_MODE_ITEM = 1;

	public static readonly string[] QUESTJOIN_EVA_STR;

	public static readonly int[][] QUESTJOIN_EVA_RATEDATA;

	public static readonly string[] QUESTCONTINUE_EVA_STR;

	public const int OPENGAMETYPE_NORMAL = 0;

	public const int OPENGAMETYPE_MAX = 1;

	public const int OPENGAMETYPE_MAX2 = 2;

	private static Vector<int[]> work_rideCharaList;

	private Vector<int> work_appearVehicleIdList;

	private Vector<Mapchip> work_horseAppearAddressList;

	private Vector<Mapchip> work_balloonAppearAddressList;

	private Vector<Mapchip> work_shipAppearAddressList;

	public const int EVENTFLG_TENANTMOVE = 1;

	public const int EVENTFLG_INITBUILD_ROAD = 2;

	public const int EVENTFLG_INITBUILD_TENANT = 4;

	public const int MENUOPENID_00_MPOT = 0;

	public const int MENUOPENID_01_QUEST = 1;

	public const int MENUOPENID_02_RANKUP = 2;

	public const int MENUOPENID_03_SHOP = 3;

	public const int MENUOPENID_04_CONTEST = 4;

	public const int MENUOPENID_05_MONSTER = 5;

	public const int MENUOPENID_06_PRESENT = 6;

	public const int MENUOPENID_07_WORLDMAP = 7;

	public const int MENUOPENID_08_TITLEDICTIONARY = 8;

	public const int MWSTATE_NOTDISP = 0;

	public const int MWSTATE_MONSTER = 1;

	public const int MWSTATE_INCOME = 2;

	public const int MWSTATE_NEXTSEASON = 3;

	public const int MWSTATE_TOWN_ATTRIBUTE = 4;

	public static readonly int[] MWANIME_MONSTER;

	public static readonly int[] MWANIME_INCOME;

	public static readonly int[] MWANIME_NEXTSEASON;

	public static readonly int[] MWANIME_TOWN_ATTRIBUTE;

	public const bool MW_CHECK_TOWN_ATTRIBUTE = false;

	public static readonly int[] MWANIME_ALL;

	public const int MONTHWINDOW_MNUM = 0;

	public const int MONTHWINDOW_MPOINT = 1;

	public const int MONTHWINDOW_ADD = 2;

	public const int MONTHWINDOW_SUB = 3;

	public const int MONTHWINDOW_SUM = 4;

	public const int MONTHWINDOW_CHARADATAID = 5;

	public const int MONTHWINDOW_ATTRIBUTE1 = 6;

	public const int MONTHWINDOW_ATTRIBUTE2 = 7;

	public const int MONTHWINDOW_MAX = 8;

	public const int TOWNATTRIBUTETREND_INDEX_DATAID = 0;

	public const int TOWNATTRIBUTETREND_INDEX_ADD = 1;

	public const int TOWNATTRIBUTETREND_INDEX_MONTHCNT = 2;

	public const int TOWNATTRIBUTETREND_INDEX_MAX = 3;

	private static Vector<int[]> work_townAttributeTrendList;

	public static bool PAD_KEY_SELECT_ON;

	private const int DUNGEONBAR_LEFT_W = 177;

	private const int DUNGEONBAR_LEFT_RIGHT = 77;

	private int DUNGEONBAR_H;

	private const int DUNGEONBAR_LEFT_X = -8;

	private const int DUNGEONBAR_RIGHT_X = 153;

	private const int DUNGEONBAR_MONSTER_AX = 7;

	private const int DUNGEONBAR_TREASURE_AX = 7;

	public static Vector<int[]> dungeonBar_chargeEffList;

	public const int DUNGEON_CAMERA_RATE = 10;

	public static int[] DUNGEONSEARCH_EFF_ANIME;

	public static int[] DUNGEONBAR_FLYTIME;

	public Vector<int[]> dungeon_itemEffList_;

	public const int DUNGEON_EFFID_ITEM = 0;

	public static int[] DUNGEON_ITEM_ANIME;

	public static int DUNGEON_ITEM_HEIGHT;

	public const int POPULARBONUS_EFFSTATE_NORMAL = 0;

	public const int POPULARBONUS_EFFSTATE_BONUS = 1;

	private static Vector<Quest> work_selectMonsterQuestList;

	private static Vector<Quest> work_selectQuestList;

	public const int DRAWTRESURE_TYPE_SIDE_BACK = 0;

	public const int DRAWTRESURE_TYPE_SIDE_FRONT = 1;

	public const int DRAWTRESURE_TYPE_SLANT = 2;

	public const int DRAWTRESURE_COLOR_RED = 0;

	public const int DRAWTRESURE_COLOR_GOLD = 1;

	public static int[] EFF_ORE1_POS;

	public static int[] EFF_ORE2_POS;

	public static int[][] EFF_ORE_SEBF;

	private static Vector<MonsterData> work_appearMonsterDataList;

	private static Vector<MonsterData> work_appearMonsterDataList2;

	private Vector<MonsterData> worldMap_belongMonsterDataList;

	private Vector<MonsterData>[] work_monsterDataListAry;

	public const int RESEARCHP_TOWN_POINT = 0;

	public const int RESEARCHP_DIAMOND = 1;

	public const int RESEARCHP_MAX = 2;

	public static string[] RESEARCHP_NAME;

	public static string[] RESEARCHP_NAME_BIG;

	public const int COSTTYPE_RP_TOWNPOINT = 0;

	public const int COSTTYPE_RP_DIAMOND = 1;

	public const int COSTTYPE_MONEY = 2;

	public const int TIMEEVENT_INDEX_EVENTID = 0;

	public const int TIMEEVENT_INDEX_CNT = 1;

	public const int TIMEEVENT_INDEX_TIME = 2;

	public const int TIMEEVENT_INDEX_STATE = 3;

	public const int TIMEEVENT_INDEX_STATECNT = 4;

	public const int TIMEEVENT_INDEX_MAX = 5;

	public const int TIMEEVENT_EVENTID_ENTRYCONTEST = 0;

	public const int TOWNPOPULAR_ACT_CHARA = 0;

	public const int TOWNPOPULAR_ACT_CHARA_MONSTER = 1;

	public const int TOWNPOPULAR_ACT_ASEVENT = 2;

	public const int TOWNPOPULAR_ACT_MEDAL = 3;

	public const int TOWNPOPULAR_ACT_CHARA2 = 6;

	public int work_addMedalNum_;

	public const int BONUSREPORT_IDX_TYPE = 0;

	public const int BONUSREPORT_IDX_CNT = 1;

	public const int BONUSREPORT_IDX_DATAID = 2;

	public const int BONUSREPORT_IDX_VALUE1 = 3;

	public const int BONUSREPORT_IDX_BONUS_MULTINUM = 4;

	public const int BONUSREPORT_IDX_MAX = 5;

	public const int BONUSREPORTTYPE_ATTRIBUTE = 0;

	public const int BONUSREPORTTYPE_AREACHARA = 1;

	public static int[] BONUSREPORT_ANIMETIME;

	private const int BONUSREPORT_ANIMEINDEX_FADEIN = 0;

	private const int BONUSREPORT_ANIMEINDEX_WAIT = 1;

	private const int BONUSREPORT_ANIMEINDEX_EFFECT = 2;

	private const int BONUSREPORT_ANIMEINDEX_FADEOUT = 3;

	private const int BONUSREPORT_WINDOW_W = 112;

	private const int BONUSREPORT_WINDOW_H = 74;

	private Vector<CharacterData> randomCharaDataList;

	public const int GAMEFLAG_NOT_GATEROUTE = 1;

	public const int GAMEFLAG_GUEST_COME = 2;

	public const int GAMEFLAG_MAP_ALLBLACK = 4;

	public const int GAMEFLAG_WEAPON_FINDOK_BOW = 8;

	public const int GAMEFLAG_WEAPON_FINDOK_GUN = 16;

	public const int GAMEFLAG_TAMER_JOINQUEST = 32;

	public const int GAMEFLAG_APPEAR_AREACHARA_OK = 64;

	public const int GAMEFLAG_MAGICPOTDONE_POPUP = 128;

	public const int GAMEFLAG_BUG_ADD_LIVRARY = 256;

	public const int MOVING_JOINMAX = 5;

	private const int MOVINGDATA_RESERVENUM = 100;

	private Vector<CharacterData> work_movingAddCharaDataList;

	public const int METERID_GAGE_REVIEW = 0;

	public const int METERID_GAGE_REVIEW02 = 1;

	public const int METERID_WND_EXPBAR = 2;

	public const int METERID_METER_EVENT = 3;

	public const int METERID_BTMBAR_HP = 4;

	public const int METERID_FARM = 5;

	public const int TOWNRANK_MIN = 0;

	public const int TOWNRANK_MAX = 5;

	public const int TESTLOG_00_DAY = 0;

	public const int TESTLOG_01_WORLDMAP = 1;

	public const int TESTLOG_02_MONEY = 2;

	public const int TESTLOG_03_RP_TOWNPOINT = 3;

	public const int TESTLOG_04_RP_DIAMONDPOINT = 4;

	public const int TESTLOG_10_TOWN_RANK = 5;

	public const int TESTLOG_11_TOWN_POPULAR = 6;

	public const int TESTLOG_12_QUEST_RANK = 7;

	public const int TESTLOG_13_QUEST_POINT = 8;

	public const int TESTLOG_20_MONTH_INCOME = 9;

	public const int TESTLOG_21_MONTH_UPKEEP = 10;

	public const int TESTLOG_22_MONTH_SUM = 11;

	public const int TESTLOG_30_CHARA_NUM = 12;

	public const int TESTLOG_31_GUEST_NUM = 13;

	public const int TESTLOG_32_FRIENDMONSTER_NUM = 14;

	public const int TESTLOG_33_TENANTNUM = 15;

	public const int TESTLOG_34_EXTEND_NUM = 16;

	public const int TESTLOG_35_CHARALV_MAX = 17;

	public const int TESTLOG_355_AVERAGE_PARAM = 18;

	public const int TESTLOG_36_MENTAL_SATISFY_MAX = 19;

	public const int TESTLOG_37_MENTAL_SATISFY_AVE = 20;

	public const int TESTLOG_38_MENTAL_WORK_MAX = 21;

	public const int TESTLOG_39_MENTAL_WORK_AVE = 22;

	public const int TESTLOG_40_MYHOME_NUM = 23;

	public const int TESTLOG_41_NICKNAME = 24;

	public const int TESTLOG_50_BUILD_NUM = 25;

	public const int TESTLOG_51_PRESENT_NUM = 26;

	public const int TESTLOG_52_ASEVENT_NUM = 27;

	public const int TESTLOG_53_QUEST_NUM = 28;

	public const int TESTLOG_54_CONTEST_NUM = 29;

	public const int TESTLOG_55_SHOP_ITEM_NUM = 30;

	public const int TESTLOG_56_SHOP_TENANT_NUM = 31;

	public const int TESTLOG_57_USEITEM_TENANT = 32;

	public const int TESTLOG_58_USEITEM_MAGICPOT = 33;

	public const int TESTLOG_59_USEITEM_MONSTER = 34;

	public const int TESTLOG_60_JOBCHANGE = 35;

	public const int TESTLOG_61_DOWNNUM = 36;

	public const int TESTLOG_62_SHOP_EXCHANGE_DIAPOINT = 37;

	public const int TESTLOG_100_SKIPRATE = 38;

	public const int TESTLOG_MAX = 39;

	public string[] TESTLOG_NAME;

	public const int LOG_ATTRIBUTE_NICKNAMEID = 0;

	public const int LOG_ATTRIBUTE_1_ID = 1;

	public const int LOG_ATTRIBUTE_1_POINT = 2;

	public const int LOG_ATTRIBUTE_2_ID = 3;

	public const int LOG_ATTRIBUTE_2_POINT = 4;

	public const int LOG_ATTRIBUTE_3_ID = 5;

	public const int LOG_ATTRIBUTE_3_POINT = 6;

	public const int LOG_ATTRIBUTE_4_ID = 7;

	public const int LOG_ATTRIBUTE_4_POINT = 8;

	public const int LOG_ATTRIBUTE_5_ID = 9;

	public const int LOG_ATTRIBUTE_5_POINT = 10;

	public const int LOG_NICKNAME_1_ID = 11;

	public const int LOG_NICKNAME_1_POINT = 12;

	public const int LOG_ATTRIBUTE_MAX = 21;

	private static Vector<AttributeData> work_testLogAttributeList;

	private static int[][] GUEST_APPEAR_DATA;

	private static Vector<GuestData> work_appearGuestDataList;

	public const int REVIEW_PRESENT_MONEY = 20000;

	public const int MONTHSELLLOG_TYPE_TENANT = 0;

	public const int MONTHSELLLOG_TYPE_MONSTER = 1;

	public const int MONTHSELLLOG_TYPE_UPDATEWEEK = 2;

	private long check_time_save;

	private Vector<int[]> work_buildPortAddressList;

	public static UserData GetInstance()
	{
		return null;
	}

	public static void PrintOut()
	{
	}

	public static void Update_45v1()
	{
	}

	public static void Update_78v2()
	{
	}

	public static void Update_12v3()
	{
	}

	private UserData()
	{
	}

	public void Init_common()
	{
	}

	public void Init()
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

	public void NewGame(bool isGameStart)
	{
	}

	public void Setting()
	{
	}

	public Character2 Appear_human(int objId, int characterDataId)
	{
		return null;
	}

	public void SetInitPosData(int[] appearAddress, Character2 chara)
	{
	}

	public Character2 Appear_monster(int objId, MonsterData monsterData, int[] appear_address, int monsterObjType)
	{
		return null;
	}

	public void Update()
	{
	}

	public void Update_appear_manage()
	{
	}

	public Character2 Update_appear()
	{
		return null;
	}

	public int Get_appearCharaDataId()
	{
		return 0;
	}

	public int Get_appearGuestDataId()
	{
		return 0;
	}

	public void Draw_dynamicRender(Graphics g)
	{
	}

	public void Draw_afterZSort(Graphics g)
	{
	}

	public void Set_userPlayerMode()
	{
	}

	public void Update_userPlayerMode()
	{
	}

	public void Draw_userPlayerMode(Graphics g, int frame)
	{
	}

	public void Set_collisionPos()
	{
	}

	public int[] GetCollisionData(int retIndex, int collisionId)
	{
		return null;
	}

	public int[] GetCollisionDataWeapon(int retIndex, int collisionId, Character2 human)
	{
		return null;
	}

	public void StartHitEffect(Vector3D charger_pos, Vector3D target_pos, Character2 ef_chara)
	{
	}

	public void RecordAddMoney(int recordId, int value)
	{
	}

	public void RecordSubMoney(int recordId, int value)
	{
	}

	public void RecordReset()
	{
	}

	public void Update_addTPP()
	{
	}

	public void Add_townPopularPoint_regist(int add, bool effect, int fromId)
	{
	}

	public void Add_townPopularPointNow(int add, bool effect)
	{
	}

	public void Check_townPopularBonus()
	{
	}

	public void StockTownPopularPoint(int add)
	{
	}

	public void Buy_item(ItemData buyItemData, ref Vector buyList, int num)
	{
	}

	public void Sell_item(ItemData sellItem, ref Vector sellList, int num)
	{
	}

	public void Present_item(ItemData presentItem, int itemNum, ref Vector presentList)
	{
	}

	public void Collision_proc(Character2 p1, Character2 p2)
	{
	}

	public void Collision()
	{
	}

	public Tenant Proc_buildDungeon(QuestData questData, int treasureLv, int[] appear_address)
	{
		return null;
	}

	public static SubForm SetMedalParam(CharacterData charaData, int up_niconico, int up_putup, bool medalCelemony = false, int medalNum = 1)
	{
		return null;
	}

	public void Regist_btmBarMsg(int mode, int charaDataId)
	{
	}

	public void Update_btmBarMsg()
	{
	}

	public void Draw_btmBarMsg(Graphics g)
	{
	}

	public void Set_btmBarDrawInfo(bool isDrawAble)
	{
	}

	public void Regist_effectBtmBar(int wait, int add)
	{
	}

	public void Update_effectBtmBar()
	{
	}

	public Quest Generate_questObj(int questType)
	{
		return null;
	}

	public Quest Generate_questObj(int quest_type, QuestData questData)
	{
		return null;
	}

	public QuestData Get_useQuestData(int quest_type)
	{
		return null;
	}

	public int[][] Get_questItemList(int treasureLv, int treasureNum, int typeQuest)
	{
		return null;
	}

	public void Update_residentFlg(bool popUp)
	{
	}

	public static void Set_magicPotParam(ItemData itemData, int itemNum)
	{
	}

	public void SubMagicPotPoint(MagicPotRecipeData mpotRecipe)
	{
	}

	public bool ChPayMagicPotPoint(MagicPotRecipeData mpotRecipe)
	{
		return false;
	}

	public int GetGameStartWeekNum()
	{
		return 0;
	}

	public int Is_openMPotDevelWindow()
	{
		return 0;
	}

	public void OpenMPotDevelWindow()
	{
	}

	public void OpenMPotDevelWindowSetParam(int[] upParam, int useMaterialNum)
	{
	}

	public void Test_charaParam(int eva, int mode)
	{
	}

	public void Test_monsterParam(int eva, int mode)
	{
	}

	public int GetUpParamEva(int nowRank, int nextRank, int jobType, int objType)
	{
		return 0;
	}

	public int GetUpParamEva_Item(int combi, int eva_item)
	{
		return 0;
	}

	public int[] Get_upParamutUpAndNicoNico(int eva, CharacterData charaData)
	{
		return null;
	}

	public string GetUpParamMsg(int eva)
	{
		return null;
	}

	public int GetUpParamIndex(int eva)
	{
		return 0;
	}

	public int Get_btmBarAy(int type)
	{
		return 0;
	}

	public void Add_questRank()
	{
	}

	public int Get_myHomeTax()
	{
		return 0;
	}

	public void RefreshNewEquip()
	{
	}

	public void RefreshNewEquipParts(int id)
	{
	}

	public void RefreshNewItem()
	{
	}

	public void RefreshNewQuest()
	{
	}

	public void RefreshNewTenantData()
	{
	}

	public bool IsExist_shopSeeItem(int costType = -1)
	{
		return false;
	}

	public bool IsExist_shopSeeTenant()
	{
		return false;
	}

	public bool IsExistAsEventNew()
	{
		return false;
	}

	public void SetIsExistBuildNew()
	{
	}

	public bool IsExistBuildNew()
	{
		return false;
	}

	public bool IsExistCharaNew()
	{
		return false;
	}

	public bool IsExistQuestNew()
	{
		return false;
	}

	public bool Is_existItemNew()
	{
		return false;
	}

	public bool Is_existEquipNew()
	{
		return false;
	}

	public void Draw_townPopular(Graphics g)
	{
	}

	public int Get_drawTownPopularPoint()
	{
		return 0;
	}

	public void Set_continueGameData()
	{
	}

	public void Reflect_continueGameData(bool isTitleForm)
	{
	}

	public void RotateTestPlayParam()
	{
	}

	public void AddTestPlayerParam(int tppId, int addValue)
	{
	}

	public void Draw_charaInfoChara(Graphics g, Character2 chara, CharacterData charaData, int temp_frame)
	{
	}

	public void RefreshMonthDieMData()
	{
	}

	public void RegistMonthDieMData(MonsterData monsterData)
	{
	}

	public void Stock_shopItem()
	{
	}

	public int GetTenantRootNum()
	{
		return 0;
	}

	public bool ProcChaseCommandFromInfoWindow(CharacterData charaData)
	{
		return false;
	}

	public Character2 Get_charaInTown(CharacterData charaData)
	{
		return null;
	}

	public bool IsHaveRecoverItem()
	{
		return false;
	}

	public void Draw_charaPowerBarToSubForm(Graphics g, int dx, int dy, ItemData itemData_, Character2 chara, bool eff, int frame_, int itemNum = 1)
	{
	}

	public void Draw_mporThrow(Graphics g, int frame)
	{
	}

	public void Draw_mentalUp(Graphics g, int ox, int oy, int page, int pageCnt, CharacterData temp_charaData)
	{
	}

	public void Draw_charaPutUpBonus(Graphics g, CharacterData charaData, int frame, int index)
	{
	}

	public void Draw_charaItemBonus(Graphics g, CharacterData charaData, int frame, int type)
	{
	}

	public void Draw_develMPot(Graphics g, int ox, int oy, int updateCnt)
	{
	}

	public void Draw_magicPot(Graphics g, int ox, int oy, int mpLv, int updateFrame, int speed, int mode)
	{
	}

	public int Get_questJoinCommentIndex(Quest quest)
	{
		return 0;
	}

	public int GetQuestContinueCommentIndex(Quest quest, QuestData questData)
	{
		return 0;
	}

	public void Draw_twoFaceCharaIcon(Graphics g, int dx1, int dx2, int dy, int data1, int data2)
	{
	}

	public void Proc_openGameElement(int openGameType)
	{
	}

	public void Open_allMenu()
	{
	}

	public Tenant Get_tenantFromAddress(int ax, int ay)
	{
		return null;
	}

	public static void Set_drawParam_subFormFrame(int seb, int[] imgInfo, int animeIndex, int direct, int updateCnt, int gameFlag = 0)
	{
	}

	public static void Draw_player_subForm_ZSort(Graphics g, int x, int y)
	{
	}

	public static void Draw_player_subForm(Graphics g, int x, int y)
	{
	}

	public static void Draw_player_subForm(Graphics g, int x, int y, int weaponId, int animeIndex)
	{
	}

	public static void Set_monster_subForm(int seb, int bodyImg, int animeIndex, int direct, int updateCnt, int gameFlag = 0)
	{
	}

	public static void Draw_monster_subForm(Graphics g, int x, int y, int animeIndex)
	{
	}

	public static void Draw_subForm_monster_new(Graphics g, int ox, int oy, MonsterData monsterData, int seb, int animeIndex, int direct, int updateCnt, int gameFlag = 0)
	{
	}

	public static void Draw_subForm_rideChara(Graphics g, int ox, int oy, object rideData, MonsterData monsterData, int direct, int updateCnt, int gameFlag = 0)
	{
	}

	public Character2 Appear_vehicle(int charaIndex, int vehicleId, int[] appear_address)
	{
		return null;
	}

	public void Appear_vehicle_test()
	{
	}

	public void Appear_vehicle()
	{
	}

	public void Create_vehicleObj(int vehicleId)
	{
	}

	private Vector<Mapchip> Get_horseAppearAddressList()
	{
		return null;
	}

	private Vector<Mapchip> Get_balloonAppearAddressList()
	{
		return null;
	}

	public Vector<Mapchip> Get_shipAppearAddressList()
	{
		return null;
	}

	public Tenant Get_tenantFromObjId(int objId)
	{
		return null;
	}

	public WorldMapData Get_worldMapData()
	{
		return null;
	}

	public void Set_worldMapDataId(int worldMapDataId)
	{
	}

	public int Get_mapDirect()
	{
		return 0;
	}

	public int Get_fenceImgId()
	{
		return 0;
	}

	public int Get_gateImgId()
	{
		return 0;
	}

	public void Set_townExtendIndex(int townExtendIndex)
	{
	}

	public int Get_townExtendIndex()
	{
		return 0;
	}

	public bool Is_inEntranceArea(int[] address)
	{
		return false;
	}

	public bool Is_inEntranceArea(int addressX, int addressY)
	{
		return false;
	}

	public bool Check_eventFlg(int id)
	{
		return false;
	}

	public void On_eventFlg(int id)
	{
	}

	public void Off_eventFlg(int id)
	{
	}

	public bool Is_menuOpenFlag(int menuOpenId, bool isNew = false)
	{
		return false;
	}

	public void On_menuOpenFlag(int menuOpenId, bool isNew)
	{
	}

	public void Off_menuOpenFlag(int menuOpenId, bool isNew)
	{
	}

	public void Open_menu(int menuOpenId, bool drawNew, bool drawPopUp)
	{
	}

	public MapchipData Get_worldMapPlainData()
	{
		return null;
	}

	public void Set_monthWindowData()
	{
	}

	public void ChangeMWState(int state)
	{
	}

	public void Update_monthWindow(int monthCnt)
	{
	}

	public void Draw_monthWindow(Graphics g)
	{
	}

	public void Cal_townAttributeAll()
	{
	}

	public void Proc_townAttributeTrend(bool isGameStart = false)
	{
	}

	private void Copy_townAttributeValue()
	{
	}

	private void Set_townAttributeValue()
	{
	}

	private void Create_townAttributeTrendList()
	{
	}

	public void Update_townAttributeTrend()
	{
	}

	public Vector<int[]> Get_townAttributeTrendList()
	{
		return null;
	}

	public AttributeData Get_topTownAttributeTrend()
	{
		return null;
	}

	public AttributeData Get_attributeDataOrder(int order)
	{
		return null;
	}

	public AttributeData Get_attributeDataTrendOrder(int order)
	{
		return null;
	}

	public string Get_attributeTownName()
	{
		return null;
	}

	public static void Set_padKeySelectOn(bool on)
	{
	}

	public static bool Is_padKeySelectOn()
	{
		return false;
	}

	public void Update_dungeonBar()
	{
	}

	private void Update_dungeonCameraPos()
	{
	}

	private int Get_dungeonDrawX(int progressValue)
	{
		return 0;
	}

	public void Draw_dungeonBar(Graphics g)
	{
	}

	private int Get_scrollX(bool isBack)
	{
		return 0;
	}

	public void Set_dungeonBarChargeEff(Character2 chara, bool backCharaAssist)
	{
	}

	public void Draw_dungeonTresureIcon(Graphics g, int ox, int oy, int treasureType, int treasureDataId)
	{
	}

	public void Regist_dungeon_itemEff(int effId, int wait, int type, int dataId, int progress)
	{
	}

	private void Update_dungeon_itemEff()
	{
	}

	private void Draw_dungeon_itemEff(Graphics g, int oy)
	{
	}

	public void Change_popularBonusEffState(int state)
	{
	}

	public bool Is_popularBonusEffState_bonus()
	{
		return false;
	}

	private void Update_popularBonusEff()
	{
	}

	public void Init_questList()
	{
	}

	public void Regist_quest(Quest quest)
	{
	}

	public void Remove_quest(Quest quest)
	{
	}

	public bool Is_selectQuest()
	{
		return false;
	}

	public bool Is_selectMonsterQuest()
	{
		return false;
	}

	public bool Is_selectMonsterQuest_start()
	{
		return false;
	}

	public bool Is_selectDungeonQuest()
	{
		return false;
	}

	public bool Is_selectDungeonQuest_start()
	{
		return false;
	}

	public Vector<Quest> Get_selectMonsterQuestList()
	{
		return null;
	}

	public Quest Get_selectDungeonQuest()
	{
		return null;
	}

	public Vector<Quest> Get_selectQuestList()
	{
		return null;
	}

	public void Draw_tresure(Graphics g, int ox, int oy, int imgId, int sebF, bool insert = false, int depth = 0)
	{
	}

	public void Draw_tresure_new(Graphics g, int ox, int oy, int drawTresureType, int direct, int colorId, bool isOpen, bool insert = false, int depth = 0)
	{
	}

	public void Draw_tresure_ore(Graphics g, int ox, int oy, int updateCnt, bool isOpen, bool insert = false, int depth = 0)
	{
	}

	public void Update_appearMonsterDataList()
	{
	}

	private void Set_worldMap_belongMonsterDataList()
	{
	}

	public bool Is_priMonsterData_appear(MonsterData monsterData)
	{
		return false;
	}

	public MonsterData Create_friendMonsterData(MonsterData base_monsterData)
	{
		return null;
	}

	private void Add_friendMonsterDataList(MonsterData monsterData)
	{
	}

	public void Remove_friendMonsterDataList(MonsterData monsterData)
	{
	}

	public void Appear_friendMonsterObj(MonsterData friendMonsterData, Character2 monster = null)
	{
	}

	public void Add_researchPoint(int researchId, int add)
	{
	}

	public void Sub_researchPoint(int researchId, int sub)
	{
	}

	public bool Check_payResearchPoint(int researchId, int cost)
	{
		return false;
	}

	public int Get_researchPoint(int researchId)
	{
		return 0;
	}

	public void Set_researchPoint(int researchId, int value)
	{
	}

	public void Draw_researchPointIcon(Graphics g, int ox, int oy, int researchId)
	{
	}

	public bool CheckPay_costType_value(int costType, int value, bool actEvent = false, bool pay = false, int recordId = 0)
	{
		return false;
	}

	public Character2 Appear_guest(int objId, int guestDataId)
	{
		return null;
	}

	public void Set_entryContestData(ContestData contestData)
	{
	}

	public ContestData Get_entryContestData()
	{
		return null;
	}

	public bool Is_entryContest()
	{
		return false;
	}

	public void Regist_timeEvent(int eventId, params int[] intAry)
	{
	}

	public void Update_timeEvent(int frame)
	{
	}

	public int Draw_timeEvent(Graphics g, int ox, int oy, bool isSubWindow)
	{
		return 0;
	}

	public void Proc_townPopularEvent(int[] eventScript)
	{
	}

	public void Regist_bonusReport(int type, int dataId, int value1 = 0)
	{
	}

	public void Update_bonusReport()
	{
	}

	public void Draw_bonusReport(Graphics g)
	{
	}

	public Vector<CharacterData> Get_randomCharacterDataList()
	{
		return null;
	}

	public void Reset_randomCharacterDataList()
	{
	}

	public QuestData Get_bossQuestData()
	{
		return null;
	}

	public void Advance_bossQuestData()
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

	public void Proc_moving_setData(WorldMapData next_worldMapData)
	{
	}

	public void Proc_moving_firstUpdate()
	{
	}

	public bool Is_movingAddCharaOk()
	{
		return false;
	}

	public void Proc_movingData()
	{
	}

	public void Proc_movingData_finish()
	{
	}

	private void Save_movingData(int worldMapDataId)
	{
	}

	private void Load_movingData(int worldMapDataId)
	{
	}

	public int Get_townPopularPoint()
	{
		return 0;
	}

	public void Set_townPopularPoint(int value)
	{
	}

	public void Add_townPopularPoint(int add)
	{
	}

	public static void Draw_meter(Graphics g, int ox, int oy, int meterId, params int[] meterValues)
	{
	}

	public void Set_townRank(int value)
	{
	}

	public int Get_townRank()
	{
		return 0;
	}

	public void Add_townRank(int add)
	{
	}

	public void Set_questRank(int value)
	{
	}

	public int Get_questRank()
	{
		return 0;
	}

	public void Add_questRank(int value)
	{
	}

	public void Set_followFriendMonster(Character2 chara)
	{
	}

	public void Update_testLogMonth()
	{
	}

	public void Count_testLogParam(int testLogId, int add = 1)
	{
	}

	public void Set_testLogParam(int testLogId, int value)
	{
	}

	public void Draw_tempJobChara(Graphics g, int ox, int oy, int seb, int direct, int animeIndex, JobData jobData, int gameFlag, int charaDataId)
	{
	}

	public void Set_attributeReport_nickNameData(int nickNameDataId)
	{
	}

	public NickNameData Get_attributeReport_nickNameData()
	{
		return null;
	}

	public int Get_charaAppearRate()
	{
		return 0;
	}

	public int Get_charaAppearAbleNum()
	{
		return 0;
	}

	public int Get_charaAppearNum()
	{
		return 0;
	}

	public void Set_medalNum(int medalNum)
	{
	}

	public int Get_medalNum()
	{
		return 0;
	}

	public void Add_medalNum(int add = 1)
	{
	}

	public void Add_testLogAttribute()
	{
	}

	public void Proc_monsterQuestSelectAble2(Quest select_quest = null)
	{
	}

	private int Get_guestAppearEva()
	{
		return 0;
	}

	private int Get_guestAppearRate()
	{
		return 0;
	}

	private int Get_guestAppearMax()
	{
		return 0;
	}

	private int Get_guestAppearNum()
	{
		return 0;
	}

	public void Set_appearCnt_chara(int value)
	{
	}

	public int Get_appearCnt_chara()
	{
		return 0;
	}

	public void Update_appearCnt_chara()
	{
	}

	public void Set_appearCnt_guest(int value)
	{
	}

	public int Get_appearCnt_guest()
	{
		return 0;
	}

	public void Update_appearCnt_guest()
	{
	}

	public string LogOut_test_group(Group group, string groupName)
	{
		return null;
	}

	public string LogOut_test_groupAndMember(Group group, string groupName)
	{
		return null;
	}

	public string LogOut_test_chara(Character2 chara)
	{
		return null;
	}

	public bool Is_review()
	{
		return false;
	}

	public bool Is_review_getPrezent()
	{
		return false;
	}

	public void Set_monthSellTop(int value)
	{
	}

	public int Get_monthSellTop()
	{
		return 0;
	}

	public void Add_questClearNum(int add = 1)
	{
	}

	public void Set_questClearNum(int value)
	{
	}

	public int Get_questClearNum()
	{
		return 0;
	}

	public void Add_asEventNum(int add = 1)
	{
	}

	public void Set_asEventNum(int value)
	{
	}

	public int Get_asEventNum()
	{
		return 0;
	}

	public void Proc_checkJoinQuestId()
	{
	}

	public void Cal_monthSellLog(int monthSellLogType, int dataId, int value)
	{
	}

	public string LogOut_monthSellLog()
	{
		return null;
	}

	public void Reset_monthSellLog()
	{
	}

	public void Proc_reBuildPort()
	{
	}

	public void Add_attributeCharaDownNum()
	{
	}

	public void Multi_attributeCharaDownNum()
	{
	}

	public void Check_procTime(string tag = "", bool init = false)
	{
	}

	public void Proc_check_asEventTownExtend1()
	{
	}

	public void Proc_check_asEvent()
	{
	}

	public void Proc_check_chara()
	{
	}

	public void Set_buildPortInfo(ref int addressX, ref int addressY, ref int direct)
	{
	}

	public Vector<int[]> Get_buildPortAddressList()
	{
		return null;
	}

	public void Check_portTenant()
	{
	}

	public void Check_dungeonQuest()
	{
	}

	public void Proc_getRankUpBonus()
	{
	}

	public void Check_nextWorldMap()
	{
	}

	public void Proc_bugAddLivrary()
	{
	}
}
