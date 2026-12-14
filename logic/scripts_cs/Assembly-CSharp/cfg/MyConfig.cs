using kairo.common.cfg;

namespace cfg;

public class MyConfig : Config
{
	public new static int APPLI_TYPE;

	public new static bool DEBUG;

	public new static bool PTW;

	public new static bool COUNT_ENABLE;

	public new static bool PRINT;

	public new static bool USE_UNUSE_CHECK;

	public new static int LANGUAGE;

	public new static string BUILD_TIMESTAMP;

	public new static int APPLI_VERSION;

	public new static bool LOWDEPTH_TEST;

	public new static bool FULLSCREEN;

	public new static int AD_SIZE;

	public new static bool LOCALIZE_FONT_SCALE;

	public new static bool ICLOUD;

	public new static string BASE64_PUBLIC_KEY;

	public new static string AD_UNIT_ID;

	public new static bool HTTPS;

	public static string SHARE_URL;

	public const string KAIROKUN_TWITTER_URL = "https://twitter.com/kairokun2010";

	public new static bool TRACE_URL;

	public new static bool DEBUG_UID;

	public new static string UID;

	public new static bool REGIST_ENABLE;

	public new static bool TRIAL_VERSION;

	public new static bool ADMOB_ENABLE;

	public new static bool DEBUG_CMD;

	public new static bool SHOW_DEBUG;

	public new static bool SHOW_FPS;

	public new static bool SHOW_MEM;

	public static bool LOAD_ATLAS;

	public static bool CREATE_ATLAS;

	public static int LOAD_ATLAS_NUM;

	public new static bool UNITY_EDITOR;

	public new static int PID;

	public new static string APPLI_NAME;

	public new static string OUTPUT_CSV_NAME;

	public static bool GOOGLE_PLAY;

	public static bool AMAZON;

	public static bool SMART_PASS;

	public const bool TGS_2018 = false;

	public static bool GAME_MODEOPEN;

	public static bool GAME_MODEOPEN_MAX;

	public static bool TITLE_THROUGH;

	public static int DEBUG_SAVEDATA_LOADSLOT;

	public static bool DEBUG_SYSTEM_NOTUSE_ATLAS;

	public static bool DEBUG_WORK;

	public static bool DEBUG_BATTLE_DISPCOATEVA;

	public static bool DEBUG_BATTLE_DISPCOATEVA_ENEMY;

	public static bool DEBUG_MAIN_DISPSTATE;

	public static int DEBUG_ABLE_CHARANUM;

	public static int DEBUG_INITMAP_WORLDMAPDATAID;

	public static int DEBUG_INITMAP_EXTENDINDEX;

	public static bool DEBUG_CHECK_MAGIC;

	public static bool DEBUG_CHECK_JUMPCHARGE;

	public static bool DEBUG_CHECK_BOSSQUEST;

	public static bool DEBUG_DUNGEON_ALLMONSTER;

	public static bool DEBUG_CHECK_FRIENDMONSTER;

	public static int DEBUG_CHECK_ADDQUEST_TYPE;

	public static bool DEBUG_CHECK_GUEST_APPEAR;

	public static bool DEBUG_CHECK_AREACHARA_APPEAREVENT;

	public static bool DEBUG_CHECK_CONTEST_EVAMAX;

	public static bool DEBUG_CHECK_REGIDENT;

	public static bool DEBUG_CHECK_CHARAINFO;

	public static bool DEBUG_CHECK_ATTRIBUTE_WINDOW;

	public static bool DEBUG_CHECK_MONSTER;

	public static bool DEBUG_CHECK_FARM;

	public static bool DEBUG_CHECK_CLEAR_MAP;

	public static bool DEBUG_CHECK_NUMTENANT;

	public static bool DEBUG_CHECK_SUPORTITEM;

	public static bool DEBUG_CHECK_MAGICPOT;

	public static bool DEBUG_CHECK_MAGICPOT2_TALK;

	public static bool DEBUG_CHECK_SHOP_TENANT;

	public static bool DEBUG_CHECK_DUNGEON;

	public static bool DEBUG_RANKUP_OK;

	public static bool DEBUG_CONTEST_OK;

	public static bool DEBUG_CHECK_BUG;

	public static bool DEBUG_CHECK_ASEVENT;

	public static bool DEBUG_CHECK_DUNGEON_ORE;

	public static bool DEBUG_CHECK_BUILD_MYHOME;

	public static int DEBUG_CHECK_VEHICLEID;

	public static bool DEBUG_CHECK_TITLEDICTIONARY;

	public static bool DEBUG_CHECK_GROUP_METHOD;

	public static bool DEBUG_CHECK_TALKCHARA_POS;

	public static bool DEBUG_CHECK_ROUTESEACH_LOG;

	public static bool DEBUG_CHECK_JOBCHANGE;

	public static bool DEBUG_CHECK_AURA;

	public static bool DEBUG_CHECK_TESTLOG;

	public static bool DEBUG_CHECK_CONTINUEDATA;

	public new static bool FORM_LANGUAGESELECT;

	public static bool IsAndoid()
	{
		return false;
	}

	public static bool IsiOS()
	{
		return false;
	}

	public static bool IsUnityEditor()
	{
		return false;
	}

	public static string Get_shareURL()
	{
		return null;
	}

	public static string Get_appliName()
	{
		return null;
	}
}
