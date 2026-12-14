using data;
using java.io;
using java.util;
using kairo.unity.m3d4.util3d;
using kairo.unity.ui;
using main;

namespace game;

public class Character2
{
	public static AppData apdat_;

	public static Canvas canvas_;

	public static UserData udat_;

	public int charaDataId_;

	public int objId_;

	public int objType_;

	public int objSize_;

	public int animeIndex_;

	public int direct_;

	public int seb_;

	public int sebCnt_;

	public Vector script_;

	public Vector3D pos_;

	public Vector3D drawPos_;

	public Vector3D shadowPos_;

	public Vector3D goalPos_;

	public Vector3D goalPos2_;

	public Vector3D v_;

	public int[] address_;

	public int[] address2_;

	public int[] screen_pos_;

	public int[] old_screen_pos_;

	public int[] screenShadow_pos_;

	public int[] old_screenShadow_pos_;

	public bool chargeMiss_;

	public int chargeLoopNum_;

	public Vector<int> chargeSebList_;

	public Character2 friendMonster_;

	public Group group_;

	public int flag_;

	public int state_;

	public int stateCnt_;

	public int stateValue_;

	public int beforeMoveState_;

	public Vector<int[]> routeData_;

	public int routeIndex_;

	public int[] usePlaceNum_;

	public int lastUseTenantUID_;

	public int cntUseTenant_;

	public int cntInTownWalk_;

	public int cntOutWalk_;

	public int haveObj_;

	public int[] useTenant_;

	public int nonGravityCnt_;

	public Character2 rescueChara_;

	public Character2 monsterBoss_;

	public int actType_;

	public int dungeonProgress_;

	public int dungeonProgressPri_;

	public int dungeonProgressRate_;

	public int dungeonChargeNum_;

	public int dungeonState_;

	public int dungeonStateCnt_;

	public int moveStopCnt_;

	public int gender_;

	public int jobDataId_;

	public int weaponDataId_;

	public int weaponIdNext_;

	public int armourIdNext_;

	public int accessoryIdNext_;

	public bool chargeRoll_;

	public int data_nockBackDamage_;

	public bool isRecoverChara_;

	private MAA maa_;

	private MAAGroup maaGroup_;

	public int[] powerBar_;

	public int chargeTime_;

	public int effD_damage_;

	public int effD_hitNum_;

	public int effD_hitCnt_;

	public int effD_motionCnt_;

	public bool effD_miss_;

	public int actNum_;

	public int cancelMoveAreaCnt_;

	public Vector3D monsterChargePos_;

	public int lastChargeFrame_;

	public int damageCnt;

	public bool isInTown_;

	public int monsterActPolicy_;

	public int[] paramI_;

	public float[] paramF_;

	public Vector<int[]> statusEffectList_;

	public Vector<int[]> statusUpList_;

	public Tenant monsterFarm_;

	public Vector<Tenant> goTenantList_;

	private int[] charaImgInfo_;

	public Character2 nearEnemy_;

	public float nearEnemyDis_;

	public bool[] isInMoveArea;

	public int entrance_time_;

	public int goHomeStopCnt_;

	public int goHomeStopCnt2_;

	public int goHomeStopCnt3_;

	public int isInMoveAreaFalseCnt_;

	public const int PARAMI_GAMEFLAG = 0;

	public const int PARAMI_GOTYPE = 1;

	public const int PARAMI_DEPTH = 2;

	public const int PARAMI_ADDDEPTH = 3;

	public const int PARAMI_RIDEMONSTER_CHARGE_SEBF = 4;

	public const int PARAMI_IS_USERTEAM = 5;

	public const int PARAMI_BATTLEGADGET = 6;

	public const int PARAMI_STEP = 7;

	public const int PARAMI_STEPCNT = 8;

	public const int PARAMI_SHIP_PORT_OBJID = 9;

	public const int PARAMI_SHIP_PIER_ADDRESS_X = 10;

	public const int PARAMI_SHIP_PIER_ADDRESS_Y = 11;

	public const int PARAMI_SHIP_ENTRANCE_DIRECT = 12;

	public const int PARAMI_SHIP_ENTRANCE_INDEX = 13;

	public const int PARAMI_RIDE_STATE = 14;

	public const int PARAMI_RIDE_STATECNT = 15;

	public const int PARAMI_RIDE_STEP = 16;

	public const int PARAMI_RIDE_STEPCNT = 17;

	public const int PARAMI_RIDE_PRICHARASTATE = 18;

	public const int PARAMI_MAGICID = 19;

	public const int PARAMI_BATTLEACTION_TYPE = 20;

	public const int PARAMI_STATUSUPEFF_INDEX = 21;

	public const int PARAMI_DUNGEONSEARCH_STATE = 22;

	public const int PARAMI_DUNGEONSEARCH_STATECNT = 23;

	public const int PARAMI_DUNGEONSEARCH_AX = 24;

	public const int PARAMI_DUNGEONSEARCH_AY = 25;

	public const int PARAMI_DUNGEONSEARCH_SEB = 26;

	public const int PARAMI_DUNGEONSEARCH_ANIMEINDEX = 27;

	public const int PARAMI_DUNGEONSEARCH_GAMEFLAG = 28;

	public const int PARAMI_DUNGEONSEARCH_TARGETPROGRESS = 29;

	public const int PARAMI_BUYWEAPON_EFFAY = 30;

	public const int PARAMI_MY_FRIENDMONSTERDATA_OBJID = 31;

	public const int PARAMI_GOTENANT_PONIT = 32;

	public const int PARAMI_SURPORTITEM_DATAID = 33;

	public const int PARAMI_SURPORTITEM_ICONITEMID = 34;

	public const int PARAMI_SURPORTITEM_PARAMID = 35;

	public const int PARAMI_MAX = 36;

	public const int PARAMF_RIDEAY = 0;

	public const int PARAMF_BATTLE_ITEMUSERATE = 1;

	public const int PARAMF_MAX = 2;

	public const int FLG_NOTDISP = 1;

	public const int FLG_ANIME = 2;

	public const int FLG_CHARGE = 4;

	public const int FLG_JOINBATTLE = 8;

	public const int FLG_CAMP = 16;

	public const int FLG_HOSPITAL = 32;

	public const int FLG_MOVESTOP = 64;

	public const int FLG_BATTLEINGROUP = 128;

	public const int FLG_USEINN_RESCUE = 256;

	public const int FLG_GOHOME = 512;

	public const int FLG_GOHOME_NOTRETURN = 1024;

	public const int FLG_AURA = 2048;

	public const int FLG_AURA_MONSTER = 4096;

	public const int FLG_FIRSTCHARA = 8192;

	public const int FLG_BOSS = 16384;

	public const int FLG_NON_MOVEAREA = 32768;

	public int[] directBox_;

	public const int DIRECTBOX_MAX = 4;

	public const int PB_ADDVALUE = 0;

	public const int PB_NOW = 1;

	public const int PB_PRI = 2;

	public const int PB_AFTER = 3;

	public const int PB_FLG = 4;

	public const int PB_CNT = 5;

	public const int PB_END = 6;

	public const int NOCKBACK_TIME = 6;

	public static float GRAVITY;

	public static float NOCKBACK_VY;

	public const int JUMPGLAD_TIME = 14;

	public static float GRAVITY_JUMPGLAD;

	public static float JUMPGLAD_VY;

	public const int JUMPGLAD_TIME_SHORT = 8;

	public static float GRAVITY_JUMPGLAD_SHORT;

	public static float JUMPGLAD_VY_SHORT;

	public const int CANNON_DIS_Y = 120;

	public const int CANNON_TIME = 60;

	public static float CANNON_VY;

	public static float CANNON_GRAVITY;

	public const int DUNGEONOUT_DIS_Y = 40;

	public const int DUNGEONOUT_TIME = 36;

	public static float DUNGEONOUT_GRAVITY;

	public const int USET_AX = 0;

	public const int USET_AY = 1;

	public const int USET_TDATAID = 2;

	public const int USET_TUID = 3;

	public const int USET_MAX = 4;

	public static int MISS_RATE;

	public static int NOCKBACK_HPRATE_HUMAN;

	public static int NOCKBACK_HPRATE_MONSTER;

	public static int DROPITEM_RATE;

	public static readonly int[][] USETENANT_RATE;

	public static readonly int[][] USEOUTTOWN_RATE_SUB;

	public const int SEB_H_WALK = 0;

	public const int SEB_H_STAND = 1;

	public const int SEB_H_WEAPON_WALK = 2;

	public const int SEB_H_WEAPON_STAND = 3;

	public const int SEB_H_HAVE_WALK = 4;

	public const int SEB_H_HAVE_STAND = 5;

	public const int SEB_H_POSE = 6;

	public const int SEB_H_CRY1 = 7;

	public const int SEB_H_CRY2 = 8;

	public const int SEB_H_APPLUSE = 9;

	public const int SEB_H_PASS = 10;

	public const int SEB_H_CHEER = 11;

	public const int SEB_H_JUMPCHEER = 12;

	public const int SEB_H_SHAKEHAND = 13;

	public const int SEB_H_DOWN = 14;

	public const int SEB_H_DAMAGE = 15;

	public const int SEB_H_RIDE_SIT = 16;

	public const int SEB_H_RIDE_STAND = 17;

	public const int SEB_H_PUNCH = 18;

	public const int SEB_H_PUNCH2 = 19;

	public const int SEB_H_SWING00 = 20;

	public const int SEB_H_SWING00_NOTJUMP = 21;

	public const int SEB_H_SWING01 = 22;

	public const int SEB_H_SWING02 = 23;

	public const int SEB_H_BOW = 24;

	public const int SEB_H_GUN = 25;

	public const int SEB_H_GUARD = 26;

	public const int SEB_H_STONE = 27;

	public const int SEB_H_MAGIC = 28;

	public const int SEB_H_RIDE_CHARGE_SIT = 29;

	public const int SEB_H_RIDE_CHARGE_STAND = 30;

	public const int SEB_H_RIDE_CHARGE2 = 31;

	public const int SEB_H_ROTATTESLASH = 32;

	public const int SEB_H_RELAX = 33;

	public const int SEB_H_END = 32;

	public const int SEB_M_WALK = 0;

	public const int SEB_M_STAND = 1;

	public const int SEB_M_CHARGE = 2;

	public const int SEB_M_CHARGE2 = 3;

	public const int SEB_M_DAMAGE = 4;

	public const int SEB_M_RIDE = 5;

	public const int SEB_M_DOWN = 6;

	public const int SEB_M_DIE = 7;

	public const int SEB_M_END = 8;

	public static int[] MONSTERSEB_TO_RESOURCEID;

	public static readonly string[] SEB_NAME_MONSTER;

	public static int SEB_H_WALK_ASPEED;

	public static readonly int[] SEB_H_WALK_MONSTER_SPEED;

	public static readonly int[] SEB_H_CHARGE_MONSTER_SPEED;

	public static readonly int[] MONSTER_CHARGE_ANIME;

	public static readonly int[] MONSTER_CHARGE_ANIME2;

	public static readonly int[] MONSTER_DIE_ANIME;

	public static int[][][] body_off_slash;

	public const int DRAW_OX = 0;

	public const int DRAW_OY = 1;

	public const int DRAW_SEB = 2;

	public const int DRAW_DIRECT = 3;

	public const int DRAW_ANIMEINDEX = 4;

	public const int DRAW_GAMEFLAG = 5;

	public const int DRAW_IMG_BODY = 6;

	public const int DRAW_IMG_HAND = 7;

	public const int DRAW_IMG_HAT = 8;

	public const int DRAW_IMG_HEAD = 9;

	public const int DRAW_WEAPONDATAID = 10;

	public const int DRAW_UPDATECNT = 11;

	public const int DRAW_WEAPON_AY = 12;

	public const int DRAW_END = 13;

	public int[] draw_param;

	public const int LAYER_HEAD_FRONT = 0;

	public const int LAYER_HEAD_BACK = 1;

	public const int IMG_W = 14;

	public const int IMG_H = 20;

	public int[] camera_pos;

	public const int SCR_MOVE_GOALPOS = 0;

	public const int SCR_MOVE_ADDRESS = 1;

	public const int SCR_WAIT = 2;

	public const int SCR_WAIT_SEBSTOP = 3;

	public const int SCR_CHANGE_STATE = 4;

	public const int SCR_CHANGE_STATE2 = 5;

	public const int SCR_CHANGE_SEB = 6;

	public const int SCR_CHANGE_DIRECT = 7;

	public const int SCR_FLAG = 8;

	public const int SCR_FLAG_ON = 9;

	public const int SCR_FLAG_OFF = 10;

	public const int SCR_GOTENANT = 11;

	public const int SCR_GOOUTTOWN = 12;

	public const int SCR_FOLLOW = 13;

	public const int SCR_LIFT = 14;

	public const int SCR_OUTWALK = 15;

	public const int SCR_OUTWALK_TOPLACE = 16;

	public const int SCR_OUTWALK_MONSTER = 17;

	public const int SCR_MONSTER_BOSSAROUND = 18;

	public const int SCR_HUMAN_CHARGE = 19;

	public const int SCR_HUMAN_MAGIC = 20;

	public const int SCR_HUMAN_RECOVER = 21;

	public const int SCR_HUMAN_ITEM = 22;

	public const int SCR_MONSTER_CHARGE = 23;

	public const int SCR_CAHRAFUKIDASHI = 24;

	public const int SCR_CAHRA_EFTUSE = 25;

	public const int SCR_GETRANKUPPOINT = 26;

	public const int SCR_TENANTORDER = 27;

	public const int SCR_TENANTUSE = 28;

	public const int SCR_SETPOSY = 29;

	public const int SCR_SETPARABOLADATA = 30;

	public const int SCR_FINISHTENANTUSE = 31;

	public const int SCR_EFFECT_RECOVER = 32;

	public const int SCR_RETURN_TOWN = 33;

	public const int SCR_EFFECT_CHANGEWEAPON = 34;

	public const int SCR_CHANGE_WEAPON = 35;

	public const int SCR_EFFECT_CHANGEARMOUR = 36;

	public const int SCR_CHANGE_ARMOUR = 37;

	public const int SCR_GETNICOVALUE = 38;

	public const int SCR_JUMPGLADVY = 39;

	public const int SCR_ITEMOPEN = 40;

	public const int SCR_JUMPCHARGE = 41;

	public const int SCR_MONSTERFARM_MOVE = 42;

	public const int SCR_MONSTER_INTOWN_MOVE = 43;

	public const int SCR_WAITPLACE_TALKPREPARE_OK = 44;

	public const int SCR_WAITPLACE_TALKPREPARE_WAIT = 45;

	public const int SCR_MODIFYPOS = 46;

	public const int SCR_GOHOME = 47;

	public static string[] SCR_NAME;

	public int insertScriptIndex_;

	public const int ACTID_FREERUN = 0;

	public const int ACTID_RECEIVEBALL = 1;

	public const int ACTID_CHARGE = 2;

	public const int ACTID_DRIBBLE = 3;

	public const int ACTID_GK = 4;

	public const int ACTID_STOP = 5;

	public const int ACTID_SEB = 6;

	public const int ACTID_KICKOFF_PASS = 7;

	public const int ACTID_THROWIN_PASS = 8;

	public const int ACTID_GOALKICK = 9;

	public const int ACTID_CONNERKICK = 10;

	public const int ACTID_GOAL_SCORER = 11;

	public const int ACTID_GOAL_SCORER_SUB = 12;

	public const int ACTID_GOAL_ENEMY = 13;

	public const int OBJTYPE_HUMAN = 0;

	public const int OBJTYPE_FRIENDMONSTER = 1;

	public const int OBJTYPE_MONSTER = 2;

	public const int OBJTYPE_GUEST = 3;

	public const int OBJTYPE_VEHICLE = 4;

	public const int STATE_GOTENANT = 0;

	public const int STATE_OUTWALK = 1;

	public const int STATE_TENANT_ORDER = 2;

	public const int STATE_TENANT_USE = 3;

	public const int STATE_BATTLE = 4;

	public const int STATE_BATTLE_PREPARE = 5;

	public const int STATE_HUMAN_DOWN = 6;

	public const int STATE_HUMAN_WIN = 7;

	public const int STATE_HUMAN_GOITEM = 8;

	public const int STATE_HUMAN_GETITEM = 9;

	public const int STATE_HUMAN_GORESCUE = 10;

	public const int STATE_NOCKBACK = 11;

	public const int STATE_RESCUED = 12;

	public const int STATE_DUNGEONOUT = 13;

	public const int STATE_PARABOLA_AUTOMOVE = 14;

	public const int STATE_MONSTER_APPEAR = 15;

	public const int STATE_MONSTER_DIE = 16;

	public const int STATE_MONSTER_ACT = 17;

	public const int STATE_GOHOME = 18;

	public const int STATE_RIDE_MONSTER = 19;

	public const int STATE_RIDE_MOVEAIR = 20;

	public static readonly string[] STATE_NAME;

	public const int ACTINFO_WEAPON = 0;

	public const int ACTINFO_MAGIC = 1;

	public const int ACTINFO_STOP0 = 2;

	public const int ACTINFO_STOP = 3;

	public const int ACTINFO_STOP_MAANOTHING = 4;

	public const int ACTINFO_STOP_EVAALL0 = 5;

	public const int ACTINFO_MOVE = 6;

	public const int ACTINFO_MOVE_CANCEL_BATTLE = 7;

	public const int ACTINFO_MOVE_CANCEL_NOCKBACK = 8;

	public int actInfo_;

	public static readonly string[] ACTINFO_NAME;

	public static readonly int[] ACTINFO_COLOR;

	public const int MACTPOLICY_M_C = 0;

	public const int MACTPOLICY_MN_C = 1;

	public const int MACTPOLICY_MN_CN = 2;

	public static readonly int[] MAP_RATE;

	public static readonly int[] MAP_RATE_BOSS;

	public Vector3D old_pos;

	public float temp_dis;

	public bool dungeonFrontChara;

	public bool dungeonFrontChara_old;

	public bool dungeonFrontChara_caughtUpFukidashi_;

	public int[] effect_pos;

	public static int[] ENEMY_SIZE_NUM;

	public static Vector3D temp_gpos;

	public static int[] temp_spos;

	public static int[] temp_cpos;

	public const int DOWN_TIME = 900;

	public const int MONSTE_APPEAR_JUMPTIME = 12;

	public const int MONSTE_APPEAR_JUMPTIME_WAIT = 6;

	public const float BATTLESTART_DIS = 300f;

	public static float MOVE_SPEED;

	public const int HAVEOBJ_DOWNCHARA = -2;

	public const int HAVEOBJ_NONE = -1;

	public const int HAVEOBJ_TREASUREBOX = 0;

	public const int DAMAGE_TIME = 7;

	public const int CAMP_TIME = 150;

	public static readonly int[][] OFF_EFPINCE;

	public const int GENDER_MAN = 0;

	public const int GENDER_WOMAN = 1;

	public static float[] MONSTER_CHARGE_MOTION_PY1;

	public static float[] MONSTER_CHARGE_MOTION_PY2;

	public const int UTND_A = 0;

	public const int UTND_B = 1;

	public const int UTND_NUMDAY = 2;

	public const int UTND_STAY = 3;

	public static Vector3D[] HIT_POS;

	public static bool isEntrance;

	public static bool isGohome;

	public const int CM_FORMSTATE_BATTLE = 0;

	public const int CM_FORMSTATE_HDOWN = 1;

	public const int CM_FORMSTATE_NOCKBACK = 2;

	public const int CM_FORMSTATE_HWIN = 3;

	public const int CM_FORMSTATE_HGOITEM = 4;

	public const int CM_FORMSTATE_HGORESCUE = 5;

	public const int CM_FORMSTATE_B_PRIPARE1 = 6;

	public const int CM_FORMSTATE_B_PRIPARE2 = 7;

	public const int CM_FORMSTATE_B_PRIPARE3 = 8;

	public const int CM_FORMSTATE_B_PRIPARE4 = 9;

	public const int CM_FORMSTATE_MOVECANCEL = 10;

	public const int CM_FORMSTATE_ITEMRECOVER = 11;

	public static readonly string[] CM_FORMSTATE_STR;

	public int deserializeFinal_friendMonsterId_;

	public int deserializeFinal_groupId_;

	public int deserializeFinal_rescueCharaId_;

	public int deserializeFinal_monsterBossId_;

	public int deserializeFinal_maaId_;

	public int deserializeFinal_monsterFarmId_;

	public Vector<int> deserializeFinal_goTenantIdList_;

	public const int MOVEDIRECTDATA_MAX = 15;

	public int[] moveDirectBox;

	private int[] direct_dis_free;

	private static int[] JUMPCHARGE_ANIME;

	private const int JUMPCHARGE_DIS = 35;

	public static int E_LINE;

	public int notBattleStartReason;

	public static readonly string[] NOBATTLESTARTREASON_STR;

	public const int BATTLE_START_LEN = 5;

	public const int GOTYPE_FREE = 0;

	public const int GOTYPE_SELECTDUNGEON = 1;

	public const int GOTYPE_MONSTER_APPEAR = 2;

	public const int GOTYPE_ITEM_COLLECT = 3;

	public const int GOTYPE_INN = 4;

	public const int GOTYPE_GOHOME = 5;

	public const int GOTYPE_GOHOME_AIR = 6;

	public const int GOTYPE_FREE_OUT = 7;

	public const int GOTYPE_FREE_INTOWN = 8;

	public const int GOTYPE_MONSTER_GOTOWN = 9;

	public const int GOTYPE_CANNON = 10;

	public const int GOTYPE_SEA = 11;

	public const int GOTYPE_SEA_GOHOME = 12;

	public const int GOTYPE_TOWNGATE = 13;

	public const int GOTYPE_VEHICLEPLACE = 14;

	public const int GOTYPE_VEHICLEPLACE_AIR = 15;

	public static string[] GOTYPE_NAME;

	private static Vector<Tenant> nextTenantList;

	private static Vector<Tenant> nextTenantList2;

	private static int[] movablePlaceNum;

	public const int USE_TENANT = 0;

	public const int USE_OUTTOWN = 1;

	public const int USE_INN = 2;

	public const int USE_FORT = 3;

	public const int USE_GIMIC = 4;

	public const int USE_RETURN = 5;

	public const int USE_MAX = 6;

	private static readonly int[][] USE_PLACEPOINT;

	private static Vector<Mapchip> work_mapchipList;

	private static Vector<int[]> goPlaceInfoList;

	private static int[] temp_goalAddress;

	private static int[] HUMANITEM_ANIME;

	private static int[][] HUMANITEM_SEBDATA;

	public static Vector3D charge_gpos;

	public static int[] charge_spos;

	private static Vector vec_nearEnemy;

	private static Vector vec_nearHaveObj;

	private static Vector vec_nearMAA;

	private static int[] WEAONOFFSET_PUNCH;

	private const float DAMAGE_RATE_MIN = 0.6f;

	private const float DAMAGE_RATE_MAX = 1.3f;

	private const int DAMAGE_RATEMULT_MIN = 30;

	private const int DAMAGE_RATEMULT_MAX = 120;

	private static readonly int[] D_RATE_M;

	private static readonly float[][] M_DAMAGE;

	private static int[][] MAGICID_SELECTDATA;

	private static int[] work_selectAry;

	private const int E_HP = 0;

	private const int E_TIMEAFTERCHARGE = 1;

	private const int E_POSITIONNING = 2;

	private const int E_DIS_NEAR = 3;

	private const int E_DIS_FAR = 4;

	private const int E_WEAPON = 5;

	private const int E_MAGIC = 6;

	private const int E_RECOVER = 7;

	private const int E_MAX = 8;

	private static int[][] E_DACT;

	private static int[] E_DACT_EVA;

	private static int E_EVA_INDEX;

	private static int E_EVA_MAX;

	public static readonly string[] E_NAME;

	private static int ESUB_POSSUM;

	private static int ESUB_DIS;

	private static int ESUB_MAX;

	private static int[][] E_DAACT_SUB;

	public static readonly float[][] ACT_WEIGHTS;

	public static float[] ACT_WEIGHTS_SUM;

	private const float AMM1 = 1f;

	private const float AMM2 = 0.8f;

	private const float AMM3 = 0.7f;

	public static readonly float[] ACT_MULTI_MOVE;

	public static readonly float[][] ACT_WEIGHTS2;

	public static readonly int[][][] ACT_RATE2;

	public const int ACTTYPE_ACCESS = 0;

	public const int ACTTYPE_MAGIC = 1;

	public const int ACTTYPE_WEAPON = 2;

	public const int ACTTYPE_ITEM = 3;

	public static readonly int[][] ACT_TYPE;

	private static Vector<Character2> work_recoverCharaList;

	public const int WEAPOINANIME_WALK = 0;

	public const int WEAPOINANIME_SLASH = 1;

	public const int WEAPOINANIME_BOW = 2;

	public const int WEAPOINANIME_SPEAR = 3;

	public const int WEAPOINANIME_MAGIC = 4;

	private static int[] cma_address2;

	private static int CH_LINE;

	private static readonly string[] CH_LINE_STR;

	private const float NOCKBACK_SPEED = 20f;

	private const float GROUND_FRICTION = 0.6f;

	public const int ACTAFTERARRIVE_PARAM_NORMAL = 0;

	public const int ACTAFTERARRIVE_PARAM_HDOWN = 1;

	public const int ACTAFTERARRIVE_PARAM_RESCUE = 2;

	private static int[] WORK_USETENANT_ARY;

	private Vector walkAreaList;

	private Vector3D walkAreaPos;

	public const int WALKMODE_NORMAL = 0;

	public const int WALKMODE_ENEMYAREA = 1;

	private static Vector<MonsterData> work_appearMonsterDataList;

	private static int[] df_cpos;

	public const int EFF_DAMAGE = 0;

	public const int EFF_DAMAGE2 = 1;

	public const int EFF_DAMAGE3 = 2;

	public const int EFF_GETMONEY = 3;

	public const int EFF_MAGICSTART = 4;

	public const int EFF_EXPLOSION = 5;

	public const int EFF_RECOVER1 = 6;

	public const int EFF_RECOVER2 = 7;

	public const int EFF_CHARGE = 8;

	public const int EFF_CHARAFUKIDASHI = 9;

	public const int EFF_CHARA_EFTUSE = 10;

	public const int EFF_LVUP = 11;

	public const int EFF_CHANGEWEAPON = 12;

	public const int EFF_MAGIC = 13;

	public const int EFF_SATSMOKE02 = 14;

	public const int EFF_SATSMOKE03 = 15;

	public const int EFF_MISS = 16;

	public const int EFF_GET_WEAPON = 17;

	public const int EFF_GET_ARMOUR = 18;

	public const int EFF_GET_ACCESSORY = 19;

	public const int EFF_CHARGEWIND = 20;

	public const int EFF_TRA_GETEXP = 21;

	public const int EFF_NICONICO = 22;

	public const int EFF_PUTUP = 23;

	public const int EFF_EQUIPPARAM_UP = 24;

	public const int EFF_BASEPARAM_UP = 25;

	public const int EFF_STATUS_UP = 26;

	public const int EFF_MONSTER_SATISFY = 27;

	public const int EFF_MAX = 28;

	public static readonly string[] EFF_NAME;

	public Vector effect_;

	public Vector effectMagicAddList_;

	public static int[][][] EFPOS_DATA;

	public static readonly int[] EFF_DAMAGE_DIS_Y;

	public static readonly int[] EFF_DAMAGE_TIME;

	public static readonly int[] EFF_DAMAGE2_DIS_Y;

	public static readonly int[] EFF_DAMAGE2_TIME;

	public static readonly int[] EFF_GETMONEY_DIS_Y;

	public static readonly int[] EFF_GETMONEY_TIME;

	public static int[][] EFF_MAGICSTART_DATA;

	public static readonly int[] EFF_EXPLOSION_TIME;

	public static readonly int[] EFF_RECOVER1_TIME;

	public static readonly int[] EFF_RECOVER2_TIME;

	public static readonly int[][] EFF_RECOVER1_POS;

	public static readonly int[][] EFF_RECOVER2_POS;

	public static readonly int[] EFF_RECOVER2_SEBF;

	public static readonly int[] EFF_SATSMOKE_TIME;

	public static readonly int[] EFF_SATSMOKE_SEBF;

	public static readonly int[] EFF_SATSMOKEDEST_TIME;

	public const int EFF_FUKIDASHI_TIME = 30;

	public const int EFF_CHARGE_TIME = 5;

	public const int EFF_LVUP_TIME = 48;

	public static readonly int[] EFF_CHANGEWEAPON_DIS_Y;

	public static readonly int[] EFF_CHANGEWEAPON_TIME;

	public static readonly int[] EFF_SATSMOKE01_TIME;

	public static readonly int[] EFF_SATSMOKE02_TIME;

	public static readonly int[] EFF_SATSMOKE03_TIME;

	public static readonly int[] EFF_SATSMOKE01_DIS_Y;

	public static readonly int[] EFF_SATSMOKE02_DIS_Y;

	public static readonly int[] EFF_SATSMOKE03_DIS_Y;

	public static readonly int[] EFF_MISS_TIME;

	public static readonly int[] EFF_MISS_DIS_Y;

	public static readonly int[][] EFF_CHANGEWEAPON_OFF;

	public static readonly int[] EFF_GETARMOUR_DIS_Y;

	public static readonly int[] EFF_GETARMOUR_TIME;

	public static readonly int[] EFF_CHARGEWIND_TIME;

	public static readonly int[] EFF_EXPUP_DY;

	public static readonly int[] EFF_NICONICO_DY;

	public static readonly int[] EFF_NICONICO_TIME;

	public static readonly int[] EFF_PUTUP_TIME;

	public static readonly int[] EFF_PUTUP_DY;

	public const int EFF_CHARA_EFTUSE_DY = -20;

	public const int EFF_CHARA_EFTUSE_TIIME = 40;

	public static readonly int[] EFF_STATUSUP_TIME;

	public const int MAGICID_START = 0;

	public const int MAGICID_EXPLOSION = 1;

	public const int MAGICID_RECOVER1 = 2;

	public const int MAGICID_RECOVER2 = 3;

	public const int MAGICID_RECOVER3 = 4;

	public const int MAGICID_FIRE1 = 5;

	public const int MAGICID_FIRE2 = 6;

	public const int MAGICID_FIRE3 = 7;

	public const int MAGICID_ICE1 = 8;

	public const int MAGICID_ICE2 = 9;

	public const int MAGICID_ICE3 = 10;

	public const int MAGICID_LIGHTING1 = 11;

	public const int MAGICID_LIGHTING2 = 12;

	public const int MAGICID_LIGHTING3 = 13;

	public const int MAGICID_DARK1 = 14;

	public const int MAGICID_DARK2 = 15;

	public const int MAGICID_DARK3 = 16;

	public const int MAGIC_ATTRIBUTE_FIRE = 0;

	public const int MAGIC_ATTRIBUTE_ICE = 1;

	public const int MAGIC_ATTRIBUTE_LIGHTING = 2;

	public const int MAGIC_ATTRIBUTE_DARK = 3;

	public const int MAGIC_ATTRIBUTE_RECOVER = 4;

	public static readonly int[][] EF_MAGIC_RESOURCE_DATA;

	public static readonly string[] EF_MAGIC_NAME;

	public const int HM_STOP = 0;

	public const int HM_MOVE = 1;

	public const int EFMD_X = 0;

	public const int EFMD_Y = 1;

	public const int EFMD_FRAME = 2;

	public const int EFMD_HMOVE = 3;

	public const int EFMD_TIME = 4;

	public static readonly int[][][] EF_MAGIC_DATA;

	private static int[][] EFF_MONSTER_SATISFY_DATA;

	private int[] ef_cpos;

	public const int CF_ID_YARARE = 0;

	public const int CF_ID_CHARGE = 1;

	public const int CF_ID_DOWN = 2;

	public const int CF_ID_DOWING = 3;

	public const int CF_ID_DOWN_RETURN = 4;

	public const int CF_ID_BATTLE_WIN = 5;

	public const int CF_ID_BATTLESTART_A = 6;

	public const int CF_ID_BATTLESTART_B = 7;

	public const int CF_ID_SEARCH = 8;

	public const int CF_ID_TENANT_USE = 9;

	public const int CF_ID_RESCUE_INN_USE = 10;

	public const int CF_ID_TOWN_GOOUT = 11;

	public const int CF_ID_TOWN_RETURN = 12;

	public const int CF_ID_GET_RESCUE = 13;

	public const int CF_ID_RESCUE = 14;

	public const int CF_ID_NOTRETURN = 15;

	public const int CF_ID_DUNGEONSEARCH_ENTER = 16;

	public const int CF_ID_DUNGEONSEARCH_CAUGHTUP = 17;

	public const int CF_ID_DUNGEONSEARCH_GETTRESURE = 18;

	public const int CF_ID_DUNGEONSEARCH_BEATMONSTER = 19;

	public const int CF_ID_DUNGEONSEARCH_GOAL = 20;

	public const int CF_ID_WAITPLACE1 = 21;

	public const int CF_ID_WAITPLACE2 = 22;

	public const int CF_ID_WAITPLACE_NONE = 23;

	public const int CF_TIME_NORMAL = 30;

	private static Balloon tmpBalloon_;

	private static Balloon tmpBalloon_eff_;

	private static Vector3D adjustPos;

	public static readonly int[] PB_ANIME_TIME_DAMAGE;

	public static readonly int[] PB_ANIME_TIME_RECOVER;

	public const int POWERBAR_W = 20;

	public const int POWERBAR_W_INN = 28;

	public const int POWERBAR_H = 4;

	private static int[] nineBlock_eva;

	private static int[] nineBlock_posEva;

	private static int[] nineBlock_disEva;

	private static float[] nineBlock_dis;

	private static Vector3D nineBlock_tempPos;

	private static float w_dis;

	private static float w_position;

	private static bool[] work_moveAble;

	private const int EFFDAMAGE_DRAWTIME = 16;

	private const int EFFDAMAGE_MOTIONTIME = 10;

	private static Vector appearAreaList;

	public const int CHARA_IMGINFO_BODY = 0;

	public const int CHARA_IMGINFO_HAND = 1;

	public const int CHARA_IMGINFO_HAT = 2;

	public const int CHARA_IMGINFO_HEAD = 3;

	public const int CHARA_IMGINFO_WEAPONDATAID = 4;

	public const int CHARA_IMGINFO_MAX = 5;

	private static Vector<int>[] imgListAry_;

	private static int[] randomImgInfo;

	public const int GAMEFLAG_FACE_NORMAL = 1;

	public const int GAMEFLAG_FACE_TALK = 2;

	public const int GAMEFLAG_FACE_SMILE = 4;

	public const int GAMEFLAG_FACE_SLEEP = 8;

	public const int GAMEFLAG_FACE_SLEEPMOUTH = 16;

	public const int GAMEFLAG_FACE_SURPRISE = 32;

	public const int GAMEFLAG_STONE = 64;

	public const int GAMEFLAG_OBJ_DELETE = 128;

	public const int GAMEFLAG_MONSTER_RIDE = 256;

	public const int GAMEFLAG_NOTDRAW_WEAPON = 512;

	public const int GAMEFLAG_NOTCHANGE_DIRECT = 1024;

	public const int GAMEFLAG_JUDGE_CHARA = 2048;

	public const int GAMEFLAG_GROUP_GOOUTTOWN = 4096;

	public const int GAMEFLAG_RESCURE_FUKIDASHI = 8192;

	public const int GAMEFLAG_DUNGEON_CAUGHTUPFUKIDASHI = 16384;

	private static int body_ox;

	private static int body_oy;

	private static int body_seb;

	private static int body_direct;

	private static int body_animeIndex;

	private static int setDrawParam_gameFlag;

	private static int[] camera_pos_shadow;

	private static int[] camera_pos_shadow_depth;

	private static Vector3D work_drawPos;

	private static int[] work_drawOrder;

	private static Matrix matrix_draw;

	private static Vector3D out_pos;

	private static Vector3D purpose_pos;

	public const float FOLLOW_DIS = 36.399998f;

	public const float FOLLOW_SPEED_MULTI = 1.5f;

	private static Vector3D CH_BALLSUBPOS;

	private static int[] CH_BALL_DIRECT;

	public const int MONSTERRIDE_WEAPON_SEBF_NORMAL = 1;

	public const int MONSTERRIDE_WEAPON_SEBF_PRIPARE = 2;

	public const int MONSTERRIDE_WEAPON_SEBF_CHARGE = 3;

	public const int RIDEMONSTER_STATE_GETOFF = 0;

	public const int RIDEMONSTER_STATE_GETOFF_ON = 1;

	public const int RIDEMONSTER_STATE_GETON = 2;

	public const int RIDEMONSTER_STATE_GETON_OFF = 3;

	private static int[] work_addressParcent;

	public float rideMonsterJumpA;

	public float rideMonsterJumpHeight;

	public const int RIDEMONSTER_JUMPTIME = 10;

	private float[] AIRMOVE_HEIGHT;

	private float AIRMOVE_VY;

	public const int BATTLEGADGET_NONE = 0;

	public const int BATTLEGADGET_BAG = 1;

	public const int BATTLEGADGET_FRYPAN = 2;

	public static int[][][][] BATTLEGADGET_POSDATA;

	private static Vector<Character2> work_battleEnemyList;

	public static int[][] PARAMUP_EFFDATA;

	public const int PARAMUP_INDEX_TIME = 0;

	private const int PARAMUP_INDEX_BACK_SEBF = 1;

	private const int PARAMUP_INDEX_BACK_AY = 2;

	private const int PARAMUP_INDEX_UP_SEBF = 3;

	private const int PARAMUP_INDEX_DRAWINFO = 4;

	private float[] BALLOON_MOVE_HEIGHT;

	private float BALLOON_MOVE_VY;

	private float[] AIRSHIP_MOVE_HEIGHT;

	public const int STATUSEFFECTID_00_FIRE = 0;

	public const int STATUSEFFECTID_01_ICE = 1;

	public const int STATUSEFFECTID_02_LIGHTING = 2;

	public const int STATUSEFFECTID_03_POISON = 3;

	public const int STATUSEFFECTID_04_CONFUSION = 4;

	public const int STATUSEFFECTID_05_SLEEP = 5;

	public const int STATUSEFFECTID_06_DARKNESS = 6;

	public const int STATUSEFFECTID_MAX = 7;

	public static string[] STATUSEFFECT_NAME;

	public static int[][] STATUSEFFECT_GRAPHICS;

	public const int SATUSEFFECTINDEX_00_ID = 0;

	public const int SATUSEFFECTINDEX_01_CNT = 1;

	public const int SATUSEFFECTINDEX_02_STATE = 2;

	public const int SATUSEFFECTINDEX_MAX = 3;

	public static int[] STATUSEFFECT_IMGID;

	private static int[] STATUSEFFECT_ICE_ANIME;

	private const int BATTLESELECT_TYPE_WEAPON = 0;

	private const int BATTLESELECT_TYPE_MAGIC = 1;

	private const int BATTLESELECT_TYPE_RECOVER = 2;

	private const int BATTLESELECT_TYPE_SUPPORTITEM = 3;

	private Vector<int[]> battle_selectList_;

	private const int BATTLESELECT_INDEX_TYPE = 0;

	private const int BATTLESELECT_INDEX_ID = 1;

	private const int BATTLESELECT_INDEX_EVA = 2;

	private const int BATTLESELECT_INDEX_MAX = 3;

	public static readonly int[][] BATTLESELECT_RATE_DATA;

	private const int STATUSUP_INDEX_TYPE = 0;

	private const int STATUSUP_INDEX_ID = 1;

	private const int STATUSUP_INDEX_REMAINCNT = 2;

	private const int STATUSUP_INDEX_CNT = 3;

	private const int STATUSUP_INDEX_MAX = 4;

	private const int STATUSUP_REMAIN_INITVALUE = 6;

	public const int STATUSUP_TYPE_EQUIPPARAM = 0;

	public const int STATUSUP_TYPE_BASEPARAM = 1;

	private static int STATUSUPEFF_JUMPHEIGHT;

	private static int STATUSUPEFF_JUMPTIME;

	private static int[] STATUSUPEFF_ANIME;

	private static Vector<Mapchip> work_modifyPosMapchipList;

	private static Vector3D work_modifyPos_pos1;

	private static Vector3D work_modifyPos_pos2;

	private bool chInMoveAreaFlag_;

	private static Vector<Tenant> monsterFarmList;

	private static int[] WORK_GOTENANT_ADDPOINT;

	public const int SKILL_MONSTER_POISON = 0;

	public const int SKILL_MONSTER_CONFUSE = 1;

	public const int SKILL_MONSTER_SLEEP = 2;

	public const int SKILL_MONSTER_DARKNESS = 3;

	public const int SKILL_MONSTER_FIRE = 4;

	public const int SKILL_MONSTER_ICE = 5;

	public const int SKILL_MONSTER_LIGHTING = 6;

	public static int[] SKILL_ID_TO_ICONSEBF;

	public static string[] SKILL_MONSTER_NAME;

	public const int VEHICLEID_SHIP = 0;

	public const int VEHICLEID_HORSE = 1;

	public const int VEHICLEID_BALLOON = 2;

	public const int VEHICLEID_AIRSHIP = 3;

	public static int[] VEHICLEID_APPEAR_LIST;

	public static int[][] VEHICLE_GUESTNUM;

	public const int VECHICLE_SHIP_STEP_00_MOVE_PIER = 0;

	public const int VECHICLE_SHIP_STEP_01_MOVE_PIER2 = 1;

	public const int VECHICLE_SHIP_STEP_02_WAIT = 2;

	public const int VECHICLE_SHIP_STEP_03_MOVE_END = 3;

	public const int VECHICLE_CARRIAGE_STEP_00_MOVE_TOWNGATE = 0;

	public const int VECHICLE_CARRIAGE_STEP_01_MOVE_TOWNGATE2 = 1;

	public const int VECHICLE_CARRIAGE_STEP_02_WAIT = 2;

	public const int VECHICLE_CARRIAGE_STEP_03_MOVE_END = 3;

	public const int VECHICLE_BALLOON_STEP_00_MOVE_TOWNGATE = 0;

	public const int VECHICLE_BALLOON_STEP_01_DOWN = 1;

	public const int VECHICLE_BALLOON_STEP_02_WAIT = 2;

	public const int VECHICLE_BALLOON_STEP_03_UP = 3;

	public const int VECHICLE_BALLOON_STEP_04_MOVE_END = 4;

	public int work_vehicleGoalCnt;

	private static int[][] HORSESHADOW_OFFPOS;

	private static int[][] VEHICLE_DRAWDATA;

	private static Vector3D work_stopShipPos;

	private static Vector3D work_stopShipPos2;

	private static Vector<Tenant> work_portList;

	private static Balloon balloon_ => null;

	private static Balloon balloon_eff_ => null;

	public string Get_sebName()
	{
		return null;
	}

	public string Get_stateName()
	{
		return null;
	}

	public void Init()
	{
	}

	public static void Setting()
	{
	}

	public void Init_param(int objType, int objId, int charaDataId, MonsterData monsterData = null)
	{
	}

	public void Clear()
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

	public void SetMoveDirectBox(int direct8)
	{
	}

	public bool ChMoveDirect(int ch_direct, int act_id)
	{
		return false;
	}

	public void Move(Vector3D go_pos, int act_id, int speed_eva, bool isTrainingMove)
	{
	}

	public bool Script()
	{
		return false;
	}

	public int[] GetFirstScript()
	{
		return null;
	}

	public void ClearScript()
	{
	}

	public void Add_commandMoveGoalPos(int goalPos_x, int goalPos_z, int eva_speed = 500)
	{
	}

	private bool Proc_commandMoveGoalPos(int[] script)
	{
		return false;
	}

	public void Add_commandMoveAddress(int addressX, int addressY, int eva_speed = 500)
	{
	}

	private bool Proc_commandMoveAddress(int[] script)
	{
		return false;
	}

	public void Add_commandWait(int wait, bool flg_disp = true)
	{
	}

	private bool Proc_commandWait(int[] script)
	{
		return false;
	}

	public void Add_commandWaitStop(int wait)
	{
	}

	public void Add_commandWaitSebStop(int wait, int seb, int animeIndex)
	{
	}

	private bool Proc_commandWaitSebStop(int[] script)
	{
		return false;
	}

	public void Add_commandChangeState(int state)
	{
	}

	private bool Proc_commandChangeState(int[] script)
	{
		return false;
	}

	public void Add_commandChangeState2(int state)
	{
	}

	private bool Proc_commandChangeState2(int[] script)
	{
		return false;
	}

	public void Add_commandChangeSeb(int seb)
	{
	}

	private bool Proc_commandChangeSeb(int[] script)
	{
		return false;
	}

	public void Add_commandChangeDirect(int direct)
	{
	}

	private bool Proc_commandChangeDirect(int[] script)
	{
		return false;
	}

	public void Add_commandFlag(int flag)
	{
	}

	private bool Proc_commandFlag(int[] script)
	{
		return false;
	}

	public void Add_commandFlagOn(int bits)
	{
	}

	private bool Proc_commandFlagOn(int[] script)
	{
		return false;
	}

	public void Add_commandFlagOff(int bits)
	{
	}

	private bool Proc_commandFlagOff(int[] script)
	{
		return false;
	}

	public void Add_commandGoTenant(int goType)
	{
	}

	private bool Proc_commandGoTenant(int[] script)
	{
		return false;
	}

	public void Add_commandGoOutTown()
	{
	}

	private bool Proc_commandGoOutTown(int[] script)
	{
		return false;
	}

	public void Add_commandFollow()
	{
	}

	private bool Proc_commandFollow(int[] script)
	{
		return false;
	}

	public void Add_commandLift()
	{
	}

	private bool Proc_commandLift(int[] script)
	{
		return false;
	}

	public void Add_commandOutWalk(int walkMode)
	{
	}

	private bool Proc_commandOutWalk(int[] script)
	{
		return false;
	}

	public void Add_commandOutWalk_toPlace()
	{
	}

	private bool Proc_commandOutWalk_toPlace(int[] script)
	{
		return false;
	}

	public void Add_commandOutWalkMonster()
	{
	}

	private bool Proc_commandOutWalkMonster(int[] script)
	{
		return false;
	}

	public void Add_commandMonsterBossAround()
	{
	}

	private bool Proc_commandMonsterBossAround(int[] script)
	{
		return false;
	}

	public void Add_commandHumanCharge()
	{
	}

	private bool Proc_commandHumanCharge(int[] script)
	{
		return false;
	}

	public void Add_commandMonsterCharge()
	{
	}

	private bool Proc_commandMonsterCharge(int[] script)
	{
		return false;
	}

	public void Add_commandHumanMagic()
	{
	}

	private bool Proc_commandHumanMagic(int[] script)
	{
		return false;
	}

	public void Add_commandHumanRecover()
	{
	}

	private bool Proc_commandHumanRecover(int[] script)
	{
		return false;
	}

	public void Add_commandHumanItem()
	{
	}

	private bool Proc_commandHumanItem(int[] script)
	{
		return false;
	}

	public void Add_commandCharaFukidashi(int charaFukidashiId, int wait = 0)
	{
	}

	private bool Proc_commandCharaFukidashi(int[] script)
	{
		return false;
	}

	public void Add_commandEfTenantUse(int wait, int efTenantUseType, int efTenantUseValue)
	{
	}

	private bool Proc_commandEfTenantUse(int[] script)
	{
		return false;
	}

	public void Add_commandGetRankUpPoint(int rankUpActId)
	{
	}

	private bool Proc_commandGetRankUpPoint(int[] script)
	{
		return false;
	}

	public void Add_commandTenantOrder()
	{
	}

	private bool Proc_commandTenantOrder(int[] script)
	{
		return false;
	}

	public void Add_commandTenantUse()
	{
	}

	private bool Proc_commandTenantUse(int[] script)
	{
		return false;
	}

	public void Add_commandSetPosY(int posy, int cnt)
	{
	}

	private bool Proc_commandSetPosY(int[] script)
	{
		return false;
	}

	public void Add_commandSetParabolaData()
	{
	}

	private bool Proc_commandSetParabolaData(int[] script)
	{
		return false;
	}

	public void Add_commandFinishTenantUse()
	{
	}

	private bool Proc_commandFinishTenantUse(int[] script)
	{
		return false;
	}

	public void Add_commandReturnTown()
	{
	}

	private bool Proc_commandReturnTown(int[] script)
	{
		return false;
	}

	public void Add_commandChangeWeaponEffect(int now_weaponId, int next_weaponId)
	{
	}

	private bool Proc_commandChangeWeaponEffect(int[] script)
	{
		return false;
	}

	public void Add_commandChangeWeapon(int nextWeaponId)
	{
	}

	private bool Proc_commandChangeWeapon(int[] script)
	{
		return false;
	}

	public void Add_commandChangeArmourEffect(int effId, int next_armourId)
	{
	}

	private bool Proc_commandChangeArmourEffect(int[] script)
	{
		return false;
	}

	public void Add_commandChangeArmour(int slot, int next_armourId)
	{
	}

	private bool Proc_commandChangeArmour(int[] script)
	{
		return false;
	}

	public void Add_commandGetNicoValue(int frame)
	{
	}

	private bool Proc_commandGetNicoValue(int[] script)
	{
		return false;
	}

	public void Add_commandSetJUMPGLADVY(int pattern)
	{
	}

	private bool Proc_commandSetJUMPGLADVY(int[] script)
	{
		return false;
	}

	public void Add_commandItemOpenSe()
	{
	}

	private bool Proc_commandItemOpenSe(int[] script)
	{
		return false;
	}

	public void Add_commandJumpCharge()
	{
	}

	private bool Proc_commandJumpCharge(int[] script)
	{
		return false;
	}

	public void Add_commandMonsterFarmMove()
	{
	}

	private bool Proc_commandMonsterFarmMove(int[] script)
	{
		return false;
	}

	public void Add_commandMonsterInTownMove(bool isFirstMove)
	{
	}

	private bool Proc_commandMonsterInTownMove(int[] script)
	{
		return false;
	}

	public void Add_commandWaitPlaceTalkPrepareOk()
	{
	}

	private bool Proc_commandWaitPlaceTalkPrepareOk(int[] script)
	{
		return false;
	}

	public void Add_commandWaitPlaceTalkPrepareWait()
	{
	}

	private bool Proc_commandWaitPlaceTalkPrepareWait(int[] script)
	{
		return false;
	}

	public void Add_commandModyfyPos()
	{
	}

	private bool Proc_commandModyfyPos(int[] script)
	{
		return false;
	}

	public void Add_commandGoHome()
	{
	}

	private bool Proc_commandGoHome(int[] script)
	{
		return false;
	}

	public void Add_command(int[] script)
	{
	}

	public void Change_state(int next_state)
	{
	}

	public void Change_step(int step)
	{
	}

	public void Change_beforeMoveState(int from)
	{
	}

	public void ChangeSeb(int seb)
	{
	}

	public bool Is_monsterSpPos()
	{
		return false;
	}

	public void Control()
	{
	}

	public bool Ch_battlePrepareStart()
	{
		return false;
	}

	public bool Check_battleStart()
	{
		return false;
	}

	public bool IsInFightArea2(Character2 enemy, int[] charger_address2)
	{
		return false;
	}

	public static bool Is_battleChara(Character2 chara)
	{
		return false;
	}

	public bool IsInChargeLength(Character2 enemy, Vector3D chargerPos, float chargeLength)
	{
		return false;
	}

	public bool Check_battleEnd()
	{
		return false;
	}

	public void Update(int charaListIndex)
	{
	}

	public bool Set_goTenant(int goType)
	{
		return false;
	}

	public Mapchip Decide_nextMapchip(Vector<Mapchip> nextMapchipList, int goType)
	{
		return null;
	}

	public Mapchip Get_goMapchip(int goType, int role, int numElement, Vector<Mapchip> mapchipList)
	{
		return null;
	}

	public Mapchip Get_goMapchip_free(int goType, Vector<Mapchip> nextMapchipList)
	{
		return null;
	}

	public Mapchip Get_goMapchip_freeOut(int goType, Vector<Mapchip> nextMapchipList)
	{
		return null;
	}

	public Mapchip Get_goMapchip_freeInTown(int goType, Vector<Mapchip> nextMapchipList)
	{
		return null;
	}

	public int Get_goRatePoint(int useId)
	{
		return 0;
	}

	public void SetRouteEndCompact(int speed_id)
	{
	}

	public void Set_charaUseTenant(Mapchip goal_mapchip)
	{
	}

	public void Proc_spOnMapchip()
	{
	}

	public void Proc_spOnMapchip2()
	{
	}

	public bool Proc_move(int address_x, int address_y)
	{
		return false;
	}

	public bool Proc_move(Vector3D goalPos, int speedEva = 500)
	{
		return false;
	}

	public bool Proc_humanCharge()
	{
		return false;
	}

	public bool Proc_humanMagic()
	{
		return false;
	}

	public bool Proc_humanRecover()
	{
		return false;
	}

	public bool Proc_humanItem(int updateCnt)
	{
		return false;
	}

	public bool Proc_monsterCharge()
	{
		return false;
	}

	public bool IsInChargeJudge()
	{
		return false;
	}

	public bool IsInSebEnd()
	{
		return false;
	}

	public void Set_monsterMotionParam()
	{
	}

	public bool Is_charging()
	{
		return false;
	}

	public void Set_actionCharge(Character2 enemy)
	{
	}

	public void Set_actionMagic(Character2 enemy)
	{
	}

	public void Set_actionRecover(Character2 enemy)
	{
	}

	public void Set_actionItem(Character2 enemy)
	{
	}

	public Character2 Get_nearEnemy()
	{
		return null;
	}

	public ItemObj Get_nearItem()
	{
		return null;
	}

	public Character2 Get_nearDownChara()
	{
		return null;
	}

	public MAA Get_helpMAA()
	{
		return null;
	}

	public static int GetAddressDis(int[] address1, int[] address2)
	{
		return 0;
	}

	public static int GetAddressDis(int address1_x, int address1_y, int address2_x, int address2_y)
	{
		return 0;
	}

	public float GetDis(Character2 c1, Character2 c2)
	{
		return 0f;
	}

	public static int[] GetWeponOffset(int seb, int weaponChargeType, int direct, int animeIndex)
	{
		return null;
	}

	public static int Get_damage(Character2 charger, Character2 target)
	{
		return 0;
	}

	public int Get_magicDamage(int magicId, Character2 charger, Character2 target)
	{
		return 0;
	}

	public int Get_magicId()
	{
		return 0;
	}

	public int Get_magicId_recover()
	{
		return 0;
	}

	public int Get_recoverValue(Character2 chara)
	{
		return 0;
	}

	public static bool Add_damage(Character2 charger, Character2 target, int damage)
	{
		return false;
	}

	public static int Add_Recover(int recoverValue, Character2 target)
	{
		return 0;
	}

	public static void AddRecoverDown(Character2 target, int recover)
	{
	}

	public int GetDirect(Character2 from, Character2 to)
	{
		return 0;
	}

	public int GetDirect(int[] spos1, int[] spos2)
	{
		return 0;
	}

	public void SetJobAndWeapon(int jobIndex, int weaponIndex)
	{
	}

	public void Set_hp(int hp)
	{
	}

	public int Get_hp()
	{
		return 0;
	}

	public Character2 Get_recoverChara_one()
	{
		return null;
	}

	public Vector<Character2> Get_recoverChara_maaArea()
	{
		return null;
	}

	public static int GetAnimeIndex(int seb, int frame)
	{
		return 0;
	}

	public static int GetWeaponAnimeIndex(int seb)
	{
		return 0;
	}

	public void Set_firstParam()
	{
	}

	public bool Ch_inMoveArea(bool check)
	{
		return false;
	}

	public void NockBack(Character2 charger)
	{
	}

	public int Get_hpMax()
	{
		return 0;
	}

	public int GetUseTenantRate()
	{
		return 0;
	}

	public void Proc_arrive(Tenant tenant, bool checkHaveObj = true)
	{
	}

	public bool Proc_arriveAfter(Tenant tenant)
	{
		return false;
	}

	public bool Proc_arriveAfter(Tenant tenant, int methodParam)
	{
		return false;
	}

	public bool Proc_arriveAfterMonster(TenantData tenantData)
	{
		return false;
	}

	public int TakeDown_haveObj_tenant(Tenant tenant, TenantData tenantData)
	{
		return 0;
	}

	public bool Is_goOutTown()
	{
		return false;
	}

	public void Set_outWalk(int walkMode)
	{
	}

	public void SetOutWalk_toPlace()
	{
	}

	public void SetOutWalkMonster()
	{
	}

	public void SetMoveBossAround()
	{
	}

	public bool Is_inTown()
	{
		return false;
	}

	public static int Get_appearMonsterDataId()
	{
		return 0;
	}

	public static int Get_appearMonsterDataId_Quest(QuestData questData, bool boss, MAA maa)
	{
		return 0;
	}

	public static bool GatherGoDungeon(Vector joinList)
	{
		return false;
	}

	public void Update_appearMonster()
	{
	}

	public bool IsHaveObject()
	{
		return false;
	}

	public void AddEffectDamage3(int wait, int value, int state)
	{
	}

	public void AddEffectMagicStart(int sx, int sy, int magicIndex)
	{
	}

	public void AddEffectMoneyUp(int sx, int sy, int value, int wait)
	{
	}

	public void AddEffectExplosion(int sx, int sy)
	{
	}

	public void AddEffectRecover1(int wait, int sx, int sy)
	{
	}

	public void AddEffectRecover2(int wait, int add_cx, int add_cy)
	{
	}

	public void AddEffectRecover1(int sx, int sy)
	{
	}

	public void AddEffectRecover2(int sx, int sy)
	{
	}

	public void AddEffectCharge(int sx, int sy, int human)
	{
	}

	public void AddEffectCharaFukidashi(int wait, int fukidashiTime, int charaFukidashiId, int charaFukidashiIndex)
	{
	}

	public void AddEffectCharaEfTenantUse(int wait, int efTenantUseType, int efTenantUseValue)
	{
	}

	public void Add_effectLvUp(int wait)
	{
	}

	public void AddEffectChangeWeapon(int pri_weaponId, int next_weaponId)
	{
	}

	public void AddEffectgetArmour(int eff_id, int dataId)
	{
	}

	public void Add_effectMagic(int magicId, int wait, int sx, int sy)
	{
	}

	public void AddEffectSatSmoke(int effId, int wait, int sx, int sy)
	{
	}

	public void Add_effectMiss(int wait, int sx, int sy)
	{
	}

	public void AddEffectNormal(int effectId, int wait, int sx, int sy)
	{
	}

	public void Add_effectExpUp(int wait, int value)
	{
	}

	public void AddEffectNicoNico(int wait, int frame)
	{
	}

	public void AddEffectPutUp(int wait)
	{
	}

	public void Add_effectParamUp(bool isEquipParamUp, int wait, int equipParamId)
	{
	}

	public void Add_effectStatusUp(int wait)
	{
	}

	public void Add_effectAnime(int effId, int wait, int value)
	{
	}

	public void Update_effect()
	{
	}

	public void RemoveAllEffect()
	{
	}

	public void RemoveEffect(int effId)
	{
	}

	public void Draw_effect(Graphics g, int ox, int oy, int monsterFukidashiAy = 0)
	{
	}

	public void Draw_effect_insert(Graphics g, int dx, int dy, int charaDepth, int shadowY)
	{
	}

	public bool Regist_charaFukidashi(int charaFukidashiId, int wait = 0)
	{
		return false;
	}

	public static void Draw_charaFukidasi_cpos(Graphics g, int dx, int dy, int fukidashiId, int fukidashiIndex)
	{
	}

	public static void Draw_charaEfTUse(Graphics g, int dx, int dy, int efType, int efValue)
	{
	}

	public CharacterData Get_characterData()
	{
		return null;
	}

	public GuestData Get_guestData()
	{
		return null;
	}

	public MonsterData Get_monsterData()
	{
		return null;
	}

	public JobData Get_jobData()
	{
		return null;
	}

	public void UpdateSearchItem()
	{
	}

	public void Update_searchRescue()
	{
	}

	public void Clear_routeData()
	{
	}

	public bool Is_purposeTenant(int address_x, int address_y)
	{
		return false;
	}

	public Tenant Get_usingTenant()
	{
		return null;
	}

	public void GoHome()
	{
	}

	public int Get_haveObj()
	{
		return 0;
	}

	public void Set_haveObj(int haveObjId)
	{
	}

	public bool Proc_finishTenantUse()
	{
		return false;
	}

	public bool Update_state_monserAct()
	{
		return false;
	}

	public bool Proc_moveRoute()
	{
		return false;
	}

	private bool Arrive_goalAddress()
	{
		return false;
	}

	public void Set_magicEffect(int magicId, int sx, int sy)
	{
	}

	public static int Get_magicAttribute(int magicIndex)
	{
		return 0;
	}

	public void TakeDown_haveObjNone()
	{
	}

	public bool Arrive_entrance(int[] address)
	{
		return false;
	}

	public bool Arrive_gateOutArea(int[] address)
	{
		return false;
	}

	public void Start_powerBar(int addValue)
	{
	}

	public void Update_powerBar()
	{
	}

	public void Draw_powerBar(Graphics g, int dx, int dy)
	{
	}

	public static int GetHaveObjOffset(int frame)
	{
		return 0;
	}

	public void Proc_battleAct()
	{
	}

	public void Draw_stateInfo(Graphics g, int dx, int dy)
	{
	}

	public void Draw_actInfo(Graphics g, int dx, int dy)
	{
	}

	public void SetMove(Vector3D enemy_pos)
	{
	}

	public void SetMove_bossMonster(Vector3D enemy_pos)
	{
	}

	public void Set_maaGroup(MAAGroup maaGroup)
	{
	}

	public MAAGroup Get_maaGroup()
	{
		return null;
	}

	public void Set_maa(MAA maa)
	{
	}

	public MAA Get_maa()
	{
		return null;
	}

	public void Regist_effDamage(int addDamage)
	{
	}

	public void Regist_effMiss()
	{
	}

	public void Update_effDamage()
	{
	}

	public void Draw_effDamage(Graphics g, int dx, int dy, int mode)
	{
	}

	public void Add_actNum()
	{
	}

	public void ResetActNum()
	{
	}

	public bool Set_dungeonOutParabolaParam(int[] appear_address)
	{
		return false;
	}

	public int[] Get_imgInfo()
	{
		return null;
	}

	public void Set_imgInfoAll(int imgBody, int imgHand, int imgHat, int imgHead, int weaponDataId)
	{
	}

	public void Set_imgInfoIndex(int index, int imgId)
	{
	}

	public static int[] Get_randomImgInfo()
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

	public int Set_drawParam()
	{
		return 0;
	}

	public int Set_drawParam(int[] imgInfo, int seb, int direct, int animeIndex, int updateCnt, int gameFlag)
	{
		return 0;
	}

	public void Draw_charaObj_insert(Graphics g, int index)
	{
	}

	public void Draw_chara(Graphics g, int x, int y, int layer_id)
	{
	}

	public static void Draw_chara_static(Graphics g, float ox, float oy, int seb, int direct, int animeIndex, int img_body, int img_hand, int img_hat, int img_head, int weaponDataId, int gameFlag, int weaponAy = 0)
	{
	}

	public void Draw_monster_insert(Graphics g)
	{
	}

	public void Draw_monster(Graphics g, int x, int y)
	{
	}

	public static void Draw_monster_static(Graphics g, float ox, float oy, int seb, int direct, int animeIndex, int img, int gameFlag)
	{
	}

	public static int Get_monsterResourceSebId(int seb, int monsterSize, int direct)
	{
		return 0;
	}

	public static void Draw_charaShadow_insert(Graphics g, int ox, int oy, bool insert = false, int depth = 0)
	{
	}

	public static void Draw_monsterShadow_insert(Graphics g, int ox, int oy, MonsterData monsterData, bool insert = false, int depth = 0)
	{
	}

	public bool Is_objTypeHuman()
	{
		return false;
	}

	public bool Is_objTypeFriendMonster()
	{
		return false;
	}

	public bool Is_objTypeGuest()
	{
		return false;
	}

	public bool Is_objTypeVehicle()
	{
		return false;
	}

	public bool Is_objTypeMonster()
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

	public static int Get_humanObjId()
	{
		return 0;
	}

	public static int Get_guestObjId()
	{
		return 0;
	}

	public static int Get_monsterObjId()
	{
		return 0;
	}

	public static int Get_vehicleObjId()
	{
		return 0;
	}

	public bool Is_nowScript(int scriptId)
	{
		return false;
	}

	public Character2 Get_friendMonster()
	{
		return null;
	}

	public void Set_friendMonster(Character2 monster)
	{
	}

	public static void Set_leader(Character2 leader, Character2 chara)
	{
	}

	public Character2 Get_leader()
	{
		return null;
	}

	public bool Is_leader()
	{
		return false;
	}

	public void Remove_leader()
	{
	}

	public bool Follow_leader()
	{
		return false;
	}

	private Vector3D Get_followPos(Character2 frontHuman, Character2 backHuman, bool isFollowDisZero)
	{
		return null;
	}

	private void Set_toDirect(Vector3D goal_pos, Vector3D start_pos)
	{
	}

	public void Update_rideMonster()
	{
	}

	public bool Update_liftLeader()
	{
		return false;
	}

	public void Set_liftMoveInfo()
	{
	}

	public bool Is_rideMonster()
	{
		return false;
	}

	public bool Is_liftLeader()
	{
		return false;
	}

	public bool Is_existFollowMonster()
	{
		return false;
	}

	public void Set_monsterDrawParam(int seb, ref int monsterSeb, ref int animeIndex, int updateCnt, ref int charaSebF)
	{
	}

	public void Draw_downBar(Graphics g, int ox, int oy)
	{
	}

	public void Draw_statusUp(Graphics g, int ox, int oy)
	{
	}

	public void Set_rescueChara(Character2 rescueChara)
	{
	}

	public Character2 Get_rescueChara()
	{
		return null;
	}

	public void Update_commonRideMonster()
	{
	}

	public void Update_state_rideMonster()
	{
	}

	public void Change_rideMonsterState(int getOnOffMonsterState)
	{
	}

	public void Change_rideMonsterStep(int step)
	{
	}

	public void Ride_monster()
	{
	}

	public void Set_rideMonsterJumpData(bool isRide)
	{
	}

	public void GetOff_monster()
	{
	}

	private void Init_state_goTenant()
	{
	}

	private void Update_state_goTenant()
	{
	}

	private void Init_state_battlePrepare()
	{
	}

	private void Update_state_battlePrepare()
	{
	}

	private void Init_state_battle()
	{
	}

	private void Update_state_battle()
	{
	}

	private void Init_state_outWalk()
	{
	}

	private void Update_state_outWalk()
	{
	}

	private void Update_state_tenantOrder()
	{
	}

	private void Init_state_tenantUse()
	{
	}

	private void Update_state_tenantUse()
	{
	}

	private void Init_state_humanDown()
	{
	}

	private void Update_state_humanDown()
	{
	}

	private void Init_state_monsterDie()
	{
	}

	private void Update_state_monsterDie()
	{
	}

	private void Init_state_nockBack()
	{
	}

	private void Update_state_nockBack()
	{
	}

	private void Init_state_humanWin()
	{
	}

	private void Update_state_humanWin()
	{
	}

	private void Init_state_humanGoItem()
	{
	}

	private void Update_state_humanGoItem()
	{
	}

	private void Init_state_humanGetItem()
	{
	}

	private void Update_state_humanGetItem()
	{
	}

	private void Init_state_humanGoRescue()
	{
	}

	private void Update_state_humanGoRescue()
	{
	}

	private void Init_state_rescued()
	{
	}

	private void Update_state_rescued()
	{
	}

	private void Init_state_dungeonOut()
	{
	}

	private void Update_state_dungeonOut()
	{
	}

	private void Init_parabolaAutoMove()
	{
	}

	private void Update_parabolaAutoMove()
	{
	}

	private void Init_state_monsterAppear()
	{
	}

	private void Update_state_monsterAppear()
	{
	}

	public bool Is_stateMonsterAppear_drawAble()
	{
		return false;
	}

	private void Init_state_xxxx()
	{
	}

	private void Update_state_xxxx()
	{
	}

	private int Get_direct_fromGPos()
	{
		return 0;
	}

	private void Update_direct_fromGPos()
	{
	}

	private void Check_rideMonsterAirMove()
	{
	}

	private bool Update_state_rideMoveAir()
	{
		return false;
	}

	public void Set_userTeam(bool isUserTeam)
	{
	}

	public bool Is_userTeam()
	{
		return false;
	}

	public int Get_userTeamId()
	{
		return 0;
	}

	public void Set_drawDepth()
	{
	}

	public void Proc_updateDrawDepth()
	{
	}

	public void Draw_battleGudget(Graphics g, int ox, int oy, int battleGadgetId, int animeIndex, int direct)
	{
	}

	public Vector<Character2> Get_battleEnemyList()
	{
		return null;
	}

	public void Draw_effectMiss(Graphics g, int ox, int oy, int cnt)
	{
	}

	private void Draw_paramUpEffect(Graphics g, int ox, int oy, int effId, int paramId, int updateCnt)
	{
	}

	public bool Is_statusEffect(int checkId = -1)
	{
		return false;
	}

	public void Update_statusEffect()
	{
	}

	public void Set_statusEffect(int statusAbnormalId)
	{
	}

	public void Recover_statusEffect(int statusAbnormalId = -1)
	{
	}

	public void Recover_statusEffectAll(int statusAbnormalId = -1)
	{
	}

	public static void Draw_statusEffect(Graphics g, int ox, int oy, int statusEffectId, int animeIndex)
	{
	}

	public void Set_onBlendMode(Graphics g)
	{
	}

	public void Set_offBlendMode(Graphics g)
	{
	}

	public void Logout_MAAInfo()
	{
	}

	public bool Is_inDisp()
	{
		return false;
	}

	public void PlaySe_inDisp(int soundId)
	{
	}

	public void Set_battleActionType(int battleActionType = -1)
	{
	}

	public int Get_battleActionType()
	{
		return 0;
	}

	private Vector<int[]> Get_battleSelectAbleList()
	{
		return null;
	}

	private void Decide_battleActionType()
	{
	}

	private void Decide_charge_new()
	{
	}

	private void Decide_move_new()
	{
	}

	public void Decre_statusUpRemainCnt()
	{
	}

	public void Reset_statusUpParam()
	{
	}

	public void Resist_statusUpParam(int statusUpType, int statusUpId, int wait)
	{
	}

	public void Update_statusUpParam()
	{
	}

	public void Reflect_statusUpEffect(int baseParamId, ref int value)
	{
	}

	public void LogOut_charaInfo()
	{
	}

	public void Proc_modifyPos(bool checkNowArea = true)
	{
	}

	public bool Is_moveable4Direct()
	{
		return false;
	}

	public void Set_my_friendMonsterData(MonsterData monsterData)
	{
	}

	private void Update_itemUseRate(int battleSelectType)
	{
	}

	private float Get_itemUseRate()
	{
		return 0f;
	}

	public static void Draw_monsterAura_insert(Graphics g, int ox, int oy, MonsterData monsterData, int updateCnt, bool isUserTeam, bool insert = false, int depth = 0)
	{
	}

	public void Set_monsterFarm(Tenant tenant_monsterFarm)
	{
	}

	public Tenant Get_monsterFarm()
	{
		return null;
	}

	public bool Is_belongMonsterFarm()
	{
		return false;
	}

	public Tenant Get_goMonsterFarm()
	{
		return null;
	}

	public Tenant Get_monsterExistMonsterFarm(MonsterData monsterData)
	{
		return null;
	}

	private Vector<Tenant> Get_monsterFarmList()
	{
		return null;
	}

	public void Change_friendMonster(Tenant tenant_monsterFarm)
	{
	}

	public static int Get_sebAnimeIndex(int seb, int updateCnt, MonsterData monsterData = null)
	{
		return 0;
	}

	public static Character2 Get_charaObj(int objType, int objId)
	{
		return null;
	}

	public bool Is_equalObj(Character2 chara)
	{
		return false;
	}

	public void Set_group(Group group)
	{
	}

	public Group Get_group()
	{
		return null;
	}

	public int Get_groupMemberNum()
	{
		return 0;
	}

	public void Set_deleteFlag()
	{
	}

	public void Reset_usePlace()
	{
	}

	private int Proc_useTenantPriceBonus(int tenantPrice)
	{
		return 0;
	}

	private void Proc_useTenantPrice_charaData(int tenantPrice)
	{
	}

	public void Draw_guest(Graphics g, int x, int y)
	{
	}

	public static void Draw_guest_static(Graphics g, int ox, int oy, int seb, int direct, int animeIndex, int dataId, int gameFlag = 0)
	{
	}

	private void Set_getScript_changeWeapon()
	{
	}

	private void Set_getScript_equipEffect(TenantData tenantData)
	{
	}

	public void Add_goTenantList(Tenant tenant)
	{
	}

	public void Init_goTenantList()
	{
	}

	public int Get_useTenantCommonNum()
	{
		return 0;
	}

	public int Get_selectTenantValue(Tenant tenant)
	{
		return 0;
	}

	public void Add_stockExpEffect(int stockExpWait, int getExp)
	{
	}

	public void Set_chargeNum(ref bool chargeMiss, ref int chargeLoopMax)
	{
	}

	public bool Is_friendMonster_existOk()
	{
		return false;
	}

	public void Set_battleSurportItemData()
	{
	}

	public bool Is_battleSurportItemAble()
	{
		return false;
	}

	private bool Is_drawAble_checkGroupLeader()
	{
		return false;
	}

	public bool Is_existScript(int scriptId)
	{
		return false;
	}

	public bool Is_existScriptFirst(int scriptId)
	{
		return false;
	}

	public bool Is_battleState()
	{
		return false;
	}

	public bool Is_battleState(int state)
	{
		return false;
	}

	public bool Is_magicTagetAll()
	{
		return false;
	}

	public void Set_jobSkill(ref int value, bool isAttack, bool isMagic)
	{
	}

	public void Set_chargeStatusEffect(Character2 target)
	{
	}

	public void Set_chargeStatusEffect_monster(Character2 target)
	{
	}

	public int Get_vehicleId()
	{
		return 0;
	}

	public bool Is_vehicle(int vehicleId)
	{
		return false;
	}

	public bool Is_vehicle_ship()
	{
		return false;
	}

	public bool Is_vehicle_horse()
	{
		return false;
	}

	public bool Is_vehicle_balloon()
	{
		return false;
	}

	public bool Is_vehicle_airship()
	{
		return false;
	}

	public TenantData Get_vehiclePlaceData()
	{
		return null;
	}

	public static TenantData Get_vehiclePlaceData(int vehicleId)
	{
		return null;
	}

	public static bool Is_buildVehiclePlaceData(int vehicleId)
	{
		return false;
	}

	public bool Update_vehicle()
	{
		return false;
	}

	private bool Update_vehicle_ship()
	{
		return false;
	}

	private bool Update_vehicle_horse()
	{
		return false;
	}

	private bool Update_vehicle_balloon()
	{
		return false;
	}

	private bool Update_vehicle_airship()
	{
		return false;
	}

	public void Proc_vehicle_appearGuest(int vehicleId)
	{
	}

	private void Set_vehicle_goHome(bool entranceStep)
	{
	}

	private bool Is_nowGoalTenant()
	{
		return false;
	}

	private bool Proc_checkGoalPlace()
	{
		return false;
	}

	public void Draw_vehicle_insert(Graphics g)
	{
	}

	public static void Draw_vehicle(Graphics g, int ox, int oy, int vehicleId, int direct, int updateCnt)
	{
	}

	private Mapchip Get_pierMapchip()
	{
		return null;
	}

	private Vector3D Get_stopShipPos()
	{
		return null;
	}

	private Vector3D Get_stopShipPos2(Mapchip pierMapchip, int entranceDirect, int tenantDirect)
	{
		return null;
	}

	public void Decide_stopShipInfo()
	{
	}

	public void Set_goOutTownFukidashi(Mapchip goMapchip)
	{
	}

	public void Set_goInTownFukidashi(Mapchip goMapchip)
	{
	}

	public int Get_maaDownFukidashiRate()
	{
		return 0;
	}
}
