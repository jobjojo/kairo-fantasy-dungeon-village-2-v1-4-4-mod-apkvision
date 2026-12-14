using data;
using game;
using java.util;
using kairo.unity.surface;
using kairo.unity.ui;
using main;

namespace form;

public class SubForm : MyFormBase
{
	private string err_method;

	private int err_line;

	private new static AppData apdat_;

	private static UserData udat_;

	public const int TYPE_TALK = 0;

	public const int TYPE_DIALOG = 1;

	public const int TYPE_MAIN_MENU = 2;

	public const int TYPE_ADVENTURE_MENU = 3;

	public const int TYPE_ACTION_MENU = 4;

	public const int TYPE_INFO_MENU = 5;

	public const int TYPE_SYSTEM_MENU = 6;

	public const int TYPE_EVENT_MESSAGE = 7;

	public const int TYPE_CONFIG = 8;

	public const int TYPE_MANUAL = 9;

	public const int TYPE_SAVE = 10;

	public const int TYPE_NEWS = 11;

	public const int TYPE_WAIT = 12;

	public const int TYPE_CLEARPOINT2 = 13;

	public const int TYPE_NO_MYMENU = 14;

	public const int TYPE_SAVE_MENU = 15;

	public const int TYPE_BUILD = 16;

	public const int TYPE_BUILD_MYHOME = 17;

	public const int TYPE_QUEST_SELECT = 18;

	public const int TYPE_QUEST_GATHER = 19;

	public const int TYPE_QUEST_GATHERANIME = 20;

	public const int TYPE_QUEST_GATHERLIST = 21;

	public const int TYPE_QUEST_GATHERLIST_SELECTING = 22;

	public const int TYPE_QUEST_GATHERLIST_ADD = 23;

	public const int TYPE_QUEST_GATHERLIST_REMOVE = 24;

	public const int TYPE_QUEST_START = 25;

	public const int TYPE_QUEST_FINISH = 26;

	public const int TYPE_QUEST_FINISH_MONSTER = 27;

	public const int TYPE_QUEST_FINISH_DUNGEON = 28;

	public const int TYPE_QUEST_CONTINUE = 29;

	public const int TYPE_QUEST_QUITLIST = 30;

	public const int TYPE_MONSTER_BECOMEMEMBER = 31;

	public const int TYPE_MONSTER_BECOMEMEMBER_CHANGENAME = 32;

	public const int TYPE_MONSTER_REAPPEAR = 33;

	public const int TYPE_MONSTER_NEWAPPEAR = 34;

	public const int TYPE_MONSTER_INFO_FRIEND = 35;

	public const int TYPE_MONSTER_INFO_FRIEND_DIRECT = 36;

	public const int TYPE_MONSTER_INFO = 37;

	public const int TYPE_MONSTER_BOSSAPPEAR = 38;

	public const int TYPE_MONSTER_MANYAPPEAR = 39;

	public const int TYPE_MONSTER_SETCHARALIST = 40;

	public const int TYPE_MONSTER_LIST_NEW = 41;

	public const int TYPE_MONSTER_BE_PARTNER = 42;

	public const int TYPE_MONSTER_BE_FRIEND = 43;

	public const int TYPE_MONSTER_ITEMSELECT = 44;

	public const int TYPE_MONSTER_ITEMSELECT2 = 45;

	public const int TYPE_MONSTER_ANIME_NEW = 46;

	public const int TYPE_MONSTER_PICTUREBOOK = 47;

	public const int TYPE_MONSTER_PICTUREBOOK_INFO = 48;

	public const int TYPE_INFO_TOWN = 49;

	public const int TYPE_INFO_INCOME = 50;

	public const int TYPE_INFO_ITEM = 51;

	public const int TYPE_INFO_EQUIP = 52;

	public const int TYPE_INFO_TENANT = 53;

	public const int TYPE_MAGICPOT_TOP = 54;

	public const int TYPE_MAGICPOT_ITEMSELECT = 55;

	public const int TYPE_MAGICPOT_ITEMSELECT2 = 56;

	public const int TYPE_MAGICPOT_RECIPESELECT = 57;

	public const int TYPE_MAGICPOT_ANIME_NEW = 58;

	public const int TYPE_MAGICPOT_OPEN_PARAM = 59;

	public const int TYPE_MAGICPOT_GETRECIPE = 60;

	public const int TYPE_MAGICPOT_CREATE = 61;

	public const int TYPE_MAGICPOT_WEAPONCONFIRM = 62;

	public const int TYPE_AS_RANKUP_TOWN = 63;

	public const int TYPE_AS_RANKUP_TOWN_AUTO = 64;

	public const int TYPE_AS_RANKUP_TOWN_ANIME = 65;

	public const int TYPE_AS_EVENT_LIST = 66;

	public const int TYPE_AS_EVENT_INFO = 67;

	public const int TYPE_AS_EVENT_ANIME = 68;

	public const int TYPE_AS_EVENT_AFTER = 69;

	public const int TYPE_CAMERAMOVE = 70;

	public const int TYPE_APPEAR_NEWCHARA = 71;

	public const int TYPE_CHARA_LIST = 72;

	public const int TYPE_CHARA_LIST_PRESENT = 73;

	public const int TYPE_CHARA_INFO = 74;

	public const int TYPE_CHARA_DIRECT = 75;

	public const int TYPE_CHARA_JOBCHANGE_LIST = 76;

	public const int TYPE_CHARA_JOBCHANGE_INFO = 77;

	public const int TYPE_CHARA_JOBCHANGE_ANIME = 78;

	public const int TYPE_CHARA_PRESENT_ITEMSELECT = 79;

	public const int TYPE_CHARA_PRESENT_ITEMSELECT2 = 80;

	public const int TYPE_CHARA_PRESENT_ITEMSELECT_INFO = 81;

	public const int TYPE_CHARA_PRESENT_ANIME = 82;

	public const int TYPE_CHARA_PUTUP_BONUS = 83;

	public const int TYPE_CHARA_EQUIP_EFFECT = 84;

	public const int TYPE_CHARA_ITEM_EFFECT = 85;

	public const int TYPE_CHARA_LVMAX = 86;

	public const int TYPE_EQUIP_INFO = 87;

	public const int TYPE_EQUIP_INFO_FROM_TENANT = 88;

	public const int TYPE_EQUIP_INFO_FROM_PRESENT = 89;

	public const int TYPE_TENANT_INFO = 90;

	public const int TYPE_TENANT_ITEMSELECT = 91;

	public const int TYPE_TENANT_ITEMSELECT2 = 92;

	public const int TYPE_TENANT_ANIME_NEW = 93;

	public const int TYPE_TENANT_EQUIPLIST = 94;

	public const int TYPE_TENANT_RESIDENT_LIST = 95;

	public const int TYPE_TENANT_LVUP_ANIME_NEW = 96;

	public const int TYPE_TENANT_FARM_SELECT = 97;

	public const int TYPE_SHOPPING_TOP = 98;

	public const int TYPE_SHOPPING_ITEMSELECT = 99;

	public const int TYPE_SHOPPING_ITEMSELECT2 = 100;

	public const int TYPE_SHOPPING_TENANT = 101;

	public const int TYPE_MEDAL_LIST = 102;

	public const int TYPE_MEDAL_CELEMONY = 103;

	public const int TYPE_MYHOME_TAX = 104;

	public const int TYPE_NEWGAME = 105;

	public const int TYPE_GET_OBJ = 106;

	public const int TYPE_GET_OBJ_FROM_CHARA = 107;

	public const int TYPE_GET_OBJ_FROM_AWARD = 108;

	public const int TYPE_GET_MYHOME = 109;

	public const int TYPE_GETOBJ_EVENT = 110;

	public const int TYPE_TP_LOCKOFF = 111;

	public const int TYPE_TAX_INCOME = 112;

	public const int TYPE_WORLDMAP = 113;

	public const int TYPE_ATTRIBUTE_TEST_ALL = 114;

	public const int TYPE_ATTRIBUTE_TEST_INFO = 115;

	public const int TYPE_ATTRIBUTE_TEST_MULTI = 116;

	public const int TYPE_ATTRIBUTE_TEST_ALL_ELEMENT = 117;

	public const int TYPE_ATTRIBUTE_TEST_INFO_ELEMENT = 118;

	public const int TYPE_ATTRIBUTE_TEST_MULTI_ELEMENT = 119;

	public const int TYPE_ATTRIBUTE_TEST_MULTI_ELEMENT2 = 120;

	public const int TYPE_ATTRIBUTE_ALL = 121;

	public const int TYPE_ATTRIBUTE_ALL_REPORT = 122;

	public const int TYPE_ATTRIBUTE_INFO = 123;

	public const int TYPE_ATTRIBUTE_CELEBRATE = 124;

	public const int TYPE_ATTRIBUTE_CELEBRATE_SLIDE = 125;

	public const int TYPE_ATTRIBUTE_NICKNAME_LIST = 126;

	public const int TYPE_ATTRIBUTE_NICKNAME_INFO = 127;

	public const int TYPE_ATTRIBUTE_TOWN_INFO = 128;

	public const int TYPE_CONTEST_JUDGE = 129;

	public const int TYPE_CONTEST_LIST = 130;

	public const int TYPE_CONTEST_INFO = 131;

	public const int TYPE_CONTEST_ATTRIBUTE_LIST = 132;

	public const int TYPE_CONTEST_ATTRIBUTE_INFO = 133;

	public const int TYPE_CONTEST_PASS = 134;

	public const int TYPE_EVENT_ATTRIBUTEBONUS = 135;

	public const int TYPE_MOVING_START = 136;

	public const int TYPE_MOVING_CHARALIST_SELECTING = 137;

	public const int TYPE_MOVING_CHARALIST_ADD = 138;

	public const int TYPE_MOVING_CHARALIST_REMOVE = 139;

	public const int TYPE_MOVING_NAME = 140;

	public const int TYPE_FADEIN = 141;

	public const int TYPE_FADEOUT = 142;

	public const int TYPE_AREACHARA_LIST = 143;

	public const int TYPE_AREACHARA_INFO = 144;

	public const int TYPE_CHANGE_FORM = 145;

	public const int TYPE_REPORT = 146;

	public const int TYPE_TITLEDICTIONARY_LIST = 147;

	public const int TYPE_TITLEDICTIONARY_INFO = 148;

	public const int TYPE_REVIEW = 149;

	public const int TYPE_SORT_LIST = 150;

	public const int TYPE_MEDAL_NUM_SELECT = 151;

	public const int TYPE_QUEST_SELECT_TEST_ALL = 152;

	public int type_;

	private static readonly int[][] softLabels_;

	public const int MENU_BUILD = 0;

	public const int MENU_ADVENTURE = 1;

	public const int MENU_ACTION = 2;

	public const int MENU_DEVELOP = 3;

	public const int MENU_SHOPPING = 4;

	public const int MENU_INFO = 5;

	public const int MENU_SYSTEM = 6;

	public const int MENU_QUEST = 7;

	public const int MENU_QUEST_QUIT = 8;

	public const int MENU_PRESENT = 9;

	public const int MENU_MONSTER = 10;

	public const int MENU_RANKUP_TOWN = 11;

	public const int MENU_SHOP = 12;

	public const int MENU_ASEVENT = 13;

	public const int MENU_CONTEST = 14;

	public const int MENU_MAGICPOT = 15;

	public const int MENU_INFO_TOWN = 16;

	public const int MENU_INFO_WORLDMAP = 17;

	public const int MENU_INFO_MEMBERLIST = 18;

	public const int MENU_INFO_TENANT_LIST = 19;

	public const int MENU_INFO_ITEMLIST = 20;

	public const int MENU_INFO_EQUIPLIST = 21;

	public const int MENU_INFO_JOBLIST = 22;

	public const int MENU_INFO_TOWN_ATTRIBUTE = 23;

	public const int MENU_INFO_MONSTER_PICTUREBOOK = 24;

	public const int MENU_INFO_NICKNAME_LIST = 25;

	public const int MENU_SAVE = 26;

	public const int MENU_CONFIG = 27;

	public const int MENU_TUTORIAL = 28;

	public const int MENU_RANKING = 29;

	public const int MENU_EXIT = 30;

	public const int MENU_CONTINUE = 31;

	public const int MENU_NEWGAME = 32;

	public const int MENU_DELETE = 33;

	public const int MENU_TITLE = 34;

	public const int MENU_DEBUG = 35;

	public static readonly string[] MENU_STR;

	public const string BUTTONSTR_HAI_IIE = "はい\tいいえ";

	private int scrollValue_;

	public bool untilActiveHide_;

	public int select_;

	public int select2_;

	public int selectOld_;

	private int x_;

	private int y_;

	private int loopCounter_;

	public int frame_;

	public int frame2_;

	private string name_;

	private TextLayout textLay_;

	private int[][] menus_;

	private string[] selectButtons_;

	public int value1_;

	public int value2_;

	public int value3_;

	public int dialogType_;

	private string text_;

	public string[] textAry_;

	private int textIdx_;

	public int eventPage_;

	public int eventId_;

	private int pagesNum_;

	public int page_;

	public int page2_;

	public int humanCharaType_;

	public int[] humanCharaIndex_;

	private new SubForm dialog_;

	private SubForm dialog2_;

	private SubForm subForm_;

	public DelayEvent delayEvent_;

	private string talkArg_;

	private int nextIndex_;

	public Character2 chara_;

	public CharacterData charaData_;

	public Tenant tenant_;

	public TenantData tenantData_;

	public JobData jobData_;

	public QuestData questData_;

	public AttributeData attributeData_;

	public ContestData contestData_;

	public WorldMapData worldMapData_;

	public AreaCharaData areaCharaData_;

	public GuestData guestData_;

	public NickNameData nickNameData_;

	public TitleDictionaryData titleDictionaryData_;

	public int getObjType_;

	public int getObjValue_;

	public int getObjValue2_;

	public int getObjFromDataId_;

	public int presentEva_;

	public string presentMsg_;

	public bool firstMedalList;

	public bool changeName;

	public const int CHARAINFO_CHASE_NG = 0;

	public const int CHARAINFO_CHASE_OK = 1;

	public int charaInfoChase;

	public const int EVENTTYPE_HAPPY = 0;

	public const int EVENTTYPE_SAD = 1;

	public const int EVENTTYPE_RANKUP = 2;

	private int[] eventIds_;

	private string[] eventTexts_;

	private int jingle_;

	private int[] EVENT_HAPPY_ANIME_OY;

	private int[] EVENT_SAD_ANIME_OY;

	private int saveState_;

	private const int NEWS_LINES = 6;

	public int dialogId_;

	public new int result_;

	public int arg1_;

	public int arg2_;

	public int wait_;

	private int inputFig_;

	public const int TALKTYPE_SPCHARA = 0;

	public const int TALKTYPE_CHARA = 1;

	public const int TALKTYPE_MONSTER = 2;

	public const int TALKTYPE_RIDE_CHARA = 3;

	public const int TALKTYPE_RIDE_MONSTER = 4;

	public const int TALKTYPE_LEAD_MONSTER = 5;

	public const int TALKTYPE_GUEST = 6;

	public const int TALKTYPE_CHARACTERS = 7;

	public const int TALKTYPE_SPCHARA_HISHO = -1;

	public const int TALKTYPE_SPCHARA_PRESIDENT = 1;

	public const int TALKTYPE_SPCHARA_PUMPKIN = 2;

	public const int TALKTYPE_SPCHARA_ASSOCIATION = 3;

	public const int TALKTYPE_SPCHARA_TOWNGUIDE = 4;

	public const int TALKTYPE_SPCHARA_WITCH = 5;

	private static readonly int SC_BUILD_TAB_SELECT;

	private static readonly int SC_BUILD_TAB_NOTSELECT;

	private static readonly int SC_BUILD_NAME;

	private static readonly int SC_BUILD_PRICE_BRACK;

	private static readonly int SC_BUILD_PRICE_RED;

	public const int DEF_WSIZE_W1 = 220;

	public const int DEF_WSIZE_H1 = 168;

	public const int DEF_WSIZE_W2 = 110;

	public const int DEF_WSIZE_H2 = 80;

	public const int DEF_WSIZE_W3 = 228;

	public const int DEF_WSIZE_H3 = 181;

	public const int DEF_WSIZE_W4 = 220;

	public const int DEF_WSIZE_H4 = 175;

	public const int DEF_WSIZE_W5 = 170;

	public const int DEF_WSIZE_H5 = 125;

	public const int DEF_WSIZE_W6 = 228;

	public const int DEF_WSIZE_H6 = 176;

	public const int DEF_WSIZE_W7 = 220;

	public const int DEF_WSIZE_H7 = 186;

	public const int DEF_WSIZE_W8 = 220;

	public const int DEF_WSIZE_H8 = 128;

	public const int DEF_WSIZE_W9 = 220;

	public const int DEF_WSIZE_H9 = 135;

	public static readonly string[] TROPHY_NAME;

	public Vector ary1_;

	public Vector ary2_;

	public Vector ary3_;

	public Vector[] arys_;

	public int[] workI_;

	public int[] workI2_;

	public Quest quest_;

	public Tenant dungeon_;

	public ItemData itemData_;

	public WeaponData weaponData_;

	public ArmourData armourData_;

	public AccessoryData accessoryData_;

	public AsEventData asEventData_;

	public MagicPotRecipeData magicPotRecipeData_;

	public MonsterData monsterData_;

	public int twoFaceChara1_;

	public int twoFaceChara2_;

	public int questCommentIndex_;

	public const string HISHOKO_NAME = "町村まち子";

	public const string PUMPKIN_NAME = "ﾊﾟﾝﾌﾟｷﾝ商会";

	public const string AWARD_NAME = "街協会の大臣";

	public const string TOWNGUIDE_NAME = "街ガイド編集長";

	public const string WITCH_NAME = "魔法おばば";

	public const string KUMAX_NAME = "ｸﾏｯｸｽ工務店";

	public const string MEDAL_NAME = "勲章";

	public const string MAGICPOT_NAME = "マジックポット";

	public const int ITEMGETTYPE_MONEY = 0;

	public const int ITEMGETTYPE_TOWNPOINT = 1;

	public const int ITEMGETTYPE_CHARA = 2;

	public const int ITEMGETTYPE_TENANT = 3;

	public const int ITEMGETTYPE_JOB = 4;

	public const int ITEMGETTYPE_WEAPON = 5;

	public const int ITEMGETTYPE_ARMOUR = 6;

	public const int ITEMGETTYPE_ACCESSORY = 7;

	public const int ITEMGETTYPE_ITEM = 8;

	public const int ITEMGETTYPE_TENANTMOVE = 9;

	public const int ITEMGETTYPE_MEDAL = 10;

	public const int ITEMGETTYPE_ASEVENT = 11;

	public const int ITEMGETTYPE_MAX = 12;

	public static readonly string[] ITEMGETTYPE_WORK_NAME;

	public static readonly int[] ITEMGETTYPE_WORK_VALUE;

	public const int EVENTMSG_ANIME_TIME = 45;

	private static int[] EVENTMSG_ANIME;

	public static readonly int[] DEVELWEAPON_ANIME_TIME1;

	public static readonly int[] DEVELWEAPON_ANIME_TIME2_ONE;

	public static readonly int[] MC_ANIME_TIME;

	public static readonly int[] TENANTITEM_ANIME_TIME1;

	public static readonly int[] MANYHUMAN_ANIME;

	public static readonly int[] ADVERTISE_ANIME;

	public static readonly int[] RANKUP_ANIME;

	public static readonly int[] CHARAPUTUP_ANIME_TIME;

	public static readonly int[] CHARAITEM_ANIME_TIME;

	public static readonly int[] CHARAPUTUP_ANIME_TIME_OPEN;

	public static readonly int[] MPOT_ANIME_TIME1;

	private static readonly string[][] INFOTOWN_STR_FRONT;

	public const int ADD_LIST_W = 40;

	public const int ADD_TSIZE = 30;

	public static readonly int[][] DLGSEL_TRECT;

	public int udArrowCnt;

	public const int UPARROW_ADDH = -10;

	public long touchInvalidTime_;

	public static int talkFormSpeed;

	public const int ICON_ITEM = 0;

	public const int ICON_ITEM_AND_BACK = 1;

	public const int ICON_EQUIP_WEAPON = 2;

	public const int ICON_EQUIP_ARMOUR = 3;

	public const int ICON_EQUIP_ACCESSORY = 4;

	public const int ICON_EQUIP_BACK = 5;

	public const int ICON_EQUIP_ROOT = 6;

	public const int ICON_MEDAL = 7;

	public const int ICON_CHARA_BASEPARAM = 8;

	public const int ICON_CHARA_EQUIP_STR = 9;

	public const int ICON_CHARA_EQUIP_PARAM = 10;

	public const int ICON_TENANTINFO = 11;

	public const int ICON_MAGICPOT = 12;

	public const int ICON_ASEVENT16 = 13;

	public const int ICON_QUEST = 14;

	public const int ICON_SEASON = 15;

	public const int ICON_TENANTPARAM = 16;

	public const int ICON_QUEST01 = 17;

	public const int ICON_QUEST02 = 18;

	public const int ICON_RESEARCHP = 19;

	public const int ICON_RANK = 20;

	public const int ICON_MOTIVATION = 21;

	public const int ICONINDEX_EQUIPBACK_EQUIP = 4;

	public const int ICONINDEX_EQUIPBACK_NONE = 5;

	public const int SPCHARA_ID_HISHO2 = 0;

	public const int SPCHARA_ID_PRESIDENT = 1;

	public const int SPCHARA_ID_AWARD = 2;

	public const int SPCHARA_ID_MINI_HISHO = 3;

	public const int SPCHARA_ID_MINI_PRESIDENT = 4;

	public const int SPCHARA_SEB_TATI = 0;

	public const int SPCHARA_SEB_GLAD = 1;

	public const int SPCHARA_SEB_SAD = 2;

	public const int SPCHARA_SEB_PASS = 3;

	public const int SPCHARA_SEB_LEFTMOVE = 4;

	private const int SHOP_HELPMSG_TIME = 20;

	public static string shopMode_helpMsg;

	public static int shopMode_helpMsgCnt;

	public static int shopMode_helpMsgMoney;

	public static int shopMode_helpMsgDataId;

	public static readonly string[] SHOPMODE_HELPMSGS;

	public const string TBMODE_HELPMSG_WELCOME = "いらっしゃいませ";

	public const string TBMODE_HELPMSG_ALLWAYS = "まいどあり!";

	public const int SPPROCTYPE_WALK = 1;

	public const int SPPROCTYPE_APPLAUSE = 2;

	public const int SPPROCTYPE_CHEER = 4;

	public const int SPPROCTYPE_CRY = 8;

	public const int SPPROCTYPE_THINK = 16;

	public const int SPPROCTYPE_GOOD = 32;

	public const int SPPROCTYPE_SPECIAL = 64;

	public const int SPPROCTYPE_CHEER2 = 128;

	public const int SPPROCTYPE_SMILE = 512;

	public const int SPPROCTYPE_CHARA_POSE = 1024;

	public const int SPPROCTYPE_CHARA_DOWN = 2048;

	public const int SPPROCTYPE_CHARA_DAMAGE = 4096;

	public const int SPPROCTYPE_CHARA_CRY2 = 8192;

	public const int SPPROCTYPE_CHARA_GUARD = 16384;

	public const int SPPROCTYPE_CHARA_CHARGE = 32768;

	public const int SPPROCTYPE_FACE_TALK = 1048576;

	public const int SPPROCTYPE_FACE_SMILE = 2097152;

	public const int SPPROCTYPE_FACE_SLEEP = 4194304;

	public const int SPPROCTYPE_FACE_SLEEPMOUTH = 8388608;

	public const int SPPROCTYPE_FACE_SURPRISE = 16777216;

	public const int SPPROCTYPE_NOTDRAW_WEAPON = 33554432;

	public int spProcType_;

	public const int DIALOGTYPE_NORMAL = 0;

	public const int DIALOGTYPE_MONSTER_REMOVE = 1;

	public const int DIALOGTYPE_MONSTER_BREAKUP = 2;

	public const int DIALOGTYPE_3LINE = 3;

	public const int DIALOGTYPE_MONSTER_BEFRIEND1 = 4;

	public const int DIALOGTYPE_MONSTER_BEFRIEND2 = 5;

	public Vector<int>[] buildList_;

	private const int BUILD_CATEGORY_EQUIPMENT = 0;

	private const int BUILD_CATEGORY_SHOP = 1;

	private const int BUILD_CATEGORY_FOODDRINK = 2;

	private const int BUILD_CATEGORY_MAX = 3;

	private static string[] BUILD_CATEGORY_NAME;

	private const int WORKI_BUILD_OLD_PAGE = 0;

	private const int WORKI_BUILD_MAX = 1;

	private static int[] TALKFORM_TEXTLAYOUT_DATA;

	public static int[][] DRAWWINDOW_EDGE;

	private const int TALKBOX_EDGE_BTM = 0;

	private const int TALKBOX_EDGE_BTM2 = 1;

	private const int TALKBOX_EDGE_LEFT = 2;

	public const int WINDOWCHARA_SEB_TATI = 0;

	public const int WINDOWCHARA_SEB_WALK = 1;

	public const int WINDOWCHARA_SEB_GLAD_FRONT = 2;

	public const int WINDOWCHARA_SEB_APPLAUSE = 3;

	public const int WINDOWCHARA_SEB_CHEER = 4;

	public const int WINDOWCHARA_SEB_CHEER2 = 5;

	public const int WINDOWCHARA_SEB_GOOD = 6;

	public const int WINDOWCHARA_SEB_CRY = 7;

	public const int WINDOWCHARA_SEB_SPECIAL = 8;

	public const int WINDOWCHARA_SEB_PASS = 9;

	public const int WINDOWCHARA_SEB_THINK = 10;

	public const int WINDOWCHARA_SEB_SMILE = 11;

	public const int WINDOWCHARAID_HISHOKO = 0;

	public const int WINDOWCHARAID_PRESIDENT = 1;

	public const int WINDOWCHARAID_ASSOCIATION = 2;

	public const int WINDOWCHARAID_TOWNGUIDE = 3;

	public const int WINDOWCHARAID_PUMPKIN = 4;

	public const int WINDOWCHARAID_WITCH = 5;

	public const float AREA_POSX_L = 0f;

	public const float AREA_POSX_R = 661f;

	public const float AREA_DISP_W = 180f;

	public const float AREA_CAMERA_MOVE_V = 5f;

	public float AREA_POSX;

	public float AREA_POSX_MOVE;

	public int AREA_MOVE_CNT;

	public int AREA_MOVE_TIME;

	public float AREA_CAMERA_VX;

	public int AREA_POS_INDEX;

	public int AREA_POS_INDEX_OLD;

	public static readonly int[][] AREA_POS;

	public static readonly int[] AREA_CLOUD_V;

	public static readonly int[] AREA_CLOUD_OY;

	public const float AREA_CLOUD_L = -35f;

	public const float AREA_CLOUD_R = 661f;

	public float[] AREA_CLOUD_POS;

	private static int WORLDMAP_OPENEFF_TIME;

	public static int[][] WORLDMAP_OPEN_ANIME;

	private const int WORLDMAP_OPEN_ANIME_ARYIDX_TIME = 0;

	private const int WORLDMAP_OPEN_ANIME_ARYIDX_CURSOR = 1;

	private const int WORLDMAP_OPEN_ANIME_ARYIDX_SHORTCUT = 2;

	private const int WORLDMAP_OPEN_ANIME_IDX_00_FADEIN = 0;

	private const int WORLDMAP_OPEN_ANIME_IDX_01_AREA_NOW = 1;

	private const int WORLDMAP_OPEN_ANIME_IDX_02_MOVE = 2;

	private const int WORLDMAP_OPEN_ANIME_IDX_03_AREA_NEW = 3;

	private const int WORLDMAP_OPEN_ANIME_IDX_04_EFFECT = 4;

	private const int WORLDMAP_OPEN_ANIME_IDX_05_WAIT = 5;

	private const int WORLDMAP_OPEN_ANIME_IDX_06_FADEOUT = 6;

	private const int WORKI_QUESTGATHERANIME_PRESIDENT_STATE = 0;

	private const int WORKI_QUESTGATHERANIME_PRESIDENT_STATECNT = 1;

	private const int WORKI_QUESTGATHERANIME_MAX = 2;

	private const int QUESTGATHERANIME_STATE_NONE = 0;

	private const int QUESTGATHERANIME_STATE_CHEER = 1;

	private static int[] QUESTGATHERANIME_PRESIDENT_ANIME;

	public const int DUNGEONGATHER_ANIME_TIME_MIN = 100;

	public const int DUNGEONGATHER_ANIME_TIME_MAX = 200;

	public static readonly int[] DUNGEONGATHER_ANIME;

	public static int DUNGEONGATHER_ANIME_TIME;

	public static int DUNGEONGATHER_ANIME_END;

	public static int dungen_nameCnt;

	public static int dungen_listCnt;

	public const int DUNGEON_NAMETIME = 10;

	private const int BASE_LISTNUM = 6;

	private static readonly int[] QUESTSTART_AID;

	private static readonly int[] QUESTSTART_ANIME_TIME;

	public static readonly int[] QUESTCONTINUE_ANIME_TIME;

	private const int QUESTSTART_DATAINDEX_DATATYPE = 0;

	private const int QUESTSTART_DATAINDEX_DATAID = 1;

	private const int QUESTSTART_DATAINDEX_MAX = 2;

	private const int QUESTSTART_DATATYPE_CHARA = 0;

	private const int QUESTSTART_DATATYPE_PRESIDENT = 1;

	private static int WORKI_QUESTFINISH_JINGLE;

	private static int WORKI_QUESTFINISH_MAX;

	private static readonly int[] PRESENT_PAGE_ICONINDEX;

	private static readonly string[] PRESENT_PAGE_NAME;

	private static readonly int[] PRESENT_ANIME_P1;

	private const int PRESENT_ANIMEINDEX_P1_00_WAIT = 0;

	private const int PRESENT_ANIMEINDEX_P1_001_GIVEFUKIDASHI = 1;

	private const int PRESENT_ANIMEINDEX_P1_01_GIVE = 2;

	private const int PRESENT_ANIMEINDEX_P1_02_RECEIVE = 3;

	private const int PRESENT_ANIMEINDEX_P1_03_WAIT = 4;

	private const int PRESENT_ANIMEINDEX_P1_04_OPEN = 5;

	private const int PRESENT_ANIMEINDEX_P1_05_WAIT = 6;

	public static readonly int[] PRESENT_ANIME_P2;

	public const int PRESENT_ANIMEINDEX_P2_00_WAIT = 0;

	public const int PRESENT_ANIMEINDEX_P2_01_EFF = 1;

	public const int PRESENT_ANIMEINDEX_P2_02_WAIT = 2;

	public const int PRESENT_ANIMEINDEX_P2_03_CNTANIME = 3;

	public const int PRESENT_ANIMEINDEX_P2_04_WAIT = 4;

	private const int MOVING_CHARA_MAX = 3;

	public static readonly int[] PRESENTPARAMUP_ANIME_TIME;

	private const int PRESENTPARAMUP_ANIMEINDEX_00_WAIT = 0;

	private const int PRESENTPARAMUP_ANIMEINDEX_01_JUMPEFF = 1;

	private const int PRESENTPARAMUP_ANIMEINDEX_02_WAIT = 2;

	private const int PRESENTPARAMUP_ANIMEINDEX_03_CNTANIME = 3;

	private const int PRESENTPARAMUP_ANIMEINDEX_04_WAIT = 4;

	private const int WORKI_CHARAINFO_OLD_SCROLLVALUE = 0;

	private const int WORKI_CHARAINFO_OLD_PAGE = 1;

	private const int WORKI_CHARAINFO_MAX = 2;

	public const bool IS_DIRECTBUTTON = true;

	private const int CHARAINFO_MAGIC_ELEMENTNUM = 5;

	public const int CHARADIRECT_ID_JOBCHANGE = 0;

	public const int CHARADIRECT_ID_TOWNATTRIBUTE = 1;

	public const int CHARADIRECT_ID_NAMECHANGE = 2;

	public const int CHARADIRECT_ID_MAX = 3;

	public const int CHARADIRECT_ID_PRESENT = 99;

	public const int WORKI_FIRST_SELECT = 0;

	public const int WORKI_SELECT_OLD = 1;

	public const int WORKI_MAX = 2;

	public static string[] CHARADIRECT_NAME;

	private static string[] CHARADIRECT_BTMEXPLAIN;

	private const int TENANTINFO_LISTNUM = 8;

	private static readonly int[] TENANTITEM_ANIME_P1;

	private const int TENANTITEM_ANIMEINDEX_P1_00_WAIT = 0;

	private const int TENANTITEM_ANIMEINDEX_P1_01_THROUGH1 = 1;

	private const int TENANTITEM_ANIMEINDEX_P1_02_THROUGH2 = 2;

	private const int TENANTITEM_ANIMEINDEX_P1_03_WAIT = 3;

	public static readonly int[] TENANTITEM_ANIME_P2;

	private const int TENANTITEM_ANIMEINDEX_P2_00_WAIT = 0;

	private const int TENANTITEM_ANIMEINDEX_P2_001_COMBI = 1;

	private const int TENANTITEM_ANIMEINDEX_P2_002_WAIT = 2;

	private const int TENANTITEM_ANIMEINDEX_P2_01_EFF = 3;

	private const int TENANTITEM_ANIMEINDEX_P2_02_WAIT = 4;

	private const int TENANTITEM_ANIMEINDEX_P2_03_CNTANIME = 5;

	private const int TENANTITEM_ANIMEINDEX_P2_04_WAIT = 6;

	private const int WORKI_TENANTITEMANIME_SKIPOK = 0;

	private const int WORKI_TENANTITEMANIME_MAX = 1;

	private const int WORKI_MEMBERITEMSELECT2_VALUE = 0;

	private const int WORKI_MEMBERITEMSELECT2_MAX = 1;

	private static readonly int[] TENANTLVUP_ANIME_P1;

	private const int TENANTLVUP_ANIMEINDEX_P1_00_WAIT = 0;

	private const int TENANTLVUP_ANIMEINDEX_P1_01_SCROLL = 1;

	private const int TENANTLVUP_ANIMEINDEX_P1_02_WAIT = 2;

	private const int WORKI_FARMSELECT_VALUE = 0;

	private const int WORKI_FARMSELECT_MAX = 1;

	private const int WORK_MONSTERINFO_OLDPAGE = 0;

	private const int WORK_MONSTERINFO_MAX = 1;

	public static readonly int[] TOWNRANKUP_ANIME1;

	private const int TOWNRANKUP_ANIME1_IDX_00_WAIT = 0;

	private const int TOWNRANKUP_ANIME1_IDX_01_SEND = 1;

	private const int TOWNRANKUP_ANIME1_IDX_02_RECEIVE = 2;

	private const int TOWNRANKUP_ANIME1_IDX_03_GLAD = 3;

	private const int TOWNRANKUP_ANIME1_IDX_04_WAIT = 4;

	public static readonly int[] TOWNRANKUP_ANIME3;

	private const int TOWNRANKUP_ANIME3_IDX_00_WAIT = 0;

	private const int TOWNRANKUP_ANIME3_IDX_01_WALK = 1;

	private const int TOWNRANKUP_ANIME3_IDX_02_WAIT = 2;

	private const int TOWNRANKUP_ANIME3_IDX_03_CARRY = 3;

	private const int TOWNRANKUP_ANIME3_IDX_04_WAIT = 4;

	public static readonly int[][] TOWNRANKUP_ANIME_ALL;

	private const int TOWNRANKUP_ANIMEALL_PAGE_00_SEND = 0;

	private const int TOWNRANKUP_ANIMEALL_PAGE_01_WAIT = 1;

	private const int TOWNRANKUP_ANIMEALL_PAGE_02_CARRY = 2;

	public static readonly int[] TOWNRANKUP_CARRYTIME;

	public static readonly int[] TOWNRANKUP_CARRYPY;

	public const int TRCX = 137;

	public const int TRCY = 110;

	public const int TRW = 12;

	public const int TRH1 = 13;

	public const int TRH2 = 5;

	public const int TR_DIS = 150;

	public static readonly int[] TROLDER;

	public static readonly int[][] TOWNRANKUP_POS;

	private const int WORKI_TOWNRANKUPANIME_CONFETTI_CNT = 0;

	private const int WORKI_TOWNRANKUPANIME_MAX = 1;

	public const int EVENT_GLAD_TIME = 14;

	public const int EVENT_GLAD_H = 3;

	public static int[] EVENT_GLAD_ANIME;

	public static readonly int[] GETMYHOME_ANIME1;

	private const int WORKI_SHOP_ITEMSELECT_CUSRORCNT = 0;

	private const int WORKI_SHOP_ITEMSELECT_OLD_SELECT = 1;

	private const int WORKI_SHOP_ITEMSELECT_MAX = 2;

	private const int SHOPPINGTYPE_BUY = 0;

	private const int SHOPPINGTYPE_BUY_DIA = 1;

	private const int SHOPPINGTYPE_SELL = 2;

	private static Vector<CharacterData> asEventCharaDataList;

	public static readonly int[] ASEVENT_ANIME_TIME;

	private const int ASEVENT_ANIMEINDEX_00_WAIT = 0;

	private const int ASEVENT_ANIMEINDEX_005_METER = 1;

	private const int ASEVENT_ANIMEINDEX_01_WAIT = 2;

	private const int ASEVENT_ANIMEINDEX_02_SCROLL = 3;

	private const int ASEVENT_ANIMEINDEX_03_WAIT = 4;

	private static int magicPotCharaDataId;

	private const int MAGICPOT_RECIPESELECT_DISPNUM = 5;

	private const int WORKI_RECIPESELECT_DRAWMODE = 0;

	private const int WORKI_RECIPESELECT_PAGE_OLD = 1;

	private const int WORKI_RECIPESELECT_MAX = 2;

	private static Vector<MagicPotRecipeData> work_unFindRecipeDataList;

	private static Vector<MagicPotRecipeData> work_unFindRecipeDataList2;

	private static readonly int[] MAGICPOT_ANIME_P1;

	private const int MAGICPOT_ANIMEINDEX_P1_00_WAIT = 0;

	private const int MAGICPOT_ANIMEINDEX_P1_01_THROUGH1 = 1;

	private const int MAGICPOT_ANIMEINDEX_P1_02_THROUGH2 = 2;

	private const int MAGICPOT_ANIMEINDEX_P1_03_WAIT = 3;

	public static readonly int[] MAGICPOT_ANIME_P2;

	private const int MAGICPOT_ANIMEINDEX_P2_00_WAIT = 0;

	private const int MAGICPOT_ANIMEINDEX_P2_001_COMBI = 1;

	private const int MAGICPOT_ANIMEINDEX_P2_002_WAIT = 2;

	private const int MAGICPOT_ANIMEINDEX_P2_01_EFF = 3;

	private const int MAGICPOT_ANIMEINDEX_P2_02_WAIT = 4;

	private const int MAGICPOT_ANIMEINDEX_P2_03_CNTANIME = 5;

	private const int MAGICPOT_ANIMEINDEX_P2_04_WAIT = 6;

	private const int WORKI_MAGICPOTANIME_SKIPOK = 0;

	private const int WORKI_MAGICPOTANIME_MAX = 1;

	private const int INFOTOWN_PAGE_TOWN = 0;

	private const int INFOTOWN_PAGE_ATTRIBUTE_NICKNAME = 1;

	private const int INFOTOWN_PAGE_ATTRIBUTE_LIST = 2;

	private const int INFOTOWN_PAGE_MAX = 3;

	private const int WORKI_INFOTOWN_PARAM00 = 0;

	private const int WORKI_INFOTOWN_PAGE_OLD = 12;

	private const int WORKI_INFOTOWN_PARAMMAX = 13;

	private static string[] INFOTOWN_ELEMENT_NAME;

	private static int[] INFOTOWN_ELEMENT_ICONSEBF;

	internal const int CONFIG_QUALITY = 0;

	internal const int CONFIG_SPEED = 1;

	internal const int CONFIG_ORIENTATION = 2;

	internal const int CONFIG_AUTOEQUIP = 3;

	internal const int CONFIG_USERGENDER = 4;

	internal const int CONFIG_BGM = 5;

	internal const int CONFIG_SE = 6;

	internal const int CONFIG_MAX = 7;

	internal static readonly string[] CONFIG_NAMES;

	internal static readonly string[][] CONFIG_VALUE_NAMES;

	internal static readonly int[] CONFIG_VALUES;

	internal static readonly bool[] CONFIG_VALUE_REVERSE;

	internal static readonly int[] CONFIG_VALUE_MAX;

	internal static readonly string[] CONFIG_EXPLAIN;

	private const int MANUAL_TEXTLAY_W = 174;

	private const int MANUAL_TEXTLAY_H = 138;

	private const int MANUAL_ADDSIZEW_EN = 8;

	private static bool test_initAttribute;

	private static int[] ATTRIBUTE_REPORT_ANIME_SLIDE;

	private const int WORKI_ATTRIBUTE_REPORT_SUMSCORE = 0;

	private const int WORKI_ATTRIBUTE_REPORT_RANK = 1;

	private const int WORKI_ATTRIBUTE_REPORT_MAX = 2;

	private static readonly int[] ATTRIBUTE_REPORT_ANIME;

	private const int ATTRIBUTE_REPORT_ANIMEINDEX_00_WAIT = 0;

	private const int ATTRIBUTE_REPORT_ANIMEINDEX_01_SLIDE = 1;

	private const int ATTRIBUTE_REPORT_ANIMEINDEX_02_WAIT = 2;

	private const int ATTRIBUTE_REPORT_ANIMEINDEX_03_RANKWAIT = 3;

	public int[] anime_;

	public const int ANIME_STATE = 0;

	public const int ANIME_STATECNT = 1;

	public const int ANIME_STEP = 2;

	public const int ANIME_STEPCNT = 3;

	public const int ANIME_EFFECT1 = 4;

	public const int ANIME_VALUE1 = 5;

	public const int ANIME_VALUE2 = 6;

	public const int ANIME_VALUE3 = 7;

	public const int ANIME_VALUE4 = 8;

	public const int ANIME_MAX = 9;

	private const int RANKUKPANIME_PAGE_NONE = 0;

	private const int RANKUKPANIME_PAGE_INFO = 1;

	private const int RANKUKPANIME_PAGE_ATTRIBUTE = 2;

	private const int RANKUKPANIME_PAGE_RESULT = 3;

	private const int RANKUPANIME_INDEX_00_FADEIN = 0;

	private const int RANKUPANIME_INDEX_01_ENTRY_TOP2 = 1;

	private const int RANKUPANIME_INDEX_01_ENTRY_TOP3 = 2;

	private const int RANKUPANIME_INDEX_01_ENTRY_TOP4 = 3;

	private const int RANKUPANIME_INDEX_02_INFO_INTRODUCE = 4;

	private const int RANKUPANIME_INDEX_03_INFO_INFO = 5;

	private const int RANKUPANIME_INDEX_04_INFO_SCORE = 6;

	private const int RANKUPANIME_INDEX_06_JUDGE1 = 7;

	private const int RANKUPANIME_INDEX_06_JUDGE2 = 8;

	private const int RANKUPANIME_INDEX_07_VICTORY = 9;

	private const int RANKUPANIME_INDEX_07_VICTORY2 = 10;

	private const int RANKUPANIME_INDEX_08_FADEOUT = 11;

	private const int RANKUPANIME_INDEX_08_FADEOUT2 = 12;

	private static readonly int[][] RANKUPANIME_DATA;

	private const int RANKUPANIME_DATAIDX_TIME = 0;

	private const int RANKUPANIME_DATAIDX_KEYSTOP = 1;

	private const int RANKUPANIME_DATAIDX_SKIP = 2;

	private const int RANKUPANIME_DATAIDX_DRAWPAGE = 3;

	private static readonly string[] RANKUPANIME_BTMCOMMENT;

	private static int[][] RANKUPJUDGE_FIREWORK_ANIME;

	private const int RANKUPJUDGE_FIREWORK_INDEX_X = 0;

	private const int RANKUPJUDGE_FIREWORK_INDEX_Y = 1;

	private const int RANKUPJUDGE_FIREWORK_INDEX_TIME = 2;

	private const int RANKUPJUDGE_FIREWORK_LOOPWAIT = 50;

	private const int RANKUPJUDGE_SCORE_WAIT = 15;

	public const int BA_ACT = 0;

	public const int BA_SEB = 1;

	public const int BA_DIRECT = 2;

	public const int BA_FROM_X = 3;

	public const int BA_TO_X = 4;

	public const int BA_TIME = 5;

	public const int BANIME_ACT_WAIT = 0;

	public const int BANIME_ACT_MOVE = 1;

	public const int BANIME_ACT_JAMP = 2;

	public const int BANIME_PX_LEFT = 74;

	public const int BANIME_PX_CENTER = 120;

	public const int BANIME_PX_RIGHT = 166;

	public const int BANIME_TIME_WAIT = 5;

	public const int BANIME_TIME_MOVE = 12;

	public const int BANIME_TIME_JAMP = 12;

	public const int BANIME_DIS_JAMP = 8;

	public static readonly int[][] BOSS_ANIME_DATA;

	public const int MA_PX = 0;

	public const int MA_GOAL_PX = 1;

	public const int MA_DIRECT = 2;

	public const int MA_CNT = 3;

	public const int MA_TIME = 4;

	public const int MA_AREA_LEFT = 5;

	public const int MA_AREA_RIGHT = 6;

	public const int MA_STATE = 7;

	public const int MA_VX = 8;

	public const int MA_MAX = 9;

	public const int MA_START_LEFT = 2000;

	public const int MA_START_RIGHT = 22000;

	public const int MA_VX_MIN = 30;

	public const int MA_VX_MAX = 200;

	public const int MA_STATE_WAIT_NOTDISP = 0;

	public const int MA_STATE_WAIT = 1;

	public const int MA_STATE_MOVE = 2;

	public const int MA_AREA_LEN = 6000;

	public const int MA_WAIT_MIN = 5;

	public const int MA_WAIT_MAX = 60;

	public static int[][] ma_data;

	public static readonly int[] JOBCHANGE_ANIME_P1;

	private const int WORKI_JOBCHANGE_CHANGEJOB = 0;

	private const int WORKI_JOBCHANGE_MAX = 1;

	public static readonly string[] JOBCHANGE_FUKIDASHIS;

	public static readonly int[] MONSTERBECOMMEMBER_P3_AID;

	public static readonly int[] MONSTERBECOMMEMBER_P3_ANIME_TIME;

	public static readonly int[] MONSTERBECOMMEMBER_P1_ANIME_TIME;

	public static readonly int[] MONSTERBECOMMEMBER_P3_NOTMEMBER_ANIME;

	private const int MONSTERBECOMEMEMBER_ID_P1 = 0;

	private const int MONSTERBECOMEMEMBER_ID_P2 = 1;

	private const int MONSTERBECOMEMEMBER_ID_P3 = 2;

	private const int WORKI_MONSTERBECOMEMEMEBER_MEMBER = 0;

	private const int WORKI_MONSTERBECOMEMEMEBER_JUMPCNT = 1;

	private const int WORKI_MONSTERBECOMEMEMEBER_MAX = 2;

	private const int MONSTER_REVENGE_LVUPNUM = 3;

	private static int WORKI_MONSTERNEWAPPEAR_JINGLE;

	private static int WORKI_MONSTERNEWAPPEAR_MAX;

	public const int WORKI_M_FIRST_SELECT = 0;

	public const int WORKI_M_SELECT_OLD = 1;

	public const int WORKI_M_MAX = 2;

	public const int MONSTERDIRECT_ID_REMOVE = 0;

	public const int MONSTERDIRECT_ID_TOWNATTRIBUTE = 1;

	public const int MONSTERDIRECT_ID_NAMECHANGE = 2;

	public const int MONSTERDIRECT_ID_BREAK_UP = 3;

	public const int MONSTERDIRECT_ID_RIDE_ADMIT = 4;

	public const int MONSTERDIRECT_ID_MAX = 5;

	public static string[] MONSTERDIRECT_NAME;

	private static string[] MONSTERDIRECT_BTMEXPLAIN;

	private static int[] MONSTERDIRECT_IDARY1;

	private static int[] MONSTERDIRECT_IDARY2;

	private static int[] work_infoFriendDirectElementList;

	private const int MONSTERSETCARALIST_REMOVEID = -1;

	private bool monsterSelectTalk;

	private static readonly int[] MONSTER_BEPARTNER_JUMPANIME;

	public static readonly int[] MONSTER_BEPARTNER_P0_ANIME;

	private const int MONSTER_BEPARTNER_ANIMEINDEX_P0_00_WAIT = 0;

	private const int MONSTER_BEPARTNER_ANIMEINDEX_P0_01_CHARA_CHEER = 1;

	private const int MONSTER_BEPARTNER_ANIMEINDEX_P0_02_CHARA_FUKIDASHI = 2;

	private const int MONSTER_BEPARTNER_ANIMEINDEX_P0_03_WAIT = 3;

	private const int MONSTER_BEPARTNER_ANIMEINDEX_P0_04_MONSTER_CHEER = 4;

	private const int MONSTER_BEPARTNER_ANIMEINDEX_P0_05_MONSTER_FUKIDASHI = 5;

	private const int MONSTER_BEPARTNER_ANIMEINDEX_P0_06_WAIT = 6;

	private const int MONSTER_BEPARTNER_ANIMEINDEX_P0_07_MOVE = 7;

	private const int MONSTER_BEPARTNER_ANIMEINDEX_P0_08_WAIT = 8;

	public static readonly int[] MONSTER_BEPARTNER_P1_ANIME;

	private const int MONSTER_BEPARTNER_PAGE_0_ANIME = 0;

	private const int MONSTER_BEPARTNER_PAGE_1_STR = 1;

	private const int MONSTER_BEPARTNER_PAGE_2_MENTALUP = 2;

	private const int WORKI_MONSTER_BEPARTNER_AFTERFUKIDASHI_CNT = 0;

	private const int WORKI_MONSTER_BEPARTNER_MAX = 1;

	private const int WORKI_MONSTER_BEPARTNER_MOVEX = 20;

	public static readonly int[] MONSTER_BEFRIEND_P0_ANIME;

	private const int MONSTER_BEFRIEND_ANIMEINDEX_P0_00_WAIT = 0;

	private const int MONSTER_BEFRIEND_ANIMEINDEX_P0_01_MOVE = 1;

	private const int MONSTER_BEFRIEND_ANIMEINDEX_P0_02_WAIT = 2;

	private const int MONSTER_BEFRIEND_ANIMEINDEX_P0_03_RIGHTDIRECT = 3;

	private const int MONSTER_BEFRIEND_ANIMEINDEX_P0_04_JUMP = 4;

	private const int MONSTER_BEFRIEND_ANIMEINDEX_P0_05_WAIT = 5;

	public static readonly int[] MONSTER_BEFRIEND_P1_ANIME;

	private const int MONSTER_BEFRIEND_PAGE_0_ANIME = 0;

	private const int MONSTER_BEFRIEND_PAGE_1_STR = 1;

	private const int MONSTER_BEFRIEND_PAGE_2_MENTALUP = 2;

	private const int WORKI_MONSTER_BEFRIEND_AFTERFUKIDASHI_CNT = 0;

	private const int WORKI_MONSTER_BEFRIEND_MAX = 1;

	private const int WORKI_MONSTER_BEFRIEND_MOVEX_CHARA = 5;

	private const int WORKI_MONSTER_BEFRIEND_MOVEX_MONSTER = 35;

	private const int WORKI_MONSTERANIME_LVUP = 0;

	private const int WORKI_MONSTERANIME_LVUPCNT = 1;

	private const int WORKI_MONSTERANIME_SKIPOK = 2;

	private const int WORKI_MONSTERANIME_MAX = 3;

	private const int WORKI_BECOMMEMBER_CHANGENAME_ISCHANGE = 0;

	private const int WORKI_BECOMMEMBER_CHANGENAME_MAX = 1;

	public const int ANIME_GETOBJEVENT_00_WAIT = 0;

	public const int ANIME_GETOBJEVENT_01_CHARAJUMP = 1;

	public const int ANIME_GETOBJEVENT_02_WAIT = 2;

	public const int ANIME_GETOBJEVENT_03_FUKIDASHI = 3;

	public const int ANIME_GETOBJEVENT_04_WAIT = 4;

	public const int ANIME_GETOBJEVENT_05_EFF = 5;

	public const int ANIME_GETOBJEVENT_06_WAIT = 6;

	public const int ANIME_GETOBJEVENT_07_SCROLL = 7;

	public const int ANIME_GETOBJEVENT_08_WAIT = 8;

	public static int[] ANIME_GETOBJEVENT_CHARAJUMP_ANIME;

	public static int ANIME_GETOBJEVENT_CHARAJUMP_DIS;

	public static int[] ANIME_GETOBJEVENT_TIME;

	public const int ANIME_GETOBJEVENT2_00_WAIT = 0;

	public const int ANIME_GETOBJEVENT2_01_EFFECT = 1;

	public const int ANIME_GETOBJEVENT2_02_WAIT = 2;

	public const int ANIME_GETOBJEVENT2_03_SCROLL = 3;

	public const int ANIME_GETOBJEVENT2_04_WAIT = 4;

	public static int[] ANIME_GETOBJEVENT2_TIME;

	public const int WORKI_GETOBJEVENT_TYPE = 0;

	public const int WORKI_GETOBJEVENT_PRIZE_TYPE = 1;

	public const int WORKI_GETOBJEVENT_PRIZE_VALUE1 = 2;

	public const int WORKI_GETOBJEVENT_PRIZE_VALUE2 = 3;

	public const int WORKI_GETOBJEVENT_CHARA_TYPE = 4;

	public const int WORKI_GETOBJEVENT_CHARA_VALUE1 = 5;

	public const int WORKI_GETOBJEVENT_CHARA_VALUE2 = 6;

	public const int WORKI_GETOBJEVENT_MAX = 7;

	public const int ANIME_GETOBJEVENT_TYPE_PRESENT_FROMCHARA = 0;

	public const int ANIME_GETOBJEVENT_TYPE_PRESENT_NOTCHARA = 1;

	public const int ANIME_GETOBJEVENT_PRIZETYPE_ITEM = 0;

	public const int ANIME_GETOBJEVENT_PRIZETYPE_TENANT = 1;

	public const int ANIME_GETOBJEVENT_PRIZETYPE_GUEST = 2;

	public const int ANIME_GETOBJEVENT_PRIZETYPE_EXTEND = 3;

	public const int ANIME_GETOBJEVENT_PRIZETYPE_TENANTMOVE = 4;

	public const int ANIME_GETOBJEVENT_PRIZETYPE_MONEY = 5;

	public const int ANIME_GETOBJEVENT_PRIZETYPE_ITEM_MULTI = 6;

	public const int ANIME_GETOBJEVENT_PRIZETYPE_PLAYER = 7;

	public const int ANIME_GETOBJEVENT_PRIZETYPE_RP_TOWNPOINT = 8;

	public const int ANIME_GETOBJEVENT_PRIZETYPE_RP_DIAMOND = 9;

	public const int ANIME_GETOBJEVENT_PRIZETYPE_ASEVENT = 10;

	public const int ANIME_GETOBJEVENT_PRIZETYPE_MEDAL = 11;

	public const int ANIME_GETOBJEVENT_PRIZETYPE_WEAPON = 12;

	public const int ANIME_GETOBJEVENT_PRIZETYPE_ARMOUR = 13;

	public const int ANIME_GETOBJEVENT_PRIZETYPE_ACCESSORY = 14;

	public const int ANIME_GETOBJEVENT_PRIZETYPE_TENANTBUY = 15;

	public const int ANIME_GETOBJEVENT_PRIZETYPE_JOB = 16;

	public const int ANIME_GETOBJEVENT_PRIZETYPE_JOB2 = 17;

	public const int ANIME_GETOBJEVENT_PRIZETYPE_ASEVENT_MAGICKNOWLEDGE = 18;

	public const int ANIME_GETOBJEVENT_PRIZETYPE_MYHOMETAX = 19;

	public const int ANIME_GETOBJEVENT_CHARATYPE_CHARA = 0;

	public const int ANIME_GETOBJEVENT_CHARATYPE_CHARACTERS = 1;

	public const int ANIME_GETOBJEVENT_CHARATYPE_GUEST = 2;

	public const int ANIME_GETOBJEVENT_CHARATYPE_ASSOCIATION = 3;

	public const int ANIME_GETOBJEVENT_CHARATYPE_TOWNGUIDE = 4;

	public const int ANIME_GETOBJEVENT_CHARATYPE_PUMPKIN = 5;

	public const int ANIME_GETOBJEVENT_CHARATYPE_KUMAX = 6;

	public const int ANIME_GETOBJEVENT_CHARATYPE_HISHOKO_PRESIDENT = 7;

	public const int ANIME_GETOBJEVENT_CHARATYPE_SURROUNDAREA = 8;

	public const int ANIME_GETOBJEVENT_CHARATYPE_CONTEST = 9;

	public const int ANIME_GETOBJEVENT_CHARATYPE_COOKTEACHER = 10;

	private static int[] EVENT_BACKMINI_CLIPDATA;

	public static Vector effect_;

	public const int EFID_WIN_KIRAN_EFF_SE = 0;

	public const int EFID_FIREWORK_RISE = 1;

	public const int EFID_FIREWORK_EXPLOSION = 2;

	public const int EFID_ICON_MOVE_PARABOLA = 3;

	public static readonly int[][] EFFECT_DATA;

	public const int ED_TYPE = 0;

	public const int ED_DIS = 1;

	public const int ED_TIME = 2;

	public const int ED_END = 3;

	public const int EFTYPE_ANIME = 0;

	public const int EFTYPE_MOVE_UP = 1;

	public bool isDrawEffect_;

	private const int CONTEST_LISTNUM = 3;

	private const int TYPE_CONTESTINFO_SELECT_MAX = 4;

	private const int WORKI_CONTEST_ATTRIBUTELIST_EVA00 = 0;

	private const int WORKI_CONTEST_ATTRIBUTELIST_EVA01 = 1;

	private const int WORKI_CONTEST_ATTRIBUTELIST_EVA02 = 2;

	private const int WORKI_CONTEST_ATTRIBUTELIST_EVA03 = 3;

	private const int WORKI_CONTEST_ATTRIBUTELIST_MINDATA = 4;

	private const int WORKI_CONTEST_ATTRIBUTELIST_MINVALUE = 5;

	private const int WORKI_CONTEST_ATTRIBUTELIST_MAX = 6;

	private const int CONTESTPASS_ADD_TOWNPOPULAR = 30;

	public const int CAMERAMOVE_TYPE_MA = 0;

	public const int CAMERAMOVE_TYPE_MAA = 1;

	public const int CAMERAMOVE_TYPE_DUNGEON = 2;

	public const int CAMERAMOVE_TYPE_SELECTQUEST = 3;

	public const int CAMERAMOVE_TYPE_CONTESTJUDGE = 4;

	private const int NEWGAME_SELECT_00_TOWNAME = 0;

	private const int NEWGAME_SELECT_01_USERGENDER = 1;

	private const int NEWGAME_SELECT_02_CHARAGENDER = 2;

	private const int NEWGAME_SELECT_03_CHARANAME = 3;

	private const int NEWGAME_SELECT_04_GAMESTART = 4;

	private const int NEWGAME_SELECT_MAX = 5;

	private const int NEWGAME_FUKIDASHI_TIME = 30;

	private static int[] NEWGAME_CHEER_ANIME;

	private const int WORKI_NEWGAME_FUKIDASI_CNT1 = 0;

	private const int WORKI_NEWGAME_FUKIDASI_CNT2 = 1;

	private const int WORKI_NEWGAME_MAX = 2;

	private static int[] NEWGAME_PAGE1_ANIME;

	private bool newGame_changeName;

	private const int WORKI_MOVINGNAME_CHANGENAME = 0;

	private const int WORKI_MOVINGNAME_MAX = 1;

	private const string AREACHARAINFO_TITLE_STR = "街に訪れる条件";

	private const int WORKI_AREACHARAINFO_EVA00 = 0;

	private const int WORKI_AREACHARAINFO_EVA01 = 1;

	private const int WORKI_AREACHARAINFO_EVA02 = 2;

	private const int WORKI_AREACHARAINFO_EVA03 = 3;

	private const int WORKI_AREACHARAINFO_MINDATA = 4;

	private const int WORKI_AREACHARAINFO_MINVALUE = 5;

	private const int WORKI_AREACHARAINFO_OLDPAGE = 6;

	private const int WORKI_AREACHARAINFO_MAX = 7;

	private const int EFFECT_NUM = 2;

	private const int EFFECT_WAIT = 3;

	private const int EFFECT_TIME = 10;

	private static int[] EFFECT_ALPHA;

	private static float[] EFFECT_SCALE;

	private static Vector menuAbleList;

	public int reportId_;

	public const int REPORTID_WORK1_JUMPANIME = 0;

	public const int REPORTID_MAGICPOT_EXCHANGE = 1;

	public const int REPORTID_MAGICPOT_WEAPON = 2;

	public const int REPORTID_BE_FRIENDMONSTER = 3;

	public const int REPORTID_GET_TITLEDICTIONARY = 4;

	private static int[] REPORT_GET_TITLEDICTIONARY_ANIME;

	private const int ANIME_GET_TITLEDICTIONARY_WAIT = 0;

	private const int ANIME_GET_TITLEDICTIONARY_JUMP = 1;

	private const int ANIME_GET_TITLEDICTIONARY_EFF = 2;

	private const int COLOR_MRW00 = 0;

	private const int COLOR_MRW01 = 1;

	private static int[] ATTRIBUTE_CELEBRATE_ADDPOPULAR;

	public static int[] ATTRIBUTE_CELECRATESLIDE_POPULAR;

	private const int WORKI_ATTRIBUTE_TOWNINFO_SUMSCORE = 0;

	private const int WORKI_ATTRIBUTE_TOWNINFO_RANK = 1;

	private const int WORKI_ATTRIBUTE_TOWNINFO_MAX = 2;

	public const int WORKI_CLEARPOINT2_STATE = 0;

	public const int WORKI_CLEARPOINT2_STATECNT = 1;

	public const int WORKI_CLEARPOINT2_PHASE = 2;

	public const int WORKI_CLEARPOINT2_PHASECNT = 3;

	public const int WORKI_CLEARPOINT2_DISP00 = 4;

	public const int WORKI_CLEARPOINT2_DISP01 = 5;

	public const int WORKI_CLEARPOINT2_DISP02 = 6;

	public const int WORKI_CLEARPOINT2_DISP03 = 7;

	public const int WORKI_CLEARPOINT2_DISP04 = 8;

	public const int WORKI_CLEARPOINT2_DISP_SUM = 9;

	public const int WORKI_CLEARPOINT2_DISP_HIGHSCORE = 10;

	public const int WORKI_CLEARPOINT2_MAX = 11;

	public static int[] CLEARPOINT_ANIME;

	private long clearPoint_highScore_disp;

	private long clearPoint_score;

	private long clearPoint_highScore;

	public const int CP_TOWNPOPULAR = 0;

	public const int CP_QUEST_NUM = 1;

	public const int CP_TITLEDICTIONARY_NUM = 2;

	public const int CP_LV_SUM = 3;

	public const int CP_PUTUP_SUM = 4;

	public const int CP_MAX = 5;

	public const float W_TOWNPOPULAR = 5f;

	public const float W_QUEST_NUM = 300f;

	public const float W_TITLEDICTIONARY_NUM = 1000f;

	public const float W_LV_SUM = 5f;

	public const float W_PUTUP_SUM = 10f;

	public long[][] clear_point;

	private const int WORKI_TITLEDIC_STATE = 0;

	private const int WORKI_TITLEDIC_STATECNT = 1;

	private const int WORKI_TITLEDIC_EFF_X = 2;

	private const int WORKI_TITLEDIC_EFF_Y = 3;

	private const int WORKI_TITLEDIC_MAX = 4;

	private const int TITLEDIC_STATE_NORMAL = 0;

	private const int TITLEDIC_STATE_DICOVEREFF = 1;

	private static int[] TITLEDIC_ANIME;

	private const int TITLEDICTIONARY_LIST_EMENTNUM = 6;

	private const int WORKI_TITLEDICTIONARY_INFO_OLDPAGE = 0;

	private const int WORKI_TITLEDICTIONARY_INFO_MAX = 1;

	private int MONSTER_PICTUREBOOK_XNUM;

	private int MONSTER_PICTUREBOOK_YNUM;

	private const int MONSTER_PICTUREBOOK_DRAWTYPE_NOTKNOCKDOWN = 0;

	private const int MONSTER_PICTUREBOOK_DRAWTYPE_KNOCKDOWN = 1;

	private const int MONSTER_PICTUREBOOK_DRAWTYPE_FRIEND = 2;

	private const int MONSTER_PICTUREBOOK_DRAWTYPE_FRIENDMAX = 3;

	private const int WORKI_MONSTER_PICTUREBOOK_RATE = 0;

	private const int WORKI_MONSTER_PICTUREBOOK_MAX = 1;

	private const int SORTID_DATA = 0;

	private const int SORTID_MENTAL_SATISFY = 1;

	private const int SORTID_MENTAL_WORK = 2;

	private const int SORTID_GETMEDAL_NUM = 3;

	private const int SORTID_LV = 4;

	private const int SORTID_PARAM_HP = 5;

	private const int SORTID_PARAM_CHARGE = 6;

	private const int SORTID_PARAM_DEFFENCE = 7;

	private const int SORTID_PARAM_MAGIC = 8;

	private const int SORTID_MAX = 9;

	private static string[] SORTID_NAME;

	private const int SORTORDER_UP = 0;

	private const int SORTORDER_DOWN = 1;

	private static string[] CHARAPRESENT_ITEMSELECT2_NAMEDATA;

	private static int[][] CHARAPRESENT_ITEMSELECT2_VALUE;

	private const int WORKI_MEDAL_NUM_VALUE = 0;

	private const int WORKI_MEDAL_MAX = 1;

	public override string ToString()
	{
		return null;
	}

	public SubForm()
		: base(0)
	{
	}

	public static void Setting()
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public SubForm(int type)
		: base(0)
	{
	}

	public SubForm(int type, int value1)
		: base(0)
	{
	}

	public SubForm(int type, int x, int y)
		: base(0)
	{
	}

	public void InitDialog(string text, string buttons)
	{
	}

	public static SubForm Make_dialog(string text, string buttons = "", int defaultSelect = 0)
	{
		return null;
	}

	public static SubForm MakeDialog(string text, string buttons = "", int defaultSelect = 0)
	{
		return null;
	}

	public static SubForm Make_dialog2(string text, string buttons = "", int defaultSelect = 0, int dialogType = 0)
	{
		return null;
	}

	public static SubForm MakeNoMymenu(string text)
	{
		return null;
	}

	public static SubForm MakeWait(int wait)
	{
		return null;
	}

	public static SubForm MakeEvent(string var_event, string arg)
	{
		return null;
	}

	public static SubForm MakeNews(int id, string arg)
	{
		return null;
	}

	public override bool Init()
	{
		return false;
	}

	public bool Init2()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	private void _draw(Graphics g)
	{
	}

	private void _draw1_1(Graphics g)
	{
	}

	private void _draw1_2(Graphics g)
	{
	}

	private void _draw1_3(Graphics g)
	{
	}

	private void _draw2(Graphics g)
	{
	}

	private void _draw2_1(Graphics g)
	{
	}

	private void _draw2_2(Graphics g)
	{
	}

	private void _draw2_3(Graphics g)
	{
	}

	private void _draw2_4(Graphics g)
	{
	}

	public override bool Finish()
	{
		return false;
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public bool _update()
	{
		return false;
	}

	public bool Update2()
	{
		return false;
	}

	private void AddMenu(int menuId, int state)
	{
	}

	private int[] FrameMenu()
	{
		return null;
	}

	private int[] FrameMenu(int backResult)
	{
		return null;
	}

	public bool IsMenu()
	{
		return false;
	}

	public bool IsMenuWatchDisp()
	{
		return false;
	}

	public bool IsDrawWindow()
	{
		return false;
	}

	public new static int GetBoxHeaderY(int boxTop)
	{
		return 0;
	}

	public new static int GetBoxFooterY(int boxBottom)
	{
		return 0;
	}

	public void DrawCommand(Graphics g, string str, int x, int y, bool active, bool cursor)
	{
	}

	public void DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, bool cursor)
	{
	}

	public void DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor)
	{
	}

	public static void Draw_upParam(Graphics g, int seb, int dx, int dy, int cnt)
	{
	}

	public static void Draw_upParam(Graphics g, int seb, int dx, int dy, int cnt, int anchor)
	{
	}

	public static void Draw_multiParam(Graphics g, int seb, int dx, int dy, int cnt)
	{
	}

	public static void Draw_multiParam(Graphics g, int seb, int dx, int dy, int cnt, int anchor)
	{
	}

	public static void Draw_up(Graphics g, int dx, int dy, int cnt, int padding)
	{
	}

	public override bool CheckMainWindow()
	{
		return false;
	}

	public static void Draw_btmMsg(Graphics g, string str, int dy)
	{
	}

	public static void Draw_btmMsg(Graphics g, string str, int dy, bool flgSelect, bool flgCursor)
	{
	}

	public static void Draw_btmMsg(Graphics g, string str, int dx, int dy)
	{
	}

	public static void Draw_btmMsg(Graphics g, string str, int dx, int dy, bool flgSelect, bool flgCursor)
	{
	}

	public static void Draw_btmMsg_touch(Graphics g, string str, int dx, int dy, bool flgSelect, bool flgCursor, int touchSelectIndex)
	{
	}

	public static void Draw_btmMsg_touch(Graphics g, string str, int dx, int dy, bool flgSelect, bool flgCursor, int touchSelectIndex, TouchOption tp)
	{
	}

	public static void Draw_charaIcon(Graphics g, int dx, int dy, int[] imgInfo, int direct, int clipW, int clipH, int gameFlag = 0, int ax = 0)
	{
	}

	public static void Draw_charaIcon2(Graphics g, int dx, int dy, int[] imgInfo, int direct, int clipW, int clipH)
	{
	}

	public static void Draw_guestIcon(Graphics g, int dx, int dy, int dataId, int direct, int clipW, int clipH, int ax = 0)
	{
	}

	public static void Draw_guestIcon2(Graphics g, int dx, int dy, int dataId, int direct, int clipW, int clipH)
	{
	}

	public void Draw_unknown(Graphics g, int ox, int oy, int direct)
	{
	}

	public void Draw_unknownIcon(Graphics g, int ox, int oy, int direct, int clipW, int clipH)
	{
	}

	public static void Draw_charaBackRect(Graphics g, int dx, int dy, int w, int h)
	{
	}

	public static void Draw_charaBackRect(Graphics g, int dx, int dy, int w, int h, int colorIn, int colorOut)
	{
	}

	public static void Draw_monster(Graphics g, int dx, int dy, int dataId, int direct)
	{
	}

	public void Draw_meter00(Graphics g, int dx, int dy, int value, int max)
	{
	}

	public void Draw_meter01(Graphics g, int dx, int dy, int value, int max)
	{
	}

	public void Draw_titleBarArrow(Graphics g, int windowW, int windowH, string titleStr = null)
	{
	}

	public void Draw_titleBarArrow_valuePage(Graphics g, int windowW, int windowH, int pageMax)
	{
	}

	public static void Draw_titleBarArrow_static(Graphics g, int windowW, int windowH, MyFormBase myForm, int updateCnt, string titleStr = null)
	{
	}

	public static void Draw_icon(Graphics g, int dx, int dy, int iconType, int iconIndex)
	{
	}

	public static void Draw_spChara(Graphics g, int dx, int dy, int spCharaId, int sp_seb, int direct, int cnt)
	{
	}

	public static void Draw_btmCursor(Graphics g, int dx, int dy, int frame)
	{
	}

	public void Set_presentParam(CharacterData charaData, int presentBoxIndex = 0)
	{
	}

	public void UpdateQuestGatherList()
	{
	}

	public static void SetHelpMsg(string helpMsg, int price, ItemData itemData)
	{
	}

	public static void SetHelpMsgInit(bool isBuy)
	{
	}

	public static void UpdateHelpMsg(bool isBuy)
	{
	}

	public bool Init_asEventList()
	{
		return false;
	}

	public void Update_scrollValue(Vector ary1, int disp_max)
	{
	}

	public void UpdateSoftKeyBuildWIndow(int tenantDataId)
	{
	}

	internal new static bool En()
	{
		return false;
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public static void DrawString_shadow(Graphics g, string str, int ox, int oy, int color1, int color2, int fontSize, int anchor)
	{
	}

	public static void DrawString2_shadow(Graphics g, string str, int ox, int oy, int color1, int color2, int fontSize, int anchor)
	{
	}

	public static void DrawString_colorAndFontSize(Graphics g, string str, int ox, int oy, int color, int fontSize, int anchor)
	{
	}

	public static void DrawString_colorAndFontSizeLimit(Graphics g, string str, int ox, int oy, int color, int initFontSize, int anchor, int limitLen)
	{
	}

	public static void DrawStringBold_colorAndFontSize(Graphics g, string str, int ox, int oy, int color1, int color2, int fontSize, int anchor)
	{
	}

	public static void DrawString2_colorAndFontSize(Graphics g, string str, int ox, int oy, int color, int fontSize, int anchor)
	{
	}

	public static void DrawStringBold_colorAndFontSizeAndWidth(Graphics g, string str, int ox, int oy, int ow, int color1, int color2, int fontSize, int anchor)
	{
	}

	public static void DrawStringBold_colorAndFontSizeAndWidthAndOutline(Graphics g, string str, int ox, int oy, int ow, int color1, int color2, int fontSize, int anchor, int outlineQuality, float outlineWidth, bool dropShadow = false)
	{
	}

	public static void SetStringBoldOutline(int outlineQuality, float outlineWidth)
	{
	}

	public static int Get_strLen(Graphics g, string str, int fontSize)
	{
		return 0;
	}

	public static int Get_strLen_pic(Graphics g, string text, int fontSize)
	{
		return 0;
	}

	public static int Get_strFitLen_fontSize(Graphics g, string str, int initFontSize, int termLen, int minFontSize = 7)
	{
		return 0;
	}

	public static int Get_strFitLen_fontSize_pic(Graphics g, string str, int initFontSize, int termLen, int minFontSize = 7)
	{
		return 0;
	}

	public bool IsSpProc(int spProcType)
	{
		return false;
	}

	private void Init_type_dialog()
	{
	}

	private void Update_type_dialog()
	{
	}

	private void Draw_type_dialog(Graphics g)
	{
	}

	private void Init_type_build()
	{
	}

	private void Update_type_build()
	{
	}

	private void Draw_type_build(Graphics g)
	{
	}

	private void Draw_type_build_element(Graphics g, int ox, int oy, int baseW, int baseH, int tenantDataId, int subFormType)
	{
	}

	private void Draw_type_build_element_newVer(Graphics g, int ox, int oy, int baseW, int baseH, int tenantDataId, int subFormType)
	{
	}

	private void Init_type_xxx()
	{
	}

	private void Update_type_xxx()
	{
	}

	private void Draw_type_xxx(Graphics g)
	{
	}

	public static SubForm MakeTalkForm(int msgId, string arg)
	{
		return null;
	}

	public static SubForm MakeTalkForm(string text, string arg, int charaType, int[] charaIndex, int spProcType = 0)
	{
		return null;
	}

	public static SubForm MakeTalkForm2(string text, string arg, int characterType = 0, int characterIndex = -1, int spProcType = 0)
	{
		return null;
	}

	private void Init_talk()
	{
	}

	private void Update_type_talk()
	{
	}

	private void Draw_type_talk(Graphics g)
	{
	}

	private void Draw_talkBox(Graphics g, int ox, int oy, int w, int h, int talkBoxEdgeId = 0)
	{
	}

	private void Init_type_mainMenu()
	{
	}

	private void Update_type_mainMenu()
	{
	}

	private void Draw_type_mainMenu(Graphics g)
	{
	}

	private void Draw_menu(Graphics g, int type)
	{
	}

	public int Get_mainMenuIconAy()
	{
		return 0;
	}

	public bool Is_topSubForm(int type)
	{
		return false;
	}

	public static void Draw_windowChara(Graphics g, int windowCharaId, int charaSeb, int direct, int cnt, int dx, int dy)
	{
	}

	public static void Draw_windowCharaFrame(Graphics g, int windowCharaId, int charaSeb, int direct, int animeIndex, int dx, int dy, int gameFlag = 0)
	{
	}

	public static void Draw_windowCharaClip(Graphics g, int dx, int dy, int windowCharaId, int clipX, int clipY, int clipW, int clipH, int direct = 1)
	{
	}

	private void Init_type_worldMap()
	{
	}

	private void Update_type_worldMap()
	{
	}

	public void Set_areaPos(int index)
	{
	}

	public void Update_area()
	{
	}

	public void Draw_type_worldMap(Graphics g)
	{
	}

	public void Set_worldMapOpenAnime(int startDataId, int endDataId)
	{
	}

	private bool Is_worldMapOpenAnime()
	{
		return false;
	}

	private void Init_type_news()
	{
	}

	private void Update_type_news()
	{
	}

	private void Draw_type_news(Graphics g)
	{
	}

	private void Init_type_questSelect()
	{
	}

	private void Update_type_questSelect()
	{
	}

	private void Draw_type_questSelect(Graphics g)
	{
	}

	private void Init_type_questGather()
	{
	}

	private void Update_type_questGather()
	{
	}

	private void Draw_type_questGather(Graphics g)
	{
	}

	private void Init_type_questGatherAnime()
	{
	}

	private void Update_type_questGatherAnime()
	{
	}

	private void Draw_type_questGatherAnime(Graphics g)
	{
	}

	private void Init_type_questGatherList()
	{
	}

	private void Update_type_questGatherList()
	{
	}

	private void Draw_type_questGatherList(Graphics g)
	{
	}

	private void Init_type_questGatherListAdd()
	{
	}

	private void Update_type_questGatherListAdd()
	{
	}

	private void Draw_type_questGatherListAdd(Graphics g)
	{
	}

	private void Init_type_questStart(bool moving_addHero = true)
	{
	}

	private void Update_type_questStart()
	{
	}

	private void Draw_type_questStart(Graphics g)
	{
	}

	private void Init_type_questFinish()
	{
	}

	private void Update_type_questFinish()
	{
	}

	private void Draw_type_questFinish(Graphics g)
	{
	}

	private void Init_type_questFinishMonster()
	{
	}

	private void Update_type_questFinishMonster()
	{
	}

	private void Draw_type_questFinishMonster(Graphics g)
	{
	}

	private void Init_type_questFinishDungeon()
	{
	}

	private void Update_type_questFinishDungeon()
	{
	}

	private void Draw_type_questFinishDungeon(Graphics g)
	{
	}

	private void Init_type_questContinue()
	{
	}

	private void Update_type_questContinue()
	{
	}

	private void Draw_type_questContinue(Graphics g)
	{
	}

	private void Init_type_questQuitList()
	{
	}

	private void Update_type_questQuitList()
	{
	}

	private void Draw_type_questQuitList(Graphics g)
	{
	}

	public void Init_type_charaPresent_itemSelect()
	{
	}

	private void Update_type_charaPresent_itemSelect()
	{
	}

	private void Proc_presentItem(int presentBoxIndex)
	{
	}

	private void Draw_type_charaPresent_itemSelect(Graphics g)
	{
	}

	private void Init_type_charaPresent_itemSelectInfo()
	{
	}

	private void Update_type_charaPresent_itemSelectInfo()
	{
	}

	private void Draw_type_charaPresent_itemSelectInfo(Graphics g)
	{
	}

	private void Init_type_charaPresent_anime()
	{
	}

	private void Update_type_charaPresent_anime()
	{
	}

	private void Draw_type_charaPresent_anime(Graphics g)
	{
	}

	private void Init_type_memberPresent()
	{
	}

	private void Update_type_memberPresent()
	{
	}

	private void Draw_type_memberPresent(Graphics g)
	{
	}

	private void Init_type_chara_equipEffect()
	{
	}

	private void Update_type_chara_equipEffect()
	{
	}

	private void Draw_type_chara_equipEffect(Graphics g)
	{
	}

	private void Draw_presentParamUp(Graphics g, int ox, int oy, CharacterData charaData, int updateCnt, int index)
	{
	}

	private void Init_type_chara_itemEffect()
	{
	}

	private void Update_type_chara_itemEffect()
	{
	}

	private void Draw_type_chara_itemEffect(Graphics g)
	{
	}

	private void Init_type_chara_putUpBonus()
	{
	}

	private void Update_type_chara_putUpBonus()
	{
	}

	private void Draw_type_chara_putUpBonus(Graphics g)
	{
	}

	private void Draw_type_info_memberList(Graphics g)
	{
	}

	private void Init_type_chara_info()
	{
	}

	private void Update_type_chara_info()
	{
	}

	private void Draw_type_chara_info(Graphics g)
	{
	}

	private void Draw_type_chara_info_scroll_0(Graphics g, int ox, int oy)
	{
	}

	private void Draw_type_chara_info_scroll0_left(Graphics g, int ox, int oy)
	{
	}

	private void Draw_type_chara_info_scroll0_right(Graphics g, int ox, int oy)
	{
	}

	private void Draw_type_chara_info_scroll_1(Graphics g, int ox, int oy)
	{
	}

	private void Draw_type_chara_info_scroll1_right(Graphics g, int ox, int oy)
	{
	}

	private void Draw_type_chara_info_scroll_2(Graphics g, int ox, int oy)
	{
	}

	private void Draw_type_chara_info_scroll_3(Graphics g, int ox, int oy)
	{
	}

	private void Init_type_chara_direct()
	{
	}

	private void Update_type_chara_direct()
	{
	}

	public void OnFinishMethod_SetCharaName(string ret)
	{
	}

	private void Draw_type_chara_direct(Graphics g)
	{
	}

	private void Init_type_tenant_info()
	{
	}

	private void Update_type_tenant_info()
	{
	}

	private void Draw_type_tenant_info(Graphics g)
	{
	}

	private int Get_tenantInfo_scrollNum()
	{
		return 0;
	}

	private int Draw_arroundBonus(Graphics g, int ox, int oy, int seb, int tenantParamId, int add, int anchor, bool drawName)
	{
		return 0;
	}

	private void Init_type_tenant_animeNew()
	{
	}

	private void Update_type_tenant_animeNew()
	{
	}

	private void Draw_type_tenant_animeNew(Graphics g)
	{
	}

	private void Init_type_tenant_itemSelect()
	{
	}

	private void Update_type_tenant_itemSelect()
	{
	}

	private void Draw_type_tenant_itemSelect(Graphics g)
	{
	}

	private void Init_type_tenant_itemSelect2()
	{
	}

	private void Update_type_tenant_itemSelect2()
	{
	}

	private void Draw_type_tenant_itemSelect2(Graphics g)
	{
	}

	public static void Draw_tenantItemTop(Graphics g, int ox, int oy, int subFormType, int updateCnt, ItemData itemData, TenantData tenantData, int itemNum, params object[] objAry)
	{
	}

	public static void Draw_tenantItemBtm(Graphics g, int ox, int oy, int subFormType, int updateCnt, ItemData itemData, Tenant tenant, int itemNum, params int[] ary)
	{
	}

	private void Init_type_tenant_equipList()
	{
	}

	private void Update_type_tenant_equipList()
	{
	}

	private void Draw_type_tenant_equipList(Graphics g)
	{
	}

	private void Init_type_tenant_LvUpAnime()
	{
	}

	private void Update_type_tenant_LvUpAnime()
	{
	}

	private void Draw_type_tenant_LvUpAnime(Graphics g)
	{
	}

	private void Init_type_tenant_farmSelect()
	{
	}

	private void Update_type_tenant_farmSelect()
	{
	}

	private void Draw_type_tenant_farmSelect(Graphics g)
	{
	}

	private void Init_type_monster_info()
	{
	}

	private void Update_type_monster_info()
	{
	}

	private void Draw_type_monster_info(Graphics g)
	{
	}

	private void Init_type_town_rankUp()
	{
	}

	private void Update_type_town_rankUp()
	{
	}

	private void Draw_type_town_rankUp(Graphics g)
	{
	}

	private void Init_type_town_rankUpAnime()
	{
	}

	private void Update_type_town_rankUpAnime()
	{
	}

	private void Draw_type_town_rankUpAnime(Graphics g)
	{
	}

	private void Draw_carryHumans(Graphics g, int layer, Vector ary1, int updateCnt1, int updateCnt2)
	{
	}

	private void Init_type_eventWindow()
	{
	}

	private void Update_type_eventMessage()
	{
	}

	private void Draw_type_eventMessage(Graphics g)
	{
	}

	private void Draw_type_eventMessage_anime(Graphics g, int eventId, int updateCnt)
	{
	}

	private void Init_type_event_getObj()
	{
	}

	private void Update_type_event_getObj()
	{
	}

	private void Draw_type_event_getObj(Graphics g)
	{
	}

	private void Init_type_event_getMyHome()
	{
	}

	private void Update_type_event_getMyHome()
	{
	}

	private void Draw_type_event_getMyHome(Graphics g)
	{
	}

	private void Init_type_shop_top()
	{
	}

	private void Update_type_shop_top()
	{
	}

	private void Draw_type_shop_top(Graphics g)
	{
	}

	private void Init_type_shop_itemSelect()
	{
	}

	private void Update_type_shop_itemSelect()
	{
	}

	private void Draw_type_shop_itemSelect(Graphics g)
	{
	}

	private void Init_type_shop_itemSelect2()
	{
	}

	private void Update_type_shop_itemSelect2()
	{
	}

	private void Draw_type_shop_itemSelect2(Graphics g)
	{
	}

	private void Init_type_shop_tenant()
	{
	}

	private void Update_type_shop_tenant()
	{
	}

	private void Draw_type_shop_tenant(Graphics g)
	{
	}

	private void Init_type_asEvent_list()
	{
	}

	private void Update_type_asEvent_list()
	{
	}

	private void Draw_type_asEvent_list(Graphics g)
	{
	}

	private void Init_type_asEvent_info()
	{
	}

	private void Update_type_asEvent_info()
	{
	}

	private void Draw_type_asEvent_info(Graphics g)
	{
	}

	public static void Set_asEventCharaDataList()
	{
	}

	private void Init_type_asEvent_anime()
	{
	}

	private void Update_type_asEvent_anime()
	{
	}

	private void Draw_type_asEvent_anime(Graphics g)
	{
	}

	private void Init_type_asEvent_after()
	{
	}

	private void Update_type_asEvent_after()
	{
	}

	private void Draw_type_asEvent_after(Graphics g)
	{
	}

	private void Init_type_magicPot_top()
	{
	}

	private void Update_type_magicPot_top()
	{
	}

	private void Draw_type_magicPot_top(Graphics g)
	{
	}

	private void Init_type_magicPot_itemSelect()
	{
	}

	private void Update_type_magicPot_itemSelect()
	{
	}

	private void Draw_type_magicPot_itemSelect(Graphics g)
	{
	}

	private void Init_type_magicPot_itemSelect2()
	{
	}

	private void Update_type_magicPot_itemSelect2()
	{
	}

	private void Draw_type_magicPot_itemSelect2(Graphics g)
	{
	}

	public static void Draw_magicpotItemTop(Graphics g, int ox, int oy, int subFormType, int updateCnt, ItemData itemData, int itemNum, params object[] objAry)
	{
	}

	public static void Set_magicPotCharaData()
	{
	}

	public static CharacterData Get_magicPotCharaData()
	{
		return null;
	}

	public static void Draw_magicpotItemBtm(Graphics g, int ox, int oy, int subFormType, int updateCnt, ItemData itemData, int itemNum, params int[] ary)
	{
	}

	private void Init_type_magicPot_recipeSelect()
	{
	}

	private void Update_type_magicPot_recipeSelect()
	{
	}

	private void Draw_type_magicPot_recipeSelect(Graphics g)
	{
	}

	private void Init_type_magicPot_animeNew()
	{
	}

	private void Update_type_magicPot_animeNew()
	{
	}

	private void Draw_type_magicPot_animeNew(Graphics g)
	{
	}

	private void Init_type_magicPot_openParam()
	{
	}

	private void Update_type_magicPot_openParam()
	{
	}

	private void Draw_type_magicPot_openParam(Graphics g)
	{
	}

	private void Init_type_magicPot_getRecipe()
	{
	}

	private void Update_type_magicPot_getRecipe()
	{
	}

	private void Draw_type_magicPot_getRecipe(Graphics g)
	{
	}

	private void Init_type_info_town()
	{
	}

	private void Update_type_info_town()
	{
	}

	private void Draw_type_info_town(Graphics g)
	{
	}

	private void Init_type_info_itemList()
	{
	}

	private void Update_type_info_itemList()
	{
	}

	private void Draw_type_info_itemList(Graphics g)
	{
	}

	private void Init_type_info_equipList()
	{
	}

	private void Update_type_info_equipList()
	{
	}

	private void Draw_type_info_equipList(Graphics g)
	{
	}

	private void Init_type_info_tenant()
	{
	}

	private void Update_type_info_tenant()
	{
	}

	private void Draw_type_info_tenant(Graphics g)
	{
	}

	private void Init_type_config()
	{
	}

	private void Update_type_config()
	{
	}

	private void Draw_type_config(Graphics g)
	{
	}

	private void Init_type_manual()
	{
	}

	private void Update_type_manual()
	{
	}

	private void Draw_type_manual(Graphics g)
	{
	}

	private void Init_type_attribute_test_all(ref Vector ary1, bool updateSoftLabel)
	{
	}

	public static void Create_attributeElementList()
	{
	}

	private void Update_type_attribute_test_all()
	{
	}

	private void Draw_type_attribute_test_all(Graphics g)
	{
	}

	private void Init_type_attribute_test_info()
	{
	}

	private void Update_type_attribute_test_info()
	{
	}

	private void Draw_type_attribute_test_info(Graphics g)
	{
	}

	private void Init_type_attribute_test_multi()
	{
	}

	private void Update_type_attribute_test_multi()
	{
	}

	private void Draw_type_attribute_test_multi(Graphics g)
	{
	}

	private void Init_type_attribute_test_all_element()
	{
	}

	private void Update_type_attribute_test_all_element()
	{
	}

	private void Draw_type_attribute_test_all_element(Graphics g)
	{
	}

	private void Init_type_attribute_test_info_element()
	{
	}

	private void Update_type_attribute_test_info_element()
	{
	}

	private void Draw_type_attribute_test_info_element(Graphics g)
	{
	}

	private void Init_type_attribute_test_multi_element()
	{
	}

	private void Update_type_attribute_test_multi_element()
	{
	}

	private void Draw_type_attribute_test_multi_element(Graphics g)
	{
	}

	private void Init_type_attribute_test_multi_element2()
	{
	}

	private void Update_type_attribute_test_multi_element2()
	{
	}

	private void Draw_type_attribute_test_multi_element2(Graphics g)
	{
	}

	private void Init_type_attribute_all()
	{
	}

	private void Update_type_attribute_all()
	{
	}

	private void Draw_type_attribute_all(Graphics g)
	{
	}

	private void Init_type_attribute_all_report()
	{
	}

	private void Update_type_attribute_all_report()
	{
	}

	private void Draw_type_attribute_all_report(Graphics g)
	{
	}

	private void Init_type_attribute_info()
	{
	}

	private void Update_type_attribute_info()
	{
	}

	private void Draw_type_attribute_info(Graphics g)
	{
	}

	private void Init_type_medalList()
	{
	}

	private void Update_type_medalList()
	{
	}

	private void Draw_type_medalList(Graphics g)
	{
	}

	private void Init_type_medalCelemony()
	{
	}

	private void Update_type_medalCelemony()
	{
	}

	private void Draw_type_medalCelemony(Graphics g)
	{
	}

	private void Init_type_appearNewChara()
	{
	}

	private void Update_type_appearNewChara()
	{
	}

	private void Draw_type_appearNewChara(Graphics g)
	{
	}

	private void Init_type_rankUpJudge()
	{
	}

	private void Update_type_rankUpJudge()
	{
	}

	private void Draw_type_rankUpJudge(Graphics g)
	{
	}

	private void Draw_rankUpJudge_top(Graphics g, int ox, int oy, int drawPageType)
	{
	}

	public bool Is_contest_passingOk()
	{
		return false;
	}

	public bool Is_contest_scoreMax()
	{
		return false;
	}

	private void Update_fireWorkStart(int updateCnt)
	{
	}

	public void Draw_whiteRoundBox(Graphics g, int ox, int oy, int w, int h)
	{
	}

	private void Init_type_bossAppear()
	{
	}

	private void Update_type_monster_bossAppear()
	{
	}

	private void Draw_type_monster_bossAppear(Graphics g)
	{
	}

	public void Draw_bossAppear(Graphics g, MonsterData monsterData, int temp_frame, int oy)
	{
	}

	private void Init_type_monster_manyAppear()
	{
	}

	public void ChangeMAState(int index, int state)
	{
	}

	private void Update_type_monster_manyAppear()
	{
	}

	private void Draw_type_monster_manyAppear(Graphics g)
	{
	}

	private void Debug_command()
	{
	}

	private void Set_jobChangeDataList(CharacterData charaData, ref Vector list)
	{
	}

	private void Init_type_jobChangeList()
	{
	}

	private void Update_type_jobChangeList()
	{
	}

	private void Draw_type_jobChangeList(Graphics g)
	{
	}

	private void Init_type_jobChangeInfo()
	{
	}

	private void Update_type_jobChangeInfo()
	{
	}

	private void Draw_type_jobChangeInfo(Graphics g)
	{
	}

	private void Init_type_jobChangeAnime()
	{
	}

	private void Update_type_jobChangeAnime()
	{
	}

	private void Draw_type_jobChangeAnime(Graphics g)
	{
	}

	public void Draw_eventWindow_confetti(Graphics g, int ox, int oy, int w, int h, int updateCnt)
	{
	}

	public void Draw_systemButton1(Graphics g, int ox, int oy, string str, int w, bool isSelect)
	{
	}

	public void Draw_systemButton1_select(Graphics g, int ox, int oy, string str, int w, int selectValue, bool isSelect)
	{
	}

	public void Draw_systemButton2(Graphics g, int ox, int oy, string str, int w)
	{
	}

	public void Draw_systemButton1Mini_select(Graphics g, int ox, int oy, string str, int w, int selectValue, bool isSelect)
	{
	}

	private void Init_type_monster_becomeMember()
	{
	}

	private void Update_type_monster_becomeMember()
	{
	}

	private void Draw_type_monster_becomeMember(Graphics g)
	{
	}

	private void Init_type_monster_reAppear()
	{
	}

	private void Update_type_monster_reAppear()
	{
	}

	private void Draw_type_monster_reAppear(Graphics g)
	{
	}

	private void Init_type_monsterNewAppear()
	{
	}

	private void Update_type_monster_newAppear()
	{
	}

	private void Draw_type_monster_newAppear(Graphics g)
	{
	}

	private void Init_type_monster_infoFriend()
	{
	}

	private void Update_type_monster_infoFriend()
	{
	}

	private void Draw_type_monster_infoFriend(Graphics g)
	{
	}

	private void Init_type_monster_infoFriendDirect()
	{
	}

	private void Update_type_monster_infoFriendDirect()
	{
	}

	private int[] Get_infoFriendDirectElementList()
	{
		return null;
	}

	private void Draw_type_monster_infoFriendDirect(Graphics g)
	{
	}

	private void Init_type_monster_setCharaList()
	{
	}

	private void Update_type_monster_setCharaList()
	{
	}

	private void Draw_type_monster_setCharaList(Graphics g)
	{
	}

	private void Init_type_monster_list_new()
	{
	}

	private void Update_type_monster_list_new()
	{
	}

	private void Draw_type_monster_list_new(Graphics g)
	{
	}

	private void Init_type_monster_bePartner()
	{
	}

	private void Update_type_monster_bePartner()
	{
	}

	private void Draw_type_monster_bePartner(Graphics g)
	{
	}

	private void Init_type_monster_beFriend()
	{
	}

	private void Update_type_monster_beFriend()
	{
	}

	private void Draw_type_monster_beFriend(Graphics g)
	{
	}

	private void Init_type_monster_itemSelect()
	{
	}

	private void Update_type_monster_itemSelect()
	{
	}

	private void Draw_type_monster_itemSelect(Graphics g)
	{
	}

	private void Init_type_monster_itemSelect2()
	{
	}

	private void Update_type_monster_itemSelect2()
	{
	}

	private void Draw_type_monster_itemSelect2(Graphics g)
	{
	}

	public static void Draw_monsterItemTop(Graphics g, int ox, int oy, int subFormType, int updateCnt, ItemData itemData, MonsterData monsterData, int itemNum, params object[] objAry)
	{
	}

	public static void Draw_monsterItemBtm(Graphics g, int ox, int oy, int updateCnt, ItemData itemData, MonsterData monsterData, int itemNum, params int[] ary)
	{
	}

	private void Init_type_monster_animeNew()
	{
	}

	private void Update_type_monster_animeNew()
	{
	}

	private void Draw_type_monster_animeNew(Graphics g)
	{
	}

	public static void Draw_newMark(Graphics g, int ox, int oy, int updateCnt)
	{
	}

	public static void Draw_strLv(Graphics g, int ox, int oy, bool isEnemy = false)
	{
	}

	public static void Draw_strExp(Graphics g, int ox, int oy)
	{
	}

	public static void Draw_strGet(Graphics g, int ox, int oy, int cnt)
	{
	}

	public static void Draw_strPartner(Graphics g, int ox, int oy)
	{
	}

	public static void Draw_strMax(Graphics g, int ox, int oy)
	{
	}

	public static void Draw_strGet(Graphics g, int ox, int oy)
	{
	}

	public static void Draw_window2(Graphics g, int ox, int oy)
	{
	}

	public static void Draw_treasureIcon_insert(Graphics g, int dx, int dy, int treasureType, int tresureDataId, bool insert = false, int depth = 0)
	{
	}

	public static string Get_treasureName(int treasureType, int tresureDataId)
	{
		return null;
	}

	public static int Get_treasureHaveNum(int treasureType, int tresureDataId)
	{
		return 0;
	}

	public static bool Is_treasure_questNew(int treasureType, int treasureDataId)
	{
		return false;
	}

	public static void Off_treasure_questNew(int treasureType, int treasureDataId)
	{
	}

	public void Draw_arrowAnime(Graphics g, int ox, int oy, int updateCnt, int anchor)
	{
	}

	private void Init_type_monster_becomeMember_changeName()
	{
	}

	private void Update_type_monster_becomeMember_changeName()
	{
	}

	public void OnFinishMethod_SetMonsterName(string ret)
	{
	}

	private void Draw_type_monster_becomeMember_changeName(Graphics g)
	{
	}

	public static SubForm Make_getObj_event(int getObjEventType, params int[] ary)
	{
		return null;
	}

	public void Init_getObjEvent()
	{
	}

	public void Update_getObjEvent()
	{
	}

	public void Draw_getObjEvent(Graphics g)
	{
	}

	public void Draw_getObjEvent_obj(Graphics g, int ox, int oy, int prizeType, int prizeValue1, int prizeValue2, params int[] paramAry)
	{
	}

	public static int Get_charaFukidashiAy()
	{
		return 0;
	}

	public static void ClipRect_eventBackMini(Graphics g, int ox, int oy)
	{
	}

	public static void PopClip_eventBackMini(Graphics g)
	{
	}

	public static void AddEffectAnime(int id, int sx, int sy, int wait, int value)
	{
	}

	public static void AddEffectAnime_iconMoveParabola(int id, int wait, int time, int x1, int y1, int x2, int y2, int h, int iconType, int iconIndex)
	{
	}

	public static void Update_effect()
	{
	}

	public void Draw_effect(Graphics g)
	{
	}

	public void Remove_effect()
	{
	}

	private void Init_type_contest_list()
	{
	}

	private void Set_typeContestList(ref Vector ary)
	{
	}

	private void Update_type_contest_list()
	{
	}

	private void Draw_type_contest_list(Graphics g)
	{
	}

	private void Init_type_contest_info()
	{
	}

	private void Update_type_contest_info()
	{
	}

	private void Draw_type_contest_info(Graphics g)
	{
	}

	public void Draw_prizeIcon(Graphics g, int ox, int oy, int scriptType, int[][] prizeScript)
	{
	}

	private void Init_type_contest_attributeList()
	{
	}

	private void Update_type_contest_attributeList()
	{
	}

	private void Draw_type_contest_attributeList(Graphics g)
	{
	}

	private void Init_type_contest_attributeInfo()
	{
	}

	private void Update_type_contest_attributeInfo()
	{
	}

	private void Draw_type_contest_attributeInfo(Graphics g)
	{
	}

	private void Init_type_contestPass()
	{
	}

	private void Update_type_contestPass()
	{
	}

	private void Draw_type_contestPass(Graphics g)
	{
	}

	private void Update_cameraMove(int cameraMoveType)
	{
	}

	private void Init_type_event_attributeBonus()
	{
	}

	private void Update_type_event_attributeBonus()
	{
	}

	private void Draw_type_event_attributeBonus(Graphics g)
	{
	}

	private void Init_type_myHomeTax()
	{
	}

	private void Update_type_myHomeTax()
	{
	}

	private void Draw_type_myHomeTax(Graphics g)
	{
	}

	private void Init_type_newGame()
	{
	}

	private void Update_type_newGame()
	{
	}

	public void OnFinishMethod_setNewGameTownName(string ret)
	{
	}

	public void OnFinishMethod_setNewGameCharaName(string ret)
	{
	}

	private void Draw_type_newGame(Graphics g)
	{
	}

	private void Init_type_movingName()
	{
	}

	private void Update_type_movingName()
	{
	}

	public void OnFinishMethod_setWorlMapName1(string ret)
	{
	}

	public void Proc_decideMovingName(WorldMapData worldMapData, bool eventMessage)
	{
	}

	private void Draw_type_movingName(Graphics g)
	{
	}

	private void Init_type_fadeIn()
	{
	}

	private void Update_type_fadeIn()
	{
	}

	private void Draw_type_fadeIn(Graphics g)
	{
	}

	private void Init_type_fadeOut()
	{
	}

	private void Update_type_fadeOut()
	{
	}

	private void Draw_type_fadeOut(Graphics g)
	{
	}

	private void Init_type_areaCharaList()
	{
	}

	private void Set_areaCharaDataList(ref Vector ary)
	{
	}

	private void Update_type_areaCharaList()
	{
	}

	private void Draw_type_areaCharaList(Graphics g)
	{
	}

	private void Init_type_areaCharaInfo()
	{
	}

	private void Set_drawAreaCharaInfo(int page)
	{
	}

	private void Update_type_areaCharaInfo()
	{
	}

	private void Draw_type_areaCharaInfo(Graphics g)
	{
	}

	private void Draw_guestInfoEffect(Graphics g, int ox, int oy, int updateCnt)
	{
	}

	private void Draw_charaback01_scale(Graphics g, int ox, int oy, int w, int h)
	{
	}

	private static void Draw_confetti(Graphics g, int ox, int oy, int clipW, int clipH, int updateCnt, int ay = 0)
	{
	}

	public static void Draw_menuAbleValue(Graphics g, int ox, int oy, int menuId)
	{
	}

	public static void Draw_magicPotValue(Graphics g, int ox, int oy)
	{
	}

	public static void Draw_contestOk(Graphics g, int ox, int oy)
	{
	}

	private void Update_type_changeForm()
	{
	}

	private void Init_type_equipInfoFromTenant()
	{
	}

	private void Update_type_equipInfoFromTenant()
	{
	}

	private void Draw_type_equipInfoFromTenant(Graphics g)
	{
	}

	private void Init_type_report()
	{
	}

	private void Update_type_report()
	{
	}

	private void Draw_type_report(Graphics g)
	{
	}

	private void Draw_miniRectWindow(Graphics g, int ox, int oy, int w, int h, int colorPattern)
	{
	}

	private void Init_type_magicPot_weaponConfirm()
	{
	}

	private void Update_type_magicPot_weaponConfirm()
	{
	}

	private void Draw_type_magicPot_weaponConfirm(Graphics g)
	{
	}

	private void Init_type_attribute_celebrate()
	{
	}

	private void Update_type_attribute_celebrate()
	{
	}

	private void Draw_type_attribute_celebrate(Graphics g)
	{
	}

	private void Init_type_attribute_celebrateSlide()
	{
	}

	private void Update_type_attribute_celebrateSlide()
	{
	}

	private void Draw_type_attribute_celebrateSlide(Graphics g)
	{
	}

	private void Init_type_attribute_nickNameList()
	{
	}

	private void Update_type_attribute_nickNameList()
	{
	}

	private void Draw_type_attribute_nickNameList(Graphics g)
	{
	}

	private void Init_type_attribute_nickNameInfo()
	{
	}

	private void Update_type_attribute_nickNameInfo()
	{
	}

	private void Draw_type_attribute_nickNameInfo(Graphics g)
	{
	}

	private void Init_type_chara_lvMax()
	{
	}

	private void Update_type_chara_lvMax()
	{
	}

	private void Draw_type_chara_lvMax(Graphics g)
	{
	}

	private void Init_type_attribute_townInfo()
	{
	}

	private void Update_type_attribute_townInfo()
	{
	}

	private void Draw_type_attribute_townInfo(Graphics g)
	{
	}

	private void Init_clearPoint2()
	{
	}

	private void Set_clearPoint()
	{
	}

	private void Update_clearPoint2()
	{
	}

	private void Draw_clearPoint2(Graphics g)
	{
	}

	private void Touch_outWindow()
	{
	}

	public void Draw_halo(Graphics g, int ox, int oy, float scale, int rotate)
	{
	}

	public static void Draw_halo_static(Graphics g, int ox, int oy, float scale, int rotate)
	{
	}

	private void Draw_townInfo_attribute_ranking(Graphics g)
	{
	}

	private void Draw_townInfo_attribute_list(Graphics g)
	{
	}

	private void Init_type_info_income()
	{
	}

	private void Update_type_info_income()
	{
	}

	private void Draw_type_info_income(Graphics g)
	{
	}

	public void Draw_fukidashiYoko(Graphics g, int ox, int oy, string str, int length, int fontSize, int ay, bool drawCenter)
	{
	}

	private void Init_type_titleDictionary_list()
	{
	}

	private void Update_type_titleDictionary_list()
	{
	}

	private int Get_type_titleDictionary_getDiaNum()
	{
		return 0;
	}

	private void Draw_type_titleDictionary_list(Graphics g)
	{
	}

	private void Init_type_titleDictionary_info()
	{
	}

	private void Init_type_titleDictionary_info_list(ref Vector aryList, TitleDictionaryData titleDictionaryData)
	{
	}

	private void Update_type_titleDictionary_info()
	{
	}

	private void Draw_type_titleDictionary_info(Graphics g)
	{
	}

	public void Build_myHome(Tenant tenant, TenantData myHomeTenantData, CharacterData charaData)
	{
	}

	private void Init_type_monster_pictureBook()
	{
	}

	private void Update_type_monster_pictureBook()
	{
	}

	private void Draw_type_monster_pictureBook(Graphics g)
	{
	}

	private void Draw_pictureBookBack(Graphics g, int oy, int w, int h, bool isBlue = false)
	{
	}

	public static void Draw_myHomeIcon(Graphics g, int ox, int oy, bool myHome)
	{
	}

	public void Draw_back_eventQuest03(Graphics g, int ox, int oy, int pattern = 0)
	{
	}

	public static void Draw_tresureAndLv(Graphics g, int ox, int oy, int tresureLv, int lvAy = 0)
	{
	}

	public bool Update_capture()
	{
		return false;
	}

	public void Draw_capture(Graphics g)
	{
	}

	private void Init_review()
	{
	}

	private void Update_review()
	{
	}

	private void Draw_review(Graphics g)
	{
	}

	public bool Is_exsitSubFormType(int subFormType)
	{
		return false;
	}

	private void Init_type_sort_list()
	{
	}

	private void Update_type_sort_list()
	{
	}

	private void Draw_type_sort_list(Graphics g)
	{
	}

	public void Sort_charaList(ref Vector ary)
	{
	}

	private void Init_type_charaPresent_itemSelect2()
	{
	}

	private void Update_type_charaPresent_itemSelect2()
	{
	}

	private void Draw_type_charaPresent_itemSelect2(Graphics g)
	{
	}

	public static void Draw_scaleNumImage(Graphics g, int sebId, int value, int ox, int oy, int anchor)
	{
	}

	public static void Draw_scaleNumImageMulti(Graphics g, int sebId, int ox, int oy, int value, int signSebF, int anchor)
	{
	}

	public static void Draw_comNumber_scaleSebFrame(Graphics g, int ox, int oy, int imgId, int sebId, int sebF)
	{
	}

	public static void Draw_boukencom_Clear(Graphics g, float ox, float oy, int anchor = 34)
	{
	}

	public static string Get_townTitleStr()
	{
		return null;
	}

	public static string Get_checkStr()
	{
		return null;
	}

	public override bool ProcessBackKey()
	{
		return false;
	}

	public static void GetJobMasterBonus(CharacterData charaData)
	{
	}

	public static void DrawJobMasterParaUp(Graphics g, int x, int y, JobData jobData)
	{
	}

	private void Init_type_medal_num_select()
	{
	}

	private void Update_type_medal_num_select()
	{
	}

	private void Draw_type_medal_num_select(Graphics g)
	{
	}

	private void Init_type_questSelectTestAll()
	{
	}

	private void Update_type_questSelectTestAll()
	{
	}

	private void Draw_type_questSelectTestAll(Graphics g)
	{
	}
}
