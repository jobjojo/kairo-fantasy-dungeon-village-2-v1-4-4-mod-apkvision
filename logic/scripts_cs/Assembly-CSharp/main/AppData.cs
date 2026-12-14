using System.Text;
using data;
using form;
using game;
using java.io;
using java.util;
using kairo.unity.form;
using kairo.unity.ui;
using kairo.unity.util;

namespace main;

public class AppData : SaveRecorder
{
	public sealed class classString
	{
		public const int app_name = 2131034112;

		public const int ERROR_MESSAGE_LICENSING_CHECK = 2131034113;

		public const int ERROR_MESSAGE_LICENSING_ERROR00 = 2131034114;

		public const int ERROR_MESSAGE_LICENSING_ERROR01 = 2131034115;

		public const int ERROR_MESSAGE_LICENSING_ERROR02 = 2131034116;

		public const int ERROR_MESSAGE_LICENSING_ERROR03 = 2131034117;

		public const int ERROR_MESSAGE_LICENSING_ERROR04 = 2131034118;

		public const int ERROR_MESSAGE_LICENSING_ERROR05 = 2131034119;

		public const int ERROR_MESSAGE_LICENSING_ERROR = 2131034120;
	}

	private static AppData instance_;

	private static Canvas canvas_;

	private static UserData udat_;

	public const int APPLI_VERSION = 144;

	public static readonly int[] APPLI_VERSION_RESOURCE;

	public const int REGIST_WAIT = 1;

	public const int PID = 155;

	public const int SAVEDATA_VERSION = 1;

	public static string CGI_COMMON_QUERY;

	public static string URL;

	public static string HOST;

	public static string URL_CGI;

	public static string URL_DAT;

	public static string SITE_URL;

	public static string VERSIONUP_URL;

	public const int CGI_REGIST = 0;

	public const int CGI_RANKING = 1;

	public const int CGI_REGIST_SCORE = 2;

	public const int CGI_GET_SCORE = 3;

	public static string[] CGI;

	public BootForm frmBoot_;

	public TitleForm frmTitle_;

	public GameForm frmGame_;

	public const int FORMID_BOOT = 0;

	public const int FORMID_TITLE = 1;

	public const int FORMID_SOCCER = 2;

	public const int FORMID_RANK = 3;

	public const int FORMID_SUB = 4;

	public const int FORMID_DEBUG = 5;

	public const int FORMID_TEST = 6;

	public const int FORMID_RACE = 7;

	public const int FORMID_PRINT = 8;

	public const int FORMID_GAME = 9;

	public const int RS_SYSTEM = 0;

	public const int RS_RESOURCE = 1;

	public const int RSSYS_SYSSAVE = 0;

	public const int RSSYS_SAVE1 = 1;

	public const int RSSYS_SAVE2 = 2;

	public const int RSSYS_AUTO1 = 3;

	public const int RSSYS_AUTO2 = 4;

	public const int RSRES_TEST = 0;

	public const int RSRES_COM = 1;

	public const int RSRES_COMNUMBER = 2;

	public const int RSRES_MAPCHIP = 3;

	public const int RSRES_MONSTER = 4;

	public const int RSRES_EFFECT = 5;

	public const int RSRES_COM2 = 6;

	public const int RSRES_MAP = 7;

	public const int RSRES_EVENT = 8;

	public const int RSRES_XLS = 9;

	public const int RSRES_TITLE = 10;

	public const int RSRES_SOUND = 11;

	public const int RSRES_CHARA_BODY = 12;

	public const int RSRES_CHARA_HAND = 13;

	public const int RSRES_CHARA_HAT = 14;

	public const int RSRES_CHARA_HEAD = 15;

	public const int RSRES_WEAPON = 16;

	public const int RSRES_WEAPON_EFFECT = 17;

	public const int RSRES_BOUKEN_COM = 18;

	public const int RSRES_GATE = 19;

	public const int RSRES_RANKUP = 20;

	public const int RSRES_IMAGEELSE = 21;

	public const int RSRES_GUEST = 22;

	public const int RSRES_DUNGEON = 23;

	public const int RSRES_FREEPLAY = 24;

	public const int RSRES_END = 25;

	public const int RSSYS_SIZE_SYSSAME = 8192;

	public const int RSSYS_SIZE_SAVE1 = 56320;

	public static readonly string[][] RSFILENAMESS;

	public const int RESMONSTER_SEB_WALK_S_00 = 0;

	public const int RESMONSTER_SEB_STAND_S_00 = 4;

	public const int RESMONSTER_SEB_CHARGE_S_00 = 8;

	public const int RESMONSTER_SEB_DAMAGE_S_00 = 12;

	public const int RESMONSTER_SEB_STONE_00 = 16;

	public const int RESMONSTER_SEB_SLEEP_S_00 = 20;

	public const int RESMONSTER_SIZE_M_OFFSET = 50;

	public const int RESMONSTER_SIZE_L_OFFSET = 100;

	public const int RESCOM_IMG_ROAD4BLOCK00 = 0;

	public const int RESCOM_IMG_TREASURE00 = 6;

	public const int RESCOM_IMG_FUKIDASHI_BACK = 7;

	public const int RESCOM_IMG_DUNGEON_BAR = 8;

	public const int RESCOM_IMG_WND_ICON = 10;

	public const int RESCOM_IMG_CURSOR_RECT00 = 15;

	public const int RESCOM_IMG_CURSOR_RECT01 = 16;

	public const int RESCOM_IMG_EF_PINCH = 22;

	public const int RESCOM_IMG_ICON_BACK00 = 24;

	public const int RESCOM_IMG_ICON_RESULT00 = 31;

	public const int RESCOM_IMG_ICON_PARAM = 37;

	public const int RESCOM_IMG_EF_PUTUP = 51;

	public const int RESCOM_IMG_EFF_OPEN01 = 52;

	public const int RESCOM_IMG_TENANT_MYHOME00 = 53;

	public const int RESCOM_IMG_TENANT_MYHOME01 = 54;

	public const int RESCOM_IMG_CURSOR_RECT02 = 65;

	public const int RESCOM_IMG_EFF_OPEN00 = 68;

	public const int RESCOM_IMG_FINGER_R = 70;

	public const int RESCOM_IMG_FINGER_D = 71;

	public const int RESCOM_IMG_ARROW02 = 74;

	public const int RESCOM_IMG_RANK_GRADE = 75;

	public const int RESCOM_IMG_CURSOR = 80;

	public const int RESCOM_IMG_PRESENET00 = 82;

	public const int RESCOM_IMG_EF_HIT = 83;

	public const int RESCOM_IMG_MENURT01 = 85;

	public const int RESCOM_IMG_MENURT02 = 86;

	public const int RESCOM_IMG_WND_EXPBAR = 87;

	public const int RESCOM_IMG_ICON_TENANTINFO = 91;

	public const int RESCOM_IMG_ICON_SEASON = 95;

	public const int RESCOM_IMG_EF_LVUP = 96;

	public const int RESCOM_IMG_TREASURE01 = 97;

	public const int RESCOM_IMG_TENANT_RESIDENT = 98;

	public const int RESCOM_IMG_SMILE00 = 115;

	public const int RESCOM_IMG_FUKIDASHI_BACK01 = 116;

	public const int RESCOM_IMG_ICON_MAGICPOT = 118;

	public const int RESCOM_IMG_WND_CONNER01 = 121;

	public const int RESCOM_IMG_BUILDANIME_CHARA = 122;

	public const int RESCOM_IMG_ICON_OBJROOTS = 128;

	public const int RESCOM_IMG_WND_MAX = 129;

	public const int RESCOM_IMG_ICON_ASEVENT = 131;

	public const int RESCOM_IMG_RANKUP_STAR = 132;

	public const int RESCOM_IMG_RANKUP_FRAME = 133;

	public const int RESCOM_IMG_EFF_OPEN02 = 134;

	public const int RESCOM_IMG_EFF_TENANTSTREN = 136;

	public const int RESCOM_IMG_CURSOR_NO = 142;

	public const int RESCOM_IMG_WNDPOINT = 143;

	public const int RESCOM_IMG_EFF_COIN = 144;

	public const int RESCOM_IMG_MENURT03 = 146;

	public const int RESCOM_IMG_WND_NEW = 147;

	public const int RESCOM_IMG_WND_GET = 148;

	public const int RESCOM_IMG_MENURT04 = 151;

	public const int RESCOM_IMG_ICON_QUEST = 152;

	public const int RESCOM_IMG_CURSOR_RECT03 = 154;

	public const int RESCOM_IMG_ROAD4BLOCK01 = 155;

	public const int RESCOM_IMG_SAVELOAD = 177;

	public const int RESCOM_IMG_PPL = 178;

	public const int RESCOM_IMG_PRESENT01 = 179;

	public const int RESCOM_IMG_PRESENT02 = 180;

	public const int RESCOM_IMG_PRESENT03 = 181;

	public const int RESCOM_IMG_PRESENT04 = 182;

	public const int RESCOM_IMG_PRESENT05 = 183;

	public const int RESCOM_IMG_PRESENT06 = 184;

	public const int RESCOM_SEB_ARROW02 = 2;

	public const int RESCOM_SEB_FINGER_R = 6;

	public const int RESCOM_SEB_FINGER_L = 7;

	public const int RESCOM_SEB_FINGER_D = 8;

	public const int RESCOM_SEB_ICON_SEASON = 9;

	public const int RESCOM_SEB_TREASURE00 = 10;

	public const int RESCOM_SEB_FUKIDASHI_BACK = 11;

	public const int RESCOM_SEB_EF_LVUP = 13;

	public const int RESCOM_SEB_CURSOR_RECT00 = 15;

	public const int RESCOM_SEB_CURSOR_RECT01 = 16;

	public const int RESCOM_SEB_EF_PINCH = 17;

	public const int RESCOM_SEB_ICON_RESULT00 = 18;

	public const int RESCOM_SEB_EF_PUTUP = 21;

	public const int RESCOM_SEB_CURSOR_RECT02 = 23;

	public const int RESCOM_SEB_EFF_OPEN00 = 24;

	public const int RESCOM_SEB_PRESENET00 = 25;

	public const int RESCOM_SEB_EF_HIT = 26;

	public const int RESCOM_SEB_MENURT01 = 28;

	public const int RESCOM_SEB_TENANT_MYHOME00 = 30;

	public const int RESCOM_SEB_TENANT_MYHOME01 = 31;

	public const int RESCOM_SEB_SMILE00 = 32;

	public const int RESCOM_SEB_BUILDANIME_CHARA = 33;

	public const int RESCOM_SEB_ICON_OBJROOTS = 34;

	public const int RESCOM_SEB_RANKUP_STAR = 35;

	public const int RESCOM_SEB_EFF_OPEN02 = 36;

	public const int RESCOM_SEB_EFF_COIN = 37;

	public const int RESCOM_SEB_ICON_PARAM00 = 39;

	public const int RESCOM_SEB_CURSOR_RECT03 = 41;

	public const int RESCOM_SEB_ICON_ASEVENT = 42;

	public const int RESCOM_SEB_ICON_TENANTINFO = 43;

	public const int RESCOM_SEB_ICON_MAGICPOT = 44;

	public const int RESCOM_SEB_EFF_TENANTSTREN = 45;

	public const int RESCOM_SEB_PRESENT01 = 46;

	public const int RESCOM_SEB_PRESENT02 = 47;

	public const int RESCOM_SEB_PRESENT03 = 48;

	public const int RESCOM_SEB_PRESENT04 = 49;

	public const int RESCOM_SEB_PRESENT05 = 50;

	public const int RESCOM_SEB_PRESENT06 = 51;

	public const int RESCOM_SEB_EFF_OPEN01 = 52;

	public const int RESCOMNUMBER_IMG_NUMBER01 = 0;

	public const int RESCOMNUMBER_IMG_NUMBER02 = 1;

	public const int RESCOMNUMBER_IMG_NUMBER03 = 2;

	public const int RESCOMNUMBER_IMG_NUMBER05 = 5;

	public const int RESCOMNUMBER_IMG_NUMBER06 = 7;

	public const int RESCOMNUMBER_IMG_NUMBER15 = 15;

	public const int RESCOMNUMBER_IMG_NUMBER17 = 17;

	public const int RESCOMNUMBER_IMG_NUMBER15_2 = 18;

	public const int RESCOMNUMBER_IMG_NUMBER17_2 = 19;

	public const int RESCOMNUMBER_IMG_BOUKEN1_NUMBER03 = 101;

	public const int RESCOMNUMBER_IMG_BOUKEN1_NUMBER06 = 104;

	public const int RESCOMNUMBER_IMG_BOUKEN1_NUMBER09 = 107;

	public const int RESCOMNUMBER_IMG_BOUKEN1_NUMBER11 = 108;

	public const int RESCOMNUMBER_IMG_BOUKEN1_NUMBER06_10 = 110;

	public const int RESCOMNUMBER_SEB_NUMBER01 = 0;

	public const int RESCOMNUMBER_SEB_NUMBER02 = 1;

	public const int RESCOMNUMBER_SEB_NUMBER03 = 2;

	public const int RESCOMNUMBER_SEB_NUMBER05 = 5;

	public const int RESCOMNUMBER_SEB_NUMBER05_2 = 6;

	public const int RESCOMNUMBER_SEB_NUMBER06 = 7;

	public const int RESCOMNUMBER_SEB_NUMBER15 = 15;

	public const int RESCOMNUMBER_SEB_NUMBER17 = 17;

	public const int RESCOMNUMBER_SEB_NUMBER15_2 = 18;

	public const int RESCOMNUMBER_SEB_NUMBER17_2 = 19;

	public const int RESCOMNUMBER_SEB_BOUKEN1_NUMBER03 = 101;

	public const int RESCOMNUMBER_SEB_BOUKEN1_NUMBER03_2 = 102;

	public const int RESCOMNUMBER_SEB_BOUKEN1_NUMBER06 = 104;

	public const int RESCOMNUMBER_SEB_BOUKEN1_NUMBER06_2 = 105;

	public const int RESCOMNUMBER_SEB_BOUKEN1_NUMBER09 = 107;

	public const int RESCOMNUMBER_SEB_BOUKEN1_NUMBER11 = 108;

	public const int RESCOMNUMBER_SEB_BOUKEN1_NUMBER11_2 = 109;

	public const int RESCOMNUMBER_SEB_BOUKEN1_NUMBER06_10 = 110;

	public const int RESCOMNUMBER_SEB_BOUKEN1_NUMBER06_11 = 111;

	public const int RESCOM2_IMG_FRAME = 4;

	public const int RESCOM2_SEB_FRAME = 4;

	public const int RESCOM2_SEB_TOUCH_SCR_BAR = 5;

	public const int RESCOM2_SEB_TOUCH_SCR_ARW = 6;

	public const int RESCOM2_SEB_TOUCH_ARROW = 7;

	public const int RESEVENT_IMG_EVENT_HAPPY01 = 9;

	public const int RESEVENT_IMG_EVENT_SAD = 10;

	public const int RESEVENT_IMG_BACKMINI01 = 15;

	public const int RESEVENT_IMG_BACKMINI02 = 16;

	public const int RESEVENT_IMG_EVENT_CONFETTI = 17;

	public const int RESEVENT_IMG_EVENT_HAPPY02 = 18;

	public const int RESEVENT_IMG_EVENT_HAPPY_CHARA01 = 19;

	public const int RESEVENT_IMG_EVENT_HAPPY_CHARA02 = 20;

	public const int RESEVENT_IMG_EVENT_HAPPY_CHARA03 = 21;

	public const int RESEVENT_IMG_EVENT_RAIN = 22;

	public const int RESEVENT_IMG_EVENT_SAD_CHARA01 = 23;

	public const int RESEVENT_IMG_EVENT_SAD_CHARA02 = 24;

	public const int RESEVENT_IMG_EVENT_SAD_CHARA03 = 25;

	public const int RESEVENT_IMG_EVENT_QUEST01 = 26;

	public const int RESEVENT_IMG_EVENT_QUEST02 = 27;

	public const int RESEVENT_IMG_EVENT_QUEST03 = 28;

	public const int RESEVENT_IMG_EVENT_PRESENT = 29;

	public const int RESEVENT_IMG_EVENT_PRESENT02 = 30;

	public const int RESEVENT_IMG_PRESENTBACK01 = 31;

	public const int RESEVENT_IMG_EVENTBACK_CARRIGE = 32;

	public const int RESEVENT_IMG_EVENT_TOSS = 33;

	public const int RESEVENT_IMG_RANKUP_BACK01 = 34;

	public const int RESEVENT_IMG_EVENT_POT01 = 35;

	public const int RESEVENT_IMG_EVENT_POT02 = 36;

	public const int RESEVENT_IMG_EVENT_START = 37;

	public const int RESEVENT_IMG_EVENT_QUEST03_FRONT = 38;

	public const int RESEVENT_SEB_EVENT_CONFETTI = 17;

	public const int RESEVENT_SEB_EVENT_HAPPY_CHARA01 = 19;

	public const int RESEVENT_SEB_EVENT_HAPPY_CHARA02 = 20;

	public const int RESEVENT_SEB_EVENT_HAPPY_CHARA03 = 21;

	public const int RESEVENT_SEB_EVENT_SAD_CHARA01 = 23;

	public const int RESEVENT_SEB_EVENT_SAD_CHARA02 = 24;

	public const int RESEVENT_SEB_EVENT_SAD_CHARA03 = 25;

	public const int RESEVENT_SEB_EVENTBACK_CARRIGE = 32;

	public const int RESWEAPONBOUKEN1_IMG_SWORD = 0;

	public const int RESWEAPONBOUKEN1_IMG_CANE = 1;

	public const int RESWEAPONBOUKEN1_IMG_BOW = 2;

	public const int RESWEAPONBOUKEN1_IMG_SPEAR = 3;

	public const int RESWEAPONBOUKEN1_SEB_SWORD = 0;

	public const int RESWEAPONBOUKEN1_SEB_BOW = 4;

	public const int RESWEAPONBOUKEN1_SEB_SPEAR = 8;

	public const int RESWEAPONBOUKEN1_SEB_GREATSWORD = 12;

	public const int RESWEAPON_SEB_WEAPON_SWORD_000 = 0;

	public const int RESWEAPON_SEB_WEAPON_AX_000 = 1;

	public const int RESWEAPON_SEB_WEAPON_BOW_000 = 2;

	public const int RESWEAPON_SEB_WEAPON_BOW_000B = 3;

	public const int RESWEAPON_SEB_WEAPON_GUN_000 = 4;

	public const int RESWEAPON_SEB_WEAPON_RAPIER_000 = 5;

	public const int RESWEAPON_SEB_WEAPON_SPEAR_000 = 6;

	public const int RESWEAPON_SEB_WEAPON_WAND_000 = 7;

	public const int RESWEAPON_SEB_WEAPON_GUN_000B = 8;

	public const int RESWEAPON_SEB_WEAPON_SWORD2_000 = 9;

	public const int RESEFFECT_IMG_EFF01 = 1;

	public const int RESEFFECT_IMG_EFF02 = 2;

	public const int RESEFFECT_IMG_EFF03 = 3;

	public const int RESEFFECT_IMG_SATSMOKE00 = 4;

	public const int RESEFFECT_IMG_CHARGE = 5;

	public const int RESEFFECT_IMG_DROPITEM = 6;

	public const int RESEFFECT_IMG_OLD_SATSMOKE03 = 9;

	public const int RESEFFECT_IMG_CHARGE01 = 12;

	public const int RESEFFECT_IMG_CHARGEWIND = 13;

	public const int RESEFFECT_IMG_EFFECT_ATTACK_01 = 30;

	public const int RESEFFECT_IMG_EFFECT_ATTACK_02 = 31;

	public const int RESEFFECT_IMG_EFFECT_ATTACK_04 = 32;

	public const int RESEFFECT_IMG_EFFECT_AURA_01 = 33;

	public const int RESEFFECT_IMG_EFFECT_AURA_02 = 34;

	public const int RESEFFECT_IMG_EFFECT_AURA_03 = 35;

	public const int RESEFFECT_IMG_EFFECT_AURA_04 = 36;

	public const int RESEFFECT_IMG_EFFECT_AURA_05 = 37;

	public const int RESEFFECT_IMG_EFFECT_AURA_06 = 38;

	public const int RESEFFECT_IMG_MISS = 39;

	public const int RESEFFECT_IMG_STATUSEFFECT_01 = 40;

	public const int RESEFFECT_IMG_STATUSEFFECT_02 = 41;

	public const int RESEFFECT_IMG_STATUSEFFECT_03 = 42;

	public const int RESEFFECT_IMG_STATUSEFFECT_04 = 43;

	public const int RESEFFECT_IMG_STATUSEFFECT_05 = 44;

	public const int RESEFFECT_IMG_STATUSEFFECT_06 = 45;

	public const int RESEFFECT_IMG_STATUSEFFECT_FROZON_S = 46;

	public const int RESEFFECT_IMG_EFFECT_MAGICACTIVATE = 47;

	public const int RESEFFECT_IMG_EFFECT_MAGICCIRCLE_01 = 48;

	public const int RESEFFECT_IMG_EFFECT_MAGICCIRCLE_02 = 49;

	public const int RESEFFECT_IMG_EFFECT_MAGICCIRCLE_03 = 50;

	public const int RESEFFECT_IMG_EFFECT_MAGICCIRCLE_04 = 51;

	public const int RESEFFECT_IMG_EFFECT_MAGICCIRCLE_05 = 52;

	public const int RESEFFECT_IMG_EFFECT_MAGIC_S_01 = 53;

	public const int RESEFFECT_IMG_EFFECT_MAGIC_S_02 = 54;

	public const int RESEFFECT_IMG_EFFECT_MAGIC_S_03 = 55;

	public const int RESEFFECT_IMG_EFFECT_MAGIC_S_04 = 56;

	public const int RESEFFECT_IMG_EFFECT_MAGIC_S_05 = 57;

	public const int RESEFFECT_IMG_EFFECT_MAGIC_M_01 = 58;

	public const int RESEFFECT_IMG_EFFECT_MAGIC_M_02 = 59;

	public const int RESEFFECT_IMG_EFFECT_MAGIC_M_03 = 60;

	public const int RESEFFECT_IMG_EFFECT_MAGIC_M_04 = 61;

	public const int RESEFFECT_IMG_EFFECT_MAGIC_M_05 = 62;

	public const int RESEFFECT_IMG_EFFECT_MAGIC_L_01 = 63;

	public const int RESEFFECT_IMG_EFFECT_MAGIC_L_02 = 64;

	public const int RESEFFECT_IMG_EFFECT_MAGIC_L_03 = 65;

	public const int RESEFFECT_IMG_EFFECT_MAGIC_L_04 = 66;

	public const int RESEFFECT_IMG_EFFECT_MAGIC_L_05 = 67;

	public const int RESEFFECT_IMG_EFFECT_STATUSUP = 68;

	public const int RESEFFECT_IMG_EFFECT_PARAMETER_UP02 = 69;

	public const int RESEFFECT_IMG_EFFECT_DBATTLE02 = 70;

	public const int RESEFFECT_IMG_EFFECT_DBATTLE01 = 71;

	public const int RESEFFECT_IMG_EFFECT_HEART = 72;

	public const int RESEFFECT_IMG_EFFECT_SMOKE_01 = 73;

	public const int RESEFFECT_IMG_EFFECT_SMOKE_02 = 74;

	public const int RESEFFECT_IMG_EFFECT_SMOKE_03 = 75;

	public const int RESEFFECT_IMG_EFFECT_SMOKE_04 = 76;

	public const int RESEFFECT_SEB_EFF01 = 1;

	public const int RESEFFECT_SEB_EFF02 = 2;

	public const int RESEFFECT_SEB_EFF03 = 3;

	public const int RESEFFECT_SEB_SATSMOKE00 = 4;

	public const int RESEFFECT_SEB_CHARGE = 5;

	public const int RESEFFECT_SEB_DROPITEM = 6;

	public const int RESEFFECT_SEB_OLD_SATSMOKE03 = 9;

	public const int RESEFFECT_SEB_CHARGEWIND = 12;

	public const int RESEFFECT_SEB_EFFECT_ATTACK_01 = 30;

	public const int RESEFFECT_SEB_EFFECT_ATTACK_02 = 31;

	public const int RESEFFECT_SEB_EFFECT_ATTACK_04 = 32;

	public const int RESEFFECT_SEB_EFFECT_AURA_01 = 33;

	public const int RESEFFECT_SEB_EFFECT_AURA_02 = 34;

	public const int RESEFFECT_SEB_EFFECT_AURA_03 = 35;

	public const int RESEFFECT_SEB_MISS = 39;

	public const int RESEFFECT_SEB_STATUSEFFECT_01 = 40;

	public const int RESEFFECT_SEB_STATUSEFFECT_02 = 41;

	public const int RESEFFECT_SEB_STATUSEFFECT_03 = 42;

	public const int RESEFFECT_SEB_STATUSEFFECT_04 = 43;

	public const int RESEFFECT_SEB_STATUSEFFECT_05 = 44;

	public const int RESEFFECT_SEB_STATUSEFFECT_06 = 45;

	public const int RESEFFECT_SEB_STATUSEFFECT_FROZON_S = 46;

	public const int RESEFFECT_SEB_EFFECT_MAGICACTIVATE = 47;

	public const int RESEFFECT_SEB_EFFECT_MAGICCIRCLE_01 = 48;

	public const int RESEFFECT_SEB_EFFECT_MAGIC_S_01 = 53;

	public const int RESEFFECT_SEB_EFFECT_MAGIC_S_02 = 54;

	public const int RESEFFECT_SEB_EFFECT_MAGIC_S_03 = 55;

	public const int RESEFFECT_SEB_EFFECT_MAGIC_S_04 = 56;

	public const int RESEFFECT_SEB_EFFECT_MAGIC_S_05 = 57;

	public const int RESEFFECT_SEB_EFFECT_MAGIC_M_01 = 58;

	public const int RESEFFECT_SEB_EFFECT_MAGIC_M_02 = 59;

	public const int RESEFFECT_SEB_EFFECT_MAGIC_M_03 = 60;

	public const int RESEFFECT_SEB_EFFECT_MAGIC_M_04 = 61;

	public const int RESEFFECT_SEB_EFFECT_MAGIC_M_05 = 62;

	public const int RESEFFECT_SEB_EFFECT_MAGIC_L_01 = 63;

	public const int RESEFFECT_SEB_EFFECT_MAGIC_L_02 = 64;

	public const int RESEFFECT_SEB_EFFECT_MAGIC_L_03 = 65;

	public const int RESEFFECT_SEB_EFFECT_MAGIC_L_04 = 66;

	public const int RESEFFECT_SEB_EFFECT_MAGIC_L_05 = 67;

	public const int RESEFFECT_SEB_EFFECT_STATUSUP = 68;

	public const int RESEFFECT_SEB_EFFECT_DBATTLE02 = 70;

	public const int RESEFFECT_SEB_EFFECT_DBATTLE01 = 71;

	public const int RESEFFECT_SEB_EFFECT_HEART = 72;

	public const int RESEFFECT_SEB_EFFECT_SMOKE_01 = 73;

	public const int RESEFFECT_SEB_EFFECT_SMOKE_02 = 74;

	public const int RESEFFECT_SEB_EFFECT_SMOKE_03 = 75;

	public const int RESEFFECT_SEB_EFFECT_SMOKE_04 = 76;

	public const int RESCHARAHEAD_SEB_NORMAL = 0;

	public const int RESCHARAHEAD_SEB_TALK = 1;

	public const int RESCHARAHEAD_SEB_SMILE = 2;

	public const int RESCHARAHEAD_SEB_SLEEP = 3;

	public const int RESCHARAHEAD_SEB_SLEEPMOUTH = 4;

	public const int RESCHARAHEAD_SEB_SURPRISE = 5;

	public const int RESCHARAHEAD_SEB_STONE = 6;

	public const int RESCHARAHEAD_SEB_CRY2 = 7;

	public const int RESBOUKENCOM_IMG_PATH_00 = 1;

	public const int RESBOUKENCOM_IMG_ARROW00 = 2;

	public const int RESBOUKENCOM_IMG_SHADOW_02 = 3;

	public const int RESBOUKENCOM_IMG_RANGE01 = 4;

	public const int RESBOUKENCOM_IMG_RANGE02 = 5;

	public const int RESBOUKENCOM_IMG_RANGE03 = 6;

	public const int RESBOUKENCOM_IMG_BUTTON01 = 7;

	public const int RESBOUKENCOM_IMG_BUTTON02 = 8;

	public const int RESBOUKENCOM_IMG_WINDOW_BASE01 = 9;

	public const int RESBOUKENCOM_IMG_WINDOW_BASE02 = 10;

	public const int RESBOUKENCOM_IMG_WINDOW_BASE03 = 11;

	public const int RESBOUKENCOM_IMG_WINDOW_TALK01 = 12;

	public const int RESBOUKENCOM_IMG_WINDOW_TALK02 = 13;

	public const int RESBOUKENCOM_IMG_BUTTON_MENU = 14;

	public const int RESBOUKENCOM_IMG_ICON_SEASON = 15;

	public const int RESBOUKENCOM_IMG_TOP_BAR = 16;

	public const int RESBOUKENCOM_IMG_TOP_CONTAINER01 = 17;

	public const int RESBOUKENCOM_IMG_TOP_CONTAINER02 = 18;

	public const int RESBOUKENCOM_IMG_TOP_CONTAINER03 = 19;

	public const int RESBOUKENCOM_IMG_TOP_METER = 20;

	public const int RESBOUKENCOM_IMG_RIVER4BLOCK_02 = 21;

	public const int RESBOUKENCOM_IMG_NPC_01 = 22;

	public const int RESBOUKENCOM_IMG_NPC_02 = 23;

	public const int RESBOUKENCOM_IMG_NPC_03 = 24;

	public const int RESBOUKENCOM_IMG_NPC_04 = 25;

	public const int RESBOUKENCOM_IMG_ITEMBOX = 35;

	public const int RESBOUKENCOM_IMG_BALOON = 36;

	public const int RESBOUKENCOM_IMG_EFFECT_FACILITY_01 = 37;

	public const int RESBOUKENCOM_IMG_EFFECT_FACILITY_02 = 38;

	public const int RESBOUKENCOM_IMG_EFFECT_FACILITY_03 = 39;

	public const int RESBOUKENCOM_IMG_EFFECT_FACILITY_04 = 40;

	public const int RESBOUKENCOM_IMG_EFFECT_FACILITY_05 = 41;

	public const int RESBOUKENCOM_IMG_EFFECT_RIVER01 = 42;

	public const int RESBOUKENCOM_IMG_NPC_05 = 43;

	public const int RESBOUKENCOM_IMG_TRANSPORT_SHIP = 44;

	public const int RESBOUKENCOM_IMG_TRANSPORT_CARRIAGE = 45;

	public const int RESBOUKENCOM_IMG_AREA_BACK = 47;

	public const int RESBOUKENCOM_IMG_GATE_GROUND = 48;

	public const int RESBOUKENCOM_IMG_CHIP_PORTOBJ = 49;

	public const int RESBOUKENCOM_IMG_RANGE04 = 50;

	public const int RESBOUKENCOM_IMG_ARROW01 = 51;

	public const int RESBOUKENCOM_IMG_FLAG_01 = 52;

	public const int RESBOUKENCOM_IMG_FLAG_02 = 53;

	public const int RESBOUKENCOM_IMG_CHOICE_CIRCLE = 54;

	public const int RESBOUKENCOM_IMG_CHOICE_CURSOR = 55;

	public const int RESBOUKENCOM_IMG_ICON_PARAMETER_01 = 56;

	public const int RESBOUKENCOM_IMG_ICON_SHOP = 57;

	public const int RESBOUKENCOM_IMG_PARAMETERBACK_DOWN = 58;

	public const int RESBOUKENCOM_IMG_PARAMETERBACK_UP = 59;

	public const int RESBOUKENCOM_IMG_PARAMETER_DOWN01 = 60;

	public const int RESBOUKENCOM_IMG_PARAMETER_UP01 = 61;

	public const int RESBOUKENCOM_IMG_EFFECT_SPARKLE01 = 62;

	public const int RESBOUKENCOM_IMG_TRANSPORT_BALLOON = 63;

	public const int RESBOUKENCOM_IMG_TRANSPORT_CARPET = 64;

	public const int RESBOUKENCOM_IMG_MAGICBALL_01 = 65;

	public const int RESBOUKENCOM_IMG_MAGICBALL_02 = 66;

	public const int RESBOUKENCOM_IMG_POPUPBAR = 68;

	public const int RESBOUKENCOM_IMG_CONDITION_BACK = 70;

	public const int RESBOUKENCOM_IMG_POPULARITY = 71;

	public const int RESBOUKENCOM_IMG_POPULARITY_WHEEL = 72;

	public const int RESBOUKENCOM_IMG_DUNGEON_CORNER = 74;

	public const int RESBOUKENCOM_IMG_DUNGEON_GOAL = 75;

	public const int RESBOUKENCOM_IMG_ICON_CHEST = 76;

	public const int RESBOUKENCOM_IMG_INN_SLEEP = 79;

	public const int RESBOUKENCOM_IMG_MAX01 = 80;

	public const int RESBOUKENCOM_IMG_ICON_PARAMETER_02 = 81;

	public const int RESBOUKENCOM_IMG_ICON_INFORMATION = 85;

	public const int RESBOUKENCOM_IMG_CHEST = 86;

	public const int RESBOUKENCOM_IMG_DUNGEON_ICONBACK = 87;

	public const int RESBOUKENCOM_IMG_QUEST_CAPTURE = 88;

	public const int RESBOUKENCOM_IMG_QUEST_CAPTUREBACK = 89;

	public const int RESBOUKENCOM_IMG_ICON_QUEST01 = 90;

	public const int RESBOUKENCOM_IMG_ICON_QUEST02 = 91;

	public const int RESBOUKENCOM_IMG_ICON_POINT01 = 92;

	public const int RESBOUKENCOM_IMG_WEAPON_ICON_AX = 93;

	public const int RESBOUKENCOM_IMG_WEAPON_ICON_BOW = 94;

	public const int RESBOUKENCOM_IMG_WEAPON_ICON_GLOBE = 95;

	public const int RESBOUKENCOM_IMG_WEAPON_ICON_GUN = 96;

	public const int RESBOUKENCOM_IMG_WEAPON_ICON_RAPIER = 97;

	public const int RESBOUKENCOM_IMG_WEAPON_ICON_SPEAR = 98;

	public const int RESBOUKENCOM_IMG_WEAPON_ICON_SWORD = 99;

	public const int RESBOUKENCOM_IMG_WEAPON_ICON_WAND = 100;

	public const int RESBOUKENCOM_IMG_NEXT = 101;

	public const int RESBOUKENCOM_IMG_NEW01 = 102;

	public const int RESBOUKENCOM_IMG_ICON_CHEST02 = 103;

	public const int RESBOUKENCOM_IMG_LEVEL01 = 104;

	public const int RESBOUKENCOM_IMG_MEDAL = 105;

	public const int RESBOUKENCOM_IMG_QUEST_TITLEBACK = 106;

	public const int RESBOUKENCOM_IMG_QUEST_WINDOW01 = 107;

	public const int RESBOUKENCOM_IMG_GET_BACK01 = 108;

	public const int RESBOUKENCOM_IMG_WND_EXP = 109;

	public const int RESBOUKENCOM_IMG_SHADOW_01 = 110;

	public const int RESBOUKENCOM_IMG_CHARABACK01 = 111;

	public const int RESBOUKENCOM_IMG_GET_BACK02 = 112;

	public const int RESBOUKENCOM_IMG_CHARABACK02 = 113;

	public const int RESBOUKENCOM_IMG_CHARABACK03 = 114;

	public const int RESBOUKENCOM_IMG_ICON_FRIENDSHIP = 115;

	public const int RESBOUKENCOM_IMG_TEXT_PARAMETER01 = 116;

	public const int RESBOUKENCOM_IMG_ARROW02 = 117;

	public const int RESBOUKENCOM_IMG_ICONBACK_EQUIP = 118;

	public const int RESBOUKENCOM_IMG_ICON_G = 119;

	public const int RESBOUKENCOM_IMG_ICONBACK_ITEM = 120;

	public const int RESBOUKENCOM_IMG_REWARD_BACK = 121;

	public const int RESBOUKENCOM_IMG_EQUIP_NO = 122;

	public const int RESBOUKENCOM_IMG_ICON_MOTIVATION = 123;

	public const int RESBOUKENCOM_IMG_ICON_PRESENT = 124;

	public const int RESBOUKENCOM_IMG_ICON_RANK = 125;

	public const int RESBOUKENCOM_IMG_ICON_WEPON = 126;

	public const int RESBOUKENCOM_IMG_PLESENT = 127;

	public const int RESBOUKENCOM_IMG_RANK_GRADE = 129;

	public const int RESBOUKENCOM_IMG_COMMON_STR01 = 136;

	public const int RESBOUKENCOM_IMG_ICON_FACE = 137;

	public const int RESBOUKENCOM_IMG_CHIP_SIDE01 = 138;

	public const int RESBOUKENCOM_IMG_ICON_SUBMENU = 139;

	public const int RESBOUKENCOM_IMG_ICON_FEATURE00 = 140;

	public const int RESBOUKENCOM_IMG_CONDITION_BACK02 = 141;

	public const int RESBOUKENCOM_IMG_PRESENTBACK02 = 142;

	public const int RESBOUKENCOM_IMG_ICON_STAR = 143;

	public const int RESBOUKENCOM_IMG_WINDOW_TALK04 = 144;

	public const int RESBOUKENCOM_IMG_ICON_PLACE = 145;

	public const int RESBOUKENCOM_IMG_MAIN_TUTORIALBACK = 146;

	public const int RESBOUKENCOM_IMG_GAGE_REVIEW = 147;

	public const int RESBOUKENCOM_IMG_BUILT = 148;

	public const int RESBOUKENCOM_IMG_AWARD_BACK = 149;

	public const int RESBOUKENCOM_IMG_ICON_TUTORIAL = 153;

	public const int RESBOUKENCOM_IMG_POPUPBER02 = 154;

	public const int RESBOUKENCOM_IMG_EXPENSES_BACK = 155;

	public const int RESBOUKENCOM_IMG_EXPENSES_MONTHBACK = 156;

	public const int RESBOUKENCOM_IMG_GET = 157;

	public const int RESBOUKENCOM_IMG_AREA_CLOUD01 = 158;

	public const int RESBOUKENCOM_IMG_AREA_CLOUD02 = 159;

	public const int RESBOUKENCOM_IMG_BUILD_TAB = 160;

	public const int RESBOUKENCOM_IMG_BUILD_SIZE = 162;

	public const int RESBOUKENCOM_IMG_ICON_COMPATIBLE = 163;

	public const int RESBOUKENCOM_IMG_BUILD_BUTTON01 = 164;

	public const int RESBOUKENCOM_IMG_DESTRUCT00 = 165;

	public const int RESBOUKENCOM_IMG_MOVE = 166;

	public const int RESBOUKENCOM_IMG_BREAK = 167;

	public const int RESBOUKENCOM_IMG_RANGE05 = 168;

	public const int RESBOUKENCOM_IMG_POPULARITY_GAGE02 = 169;

	public const int RESBOUKENCOM_IMG_ICON_FLAG = 170;

	public const int RESBOUKENCOM_IMG_CLEAR = 171;

	public const int RESBOUKENCOM_IMG_UNKNOWN = 172;

	public const int RESBOUKENCOM_IMG_COMPATIBLE = 173;

	public const int RESBOUKENCOM_IMG_LOAD = 175;

	public const int RESBOUKENCOM_IMG_APPLICATION01 = 176;

	public const int RESBOUKENCOM_IMG_APPLICATION02 = 177;

	public const int RESBOUKENCOM_IMG_ICON_SHOP02 = 179;

	public const int RESBOUKENCOM_IMG_BONUS01 = 180;

	public const int RESBOUKENCOM_IMG_ARROW03 = 181;

	public const int RESBOUKENCOM_IMG_EFF_CURTAINBACK = 182;

	public const int RESBOUKENCOM_IMG_PARTNER = 183;

	public const int RESBOUKENCOM_IMG_ICON_SHOPTOP = 184;

	public const int RESBOUKENCOM_IMG_SHOP_STR = 185;

	public const int RESBOUKENCOM_IMG_METER_EVENT = 186;

	public const int RESBOUKENCOM_IMG_TOURNAMENTENTRYABLE_BACK = 187;

	public const int RESBOUKENCOM_IMG_ICON_INDICATE = 188;

	public const int RESBOUKENCOM_IMG_STATUS = 189;

	public const int RESBOUKENCOM_IMG_LEVELUP01 = 190;

	public const int RESBOUKENCOM_IMG_ICON_PROTECTOR = 194;

	public const int RESBOUKENCOM_IMG_ICON_ACCESSORY = 198;

	public const int RESBOUKENCOM_IMG_ICON_ITEM01 = 200;

	public const int RESBOUKENCOM_IMG_ICON_ITEM02 = 204;

	public const int RESBOUKENCOM_IMG_BTM_BER01 = 207;

	public const int RESBOUKENCOM_IMG_BTM_BER02 = 208;

	public const int RESBOUKENCOM_IMG_STUDY_METER = 209;

	public const int RESBOUKENCOM_IMG_RARITY = 213;

	public const int RESBOUKENCOM_IMG_RIBBON = 214;

	public const int RESBOUKENCOM_IMG_FUKIDASHI01 = 215;

	public const int RESBOUKENCOM_IMG_FUKIDASHI02 = 216;

	public const int RESBOUKENCOM_IMG_GAUGE_WORK = 217;

	public const int RESBOUKENCOM_IMG_WORK_BACK = 218;

	public const int RESBOUKENCOM_IMG_ATTENTION = 219;

	public const int RESBOUKENCOM_IMG_GET2 = 220;

	public const int RESBOUKENCOM_IMG_BUILD_BUILDABLE_ENTRANCE01 = 221;

	public const int RESBOUKENCOM_IMG_MAGICPOT_CHARACTER = 222;

	public const int RESBOUKENCOM_IMG_MAGICPOT_DONE = 223;

	public const int RESBOUKENCOM_IMG_MAGICPOT_FIRE = 224;

	public const int RESBOUKENCOM_IMG_MAGICPOT_POT = 225;

	public const int RESBOUKENCOM_IMG_MAGICPOT_STEAM = 226;

	public const int RESBOUKENCOM_IMG_MAGICPOT_STEP = 227;

	public const int RESBOUKENCOM_IMG_MAGICPOT_STICK = 228;

	public const int RESBOUKENCOM_IMG_MAGICPOT_SWEAT = 229;

	public const int RESBOUKENCOM_IMG_MAGICPOT_TEXTBACK = 230;

	public const int RESBOUKENCOM_IMG_MAGICPOT_BADGE = 231;

	public const int RESBOUKENCOM_IMG_MAGICPOT_SIMMERBACK = 232;

	public const int RESBOUKENCOM_IMG_BTM_BER03 = 233;

	public const int RESBOUKENCOM_IMG_BTM_BER04 = 234;

	public const int RESBOUKENCOM_IMG_TAB01 = 235;

	public const int RESBOUKENCOM_IMG_PRESENT_PANEL = 236;

	public const int RESBOUKENCOM_IMG_ICON_RANKUP = 237;

	public const int RESBOUKENCOM_IMG_RANKUP_BACK01 = 238;

	public const int RESBOUKENCOM_IMG_EFFECT_HALO = 239;

	public const int RESBOUKENCOM_IMG_NEWS_BACK = 240;

	public const int RESBOUKENCOM_IMG_KEYLOCK00 = 241;

	public const int RESBOUKENCOM_IMG_MVPICON = 242;

	public const int RESBOUKENCOM_IMG_VICTORY_BACK = 243;

	public const int RESBOUKENCOM_IMG_CERRIFICATION_BACK = 244;

	public const int RESBOUKENCOM_IMG_TITLEBACK01 = 245;

	public const int RESBOUKENCOM_IMG_HIGHSCORE_BACK = 246;

	public const int RESBOUKENCOM_IMG_PRISE_BACK = 247;

	public const int RESBOUKENCOM_IMG_EFFECT_SPARKLE02 = 249;

	public const int RESBOUKENCOM_IMG_ORE = 250;

	public const int RESBOUKENCOM_IMG_NPC_06 = 251;

	public const int RESBOUKENCOM_IMG_NPC_07 = 252;

	public const int RESBOUKENCOM_IMG_ACHIEVED_L = 253;

	public const int RESBOUKENCOM_IMG_TEST_BACK02 = 254;

	public const int RESBOUKENCOM_IMG_ICON_QUESTION = 255;

	public const int RESBOUKENCOM_IMG_FUKIDASHI_KUTI02 = 256;

	public const int RESBOUKENCOM_IMG_BUTTON_S = 257;

	public const int RESBOUKENCOM_IMG_MIDASHI_BACK = 258;

	public const int RESBOUKENCOM_IMG_EVENT_HOLD01 = 259;

	public const int RESBOUKENCOM_IMG_EVENT_HOLD02 = 260;

	public const int RESBOUKENCOM_IMG_EVENT_HOLD03 = 261;

	public const int RESBOUKENCOM_IMG_BOOKMAEK = 262;

	public const int RESBOUKENCOM_IMG_ICON_UNKNOWN = 263;

	public const int RESBOUKENCOM_IMG_WINDOW_ENCYCLOPEDIA01 = 264;

	public const int RESBOUKENCOM_IMG_WINDOW_ENCYCLOPEDIA02 = 265;

	public const int RESBOUKENCOM_IMG_INN_MAX = 266;

	public const int RESBOUKENCOM_IMG_POPUPBER03 = 267;

	public const int RESBOUKENCOM_IMG_POPUPBER04 = 268;

	public const int RESBOUKENCOM_IMG_TRANSPORT_AIRSHIP = 269;

	public const int RESBOUKENCOM_IMG_PRISE_BACK02 = 271;

	public const int RESBOUKENCOM_IMG_CLEAR01 = 272;

	public const int RESBOUKENCOM_IMG_RANK_STEAR03 = 273;

	public const int RESBOUKENCOM_IMG_TEST_BADGE = 274;

	public const int RESBOUKENCOM_IMG_TEST_SIMMERBACK = 275;

	public const int RESBOUKENCOM_IMG_SHADOW_AIRSHIP = 276;

	public const int RESBOUKENCOM_IMG_SHADOW_BALLOON = 277;

	public const int RESBOUKENCOM_IMG_SHADOW_CARRIAGE = 278;

	public const int RESBOUKENCOM_IMG_ICON_FEATURE001 = 279;

	public const int RESBOUKENCOM_IMG_ICON_FEATURE002 = 282;

	public const int RESBOUKENCOM_IMG_LEVELUP02 = 285;

	public const int RESBOUKENCOM_IMG_MAGICPOT_BADGE02 = 286;

	public const int RESBOUKENCOM_IMG_MAGICPOT_SIMMERBACK02 = 287;

	public const int RESBOUKENCOM_IMG_ICON_TAMER = 288;

	public const int RESBOUKENCOM_IMG_RESTBAR00 = 289;

	public const int RESBOUKENCOM_IMG_RESTBAR01 = 290;

	public const int RESBOUKENCOM_IMG_APPLICATION03 = 291;

	public const int RESBOUKENCOM_IMG_APPLICATION04 = 292;

	public const int RESBOUKENCOM_IMG_RESTBAR02 = 293;

	public const int RESBOUKENCOM_IMG_ICON_CONDITION01 = 294;

	public const int RESBOUKENCOM_IMG_ICON_CONDITION02 = 295;

	public const int RESBOUKENCOM_IMG_STAR_SMALL = 296;

	public const int RESBOUKENCOM_IMG_ICON_HOUSE = 297;

	public const int RESBOUKENCOM_SEB_PATH_00 = 1;

	public const int RESBOUKENCOM_SEB_ARROW00 = 2;

	public const int RESBOUKENCOM_SEB_SHADOW_02 = 3;

	public const int RESBOUKENCOM_SEB_RANGE01 = 4;

	public const int RESBOUKENCOM_SEB_RANGE02 = 5;

	public const int RESBOUKENCOM_SEB_RANGE03 = 6;

	public const int RESBOUKENCOM_SEB_BUTTON02 = 8;

	public const int RESBOUKENCOM_SEB_BUTTON_MENU = 14;

	public const int RESBOUKENCOM_SEB_ICON_SEASON = 15;

	public const int RESBOUKENCOM_SEB_NPC_APPLAUSE = 22;

	public const int RESBOUKENCOM_SEB_NPC_CHEER = 23;

	public const int RESBOUKENCOM_SEB_NPC_CHEER2 = 24;

	public const int RESBOUKENCOM_SEB_NPC_CRY = 25;

	public const int RESBOUKENCOM_SEB_NPC_GLAD_FRONT = 26;

	public const int RESBOUKENCOM_SEB_NPC_GOOD = 27;

	public const int RESBOUKENCOM_SEB_NPC_SPECIAL = 28;

	public const int RESBOUKENCOM_SEB_NPC_STAND = 29;

	public const int RESBOUKENCOM_SEB_NPC_WALK = 30;

	public const int RESBOUKENCOM_SEB_NPC_PASS = 31;

	public const int RESBOUKENCOM_SEB_NPC_THINK = 32;

	public const int RESBOUKENCOM_SEB_NPC_SMILE = 33;

	public const int RESBOUKENCOM_SEB_ITEMBOX = 35;

	public const int RESBOUKENCOM_SEB_BALOON = 36;

	public const int RESBOUKENCOM_SEB_EFFECT_FACILITY_01 = 37;

	public const int RESBOUKENCOM_SEB_EFFECT_FACILITY_02 = 38;

	public const int RESBOUKENCOM_SEB_EFFECT_FACILITY_03 = 39;

	public const int RESBOUKENCOM_SEB_EFFECT_FACILITY_04 = 40;

	public const int RESBOUKENCOM_SEB_EFFECT_FACILITY_05 = 41;

	public const int RESBOUKENCOM_SEB_EFFECT_RIVER01 = 42;

	public const int RESBOUKENCOM_SEB_TRANSPORT_SHIP = 44;

	public const int RESBOUKENCOM_SEB_TRANSPORT_CARRIAGE = 45;

	public const int RESBOUKENCOM_SEB_TRANSPORT_SHIP2 = 46;

	public const int RESBOUKENCOM_SEB_GATE_GROUND = 48;

	public const int RESBOUKENCOM_SEB_CHIP_PORTOBJ = 49;

	public const int RESBOUKENCOM_SEB_RANGE04 = 50;

	public const int RESBOUKENCOM_SEB_ARROW01 = 51;

	public const int RESBOUKENCOM_SEB_FLAG_01 = 52;

	public const int RESBOUKENCOM_SEB_FLAG_02 = 53;

	public const int RESBOUKENCOM_SEB_CHOICE_CIRCLE = 54;

	public const int RESBOUKENCOM_SEB_CHOICE_CURSOR = 55;

	public const int RESBOUKENCOM_SEB_ICON_PARAMETER_01 = 56;

	public const int RESBOUKENCOM_SEB_ICON_SHOP = 57;

	public const int RESBOUKENCOM_SEB_PARAMETERBACK_DOWN = 58;

	public const int RESBOUKENCOM_SEB_PARAMETERBACK_UP = 59;

	public const int RESBOUKENCOM_SEB_PARAMETER_DOWN01 = 60;

	public const int RESBOUKENCOM_SEB_PARAMETER_UP01 = 61;

	public const int RESBOUKENCOM_SEB_EFFECT_SPARKLE01 = 62;

	public const int RESBOUKENCOM_SEB_TRANSPORT_BALLOON = 63;

	public const int RESBOUKENCOM_SEB_TRANSPORT_CARPET = 64;

	public const int RESBOUKENCOM_SEB_MAGICBALL_01 = 65;

	public const int RESBOUKENCOM_SEB_MAGICBALL_02 = 66;

	public const int RESBOUKENCOM_SEB_CONDITION_BACK = 70;

	public const int RESBOUKENCOM_SEB_POPULARITY = 71;

	public const int RESBOUKENCOM_SEB_DUNGEON_CORNER = 74;

	public const int RESBOUKENCOM_SEB_DUNGEON_GOAL = 75;

	public const int RESBOUKENCOM_SEB_ICON_CHEST = 76;

	public const int RESBOUKENCOM_SEB_ICON_PARAMETER_02 = 81;

	public const int RESBOUKENCOM_SEB_ICON_INFORMATION = 85;

	public const int RESBOUKENCOM_SEB_CHEST = 86;

	public const int RESBOUKENCOM_SEB_ICON_QUEST01 = 90;

	public const int RESBOUKENCOM_SEB_ICON_QUEST02 = 91;

	public const int RESBOUKENCOM_SEB_ICON_POINT01 = 92;

	public const int RESBOUKENCOM_SEB_WEAPON_ICON_AX = 93;

	public const int RESBOUKENCOM_SEB_WEAPON_ICON_BOW = 94;

	public const int RESBOUKENCOM_SEB_WEAPON_ICON_GLOBE = 95;

	public const int RESBOUKENCOM_SEB_WEAPON_ICON_GUN = 96;

	public const int RESBOUKENCOM_SEB_WEAPON_ICON_RAPIER = 97;

	public const int RESBOUKENCOM_SEB_WEAPON_ICON_SPEAR = 98;

	public const int RESBOUKENCOM_SEB_WEAPON_ICON_SWORD = 99;

	public const int RESBOUKENCOM_SEB_WEAPON_ICON_WAND = 100;

	public const int RESBOUKENCOM_SEB_NEXT = 101;

	public const int RESBOUKENCOM_SEB_NEW01 = 102;

	public const int RESBOUKENCOM_SEB_ICON_CHEST02 = 103;

	public const int RESBOUKENCOM_SEB_LEVEL01 = 104;

	public const int RESBOUKENCOM_SEB_MEDAL = 105;

	public const int RESBOUKENCOM_SEB_WND_EXP = 109;

	public const int RESBOUKENCOM_SEB_SHADOW_01 = 110;

	public const int RESBOUKENCOM_SEB_ICON_FRIENDSHIP = 115;

	public const int RESBOUKENCOM_SEB_TEXT_PARAMETER01 = 116;

	public const int RESBOUKENCOM_SEB_ARROW02 = 117;

	public const int RESBOUKENCOM_SEB_ICONBACK_EQUIP = 118;

	public const int RESBOUKENCOM_SEB_ICON_G = 119;

	public const int RESBOUKENCOM_SEB_ICONBACK_ITEM = 120;

	public const int RESBOUKENCOM_SEB_REWARD_BACK = 121;

	public const int RESBOUKENCOM_SEB_ICON_MOTIVATION = 123;

	public const int RESBOUKENCOM_SEB_ICON_PRESENT = 124;

	public const int RESBOUKENCOM_SEB_ICON_RANK = 125;

	public const int RESBOUKENCOM_SEB_ICON_WEPON = 126;

	public const int RESBOUKENCOM_SEB_PLESENT = 127;

	public const int RESBOUKENCOM_SEB_RANK_GRADE = 129;

	public const int RESBOUKENCOM_SEB_ICON_FACE = 137;

	public const int RESBOUKENCOM_SEB_CHIP_SIDE01 = 138;

	public const int RESBOUKENCOM_SEB_ICON_SUBMENU = 139;

	public const int RESBOUKENCOM_SEB_ICON_FEATURE00 = 140;

	public const int RESBOUKENCOM_SEB_ICON_STAR = 143;

	public const int RESBOUKENCOM_SEB_ICON_PLACE = 145;

	public const int RESBOUKENCOM_SEB_BUILT = 148;

	public const int RESBOUKENCOM_SEB_GET = 157;

	public const int RESBOUKENCOM_SEB_BUILD_TAB = 160;

	public const int RESBOUKENCOM_SEB_BUILD_SIZE = 162;

	public const int RESBOUKENCOM_SEB_ICON_COMPATIBLE = 163;

	public const int RESBOUKENCOM_SEB_BUILD_BUTTON01 = 164;

	public const int RESBOUKENCOM_SEB_DESTRUCT00 = 165;

	public const int RESBOUKENCOM_SEB_MOVE = 166;

	public const int RESBOUKENCOM_SEB_BREAK = 167;

	public const int RESBOUKENCOM_SEB_RANGE05 = 168;

	public const int RESBOUKENCOM_SEB_UNKNOWN = 172;

	public const int RESBOUKENCOM_SEB_LOAD = 175;

	public const int RESBOUKENCOM_SEB_APPLICATION01 = 176;

	public const int RESBOUKENCOM_SEB_ICON_SHOP02 = 179;

	public const int RESBOUKENCOM_SEB_ARROW03 = 181;

	public const int RESBOUKENCOM_SEB_EFF_CURTAINBACK = 182;

	public const int RESBOUKENCOM_SEB_ICON_SHOPTOP = 184;

	public const int RESBOUKENCOM_SEB_SHOP_STR = 185;

	public const int RESBOUKENCOM_SEB_ICON_INDICATE = 188;

	public const int RESBOUKENCOM_SEB_STATUS = 189;

	public const int RESBOUKENCOM_SEB_LEVELUP01 = 190;

	public const int RESBOUKENCOM_SEB_ICON_PROTECTOR00 = 194;

	public const int RESBOUKENCOM_SEB_ICON_PROTECTOR01 = 195;

	public const int RESBOUKENCOM_SEB_ICON_PROTECTOR02 = 196;

	public const int RESBOUKENCOM_SEB_ICON_PROTECTOR03 = 197;

	public const int RESBOUKENCOM_SEB_ICON_ACCESSORY00 = 198;

	public const int RESBOUKENCOM_SEB_ICON_ACCESSORY01 = 199;

	public const int RESBOUKENCOM_SEB_ICON_ITEM01_00 = 200;

	public const int RESBOUKENCOM_SEB_ICON_ITEM01_01 = 201;

	public const int RESBOUKENCOM_SEB_ICON_ITEM01_02 = 202;

	public const int RESBOUKENCOM_SEB_ICON_ITEM01_03 = 203;

	public const int RESBOUKENCOM_SEB_ICON_ITEM02_00 = 204;

	public const int RESBOUKENCOM_SEB_ICON_ITEM02_01 = 205;

	public const int RESBOUKENCOM_SEB_ICON_ITEM02_02 = 206;

	public const int RESBOUKENCOM_SEB_FUKIDASHI01 = 215;

	public const int RESBOUKENCOM_SEB_BUILD_BUILDABLE_ENTRANCE01 = 221;

	public const int RESBOUKENCOM_SEB_MAGICPOT_CHARACTER = 222;

	public const int RESBOUKENCOM_SEB_MAGICPOT_FIRE = 224;

	public const int RESBOUKENCOM_SEB_MAGICPOT_POT = 225;

	public const int RESBOUKENCOM_SEB_MAGICPOT_STEAM = 226;

	public const int RESBOUKENCOM_SEB_MAGICPOT_STEP = 227;

	public const int RESBOUKENCOM_SEB_MAGICPOT_STICK = 228;

	public const int RESBOUKENCOM_SEB_TAB01 = 235;

	public const int RESBOUKENCOM_SEB_ICON_RANKUP = 237;

	public const int RESBOUKENCOM_SEB_MVPICON = 242;

	public const int RESBOUKENCOM_SEB_EFFECT_SPARKLE02 = 249;

	public const int RESBOUKENCOM_SEB_ORE = 250;

	public const int RESBOUKENCOM_SEB_ACHIEVED_L = 253;

	public const int RESBOUKENCOM_SEB_BOOKMAEK = 262;

	public const int RESBOUKENCOM_SEB_TRANSPORT_AIRSHIP = 269;

	public const int RESBOUKENCOM_SEB_SHADOW_AIRSHIP = 276;

	public const int RESBOUKENCOM_SEB_SHADOW_BALLOON = 277;

	public const int RESBOUKENCOM_SEB_SHADOW_CARRIAGE = 278;

	public const int RESBOUKENCOM_SEB_ICON_FEATURE001_00 = 279;

	public const int RESBOUKENCOM_SEB_ICON_FEATURE001_01 = 280;

	public const int RESBOUKENCOM_SEB_ICON_FEATURE001_02 = 281;

	public const int RESBOUKENCOM_SEB_ICON_FEATURE002_00 = 282;

	public const int RESBOUKENCOM_SEB_ICON_FEATURE002_01 = 283;

	public const int RESBOUKENCOM_SEB_ICON_FEATURE002_02 = 284;

	public const int RESBOUKENCOM_SEB_LEVELUP02 = 285;

	public const int RESBOUKENCOM_SEB_APPLICATION04 = 292;

	public const int RESBOUKENCOM_SEB_ICON_CONDITION01 = 294;

	public const int RESBOUKENCOM_SEB_ICON_CONDITION02 = 295;

	public const int RESBOUKENCOM_SEB_STAR_SMALL = 296;

	public const int RESBOUKENCOM_SEB_JOB_MASTER_WINDOW = 297;

	public const int RESGATE_SEB_FENCE_01 = 0;

	public const int RESGATE_SEB_GATE_02 = 51;

	public const int RESRANKUP_IMG_CONFETTI = 0;

	public const int RESRANKUP_IMG_PRESENT_LIGHT = 6;

	public const int RESRANKUP_IMG_PRESENT_TITLEBACK = 10;

	public const int RESRANKUP_IMG_FIREWORKS = 13;

	public const int RESRANKUP_IMG_FIREWORKS_RISING = 14;

	public const int RESRANKUP_IMG_PRESENT_BACK02 = 16;

	public const int RESRANKUP_IMG_PRESENT_TEXTBACK = 18;

	public const int RESRANKUP_IMG_PRESENT_BACK05 = 21;

	public const int RESRANKUP_IMG_PRESENT_BACK07 = 25;

	public const int RESRANKUP_IMG_PRESENT_BACK08 = 26;

	public const int RESRANKUP_SEB_FIREWORKS = 13;

	public const int RESRANKUP_SEB_FIREWORKS_RISING = 14;

	public const int RESDUNGEON_SEB_DUNGEON_BACK01 = 1;

	public const int RESIMAGEELSE_IMG_CHIP1_PORT01 = 4;

	public const int RESIMAGEELSE_SEB_CHIP1_PORT01 = 4;

	public const int RESFREEPLAY_IMG_FREEPLAY_ICONKAIRO = 0;

	public const int RESFREEPLAY_IMG_FREEPLAY_MENUTAB2 = 1;

	public const int RESFREEPLAY_SEB_FREEPLAY_ICONKAIRO = 0;

	public const int RESFREEPLAY_SEB_FREEPLAY_MENUTAB2 = 1;

	public ResourceManager resCom_;

	public ResourceManager resComNumber_;

	public ResourceManager resCom2_;

	public ResourceManager resMapChip_;

	public ResourceManager resEvent_;

	public ResourceManager resMonster_;

	public ResourceManager resEffect_;

	public ResourceManager resCharaBody_;

	public ResourceManager resCharaHand_;

	public ResourceManager resCharaHat_;

	public ResourceManager resCharaHead_;

	public ResourceManager resWeapon_;

	public ResourceManager resWeaponEffect_;

	public ResourceManager resGate_;

	public ResourceManager resRankUp_;

	public ResourceManager resImageElse_;

	public ResourceManager resGuest_;

	public ResourceManager resDungeon_;

	public ResourceManager resBoukenCom_;

	public ResourceManager resFreePlay_;

	public static readonly string[][] SOUND_FILENAME;

	public const int RESSOUND_SND_BGM_DUNGEON_BATTLE = 0;

	public const int RESSOUND_SND_BGM_DUNGEON_BOSS = 1;

	public const int RESSOUND_SND_BGM_DUNGEON_MAGICPOT = 2;

	public const int RESSOUND_SND_BGM_DUNGEON_MAIN1 = 3;

	public const int RESSOUND_SND_BGM_DUNGEON_MAIN2 = 4;

	public const int RESSOUND_SND_BGM_DUNGEON_MINIGAME = 5;

	public const int RESSOUND_SND_BGM_DUNGEON_TITLE = 6;

	public const int RESSOUND_SND_JINGLE_DUNGEON_HAPPY = 7;

	public const int RESSOUND_SND_JINGLE_DUNGEON_RANKUP = 8;

	public const int RESSOUND_SND_JINGLE_DUNGEON_SAD = 9;

	public const int RESSOUND_SND_BGM_HAPPY = 10;

	public const int RESSOUND_SND_SE_YOROKOBI_SHORT = 11;

	public const int RESSOUND_SND_06DECIDE = 12;

	public const int RESSOUND_SND_SE_KIRAN1 = 13;

	public const int RESSOUND_SND_SE_MISS = 14;

	public const int RESSOUND_SND_SE_MAGICSTART = 15;

	public const int RESSOUND_SND_SE_BU = 16;

	public const int RESSOUND_SND_SE_B00_CHARGE1 = 17;

	public const int RESSOUND_SND_SE_B01_CHARGE2 = 18;

	public const int RESSOUND_SND_SE_B02_SLASH = 19;

	public const int RESSOUND_SND_SE_B03_SPEAR = 20;

	public const int RESSOUND_SND_SE_MA_HEAL00 = 21;

	public const int RESSOUND_SND_SE_MA_FIRE00 = 22;

	public const int RESSOUND_SND_SE_MA_ICE00 = 23;

	public const int RESSOUND_SND_SE_MA_LIGHTING00 = 24;

	public const int RESSOUND_SND_SE_LVUP = 25;

	public const int RESSOUND_SND_SE_07 = 26;

	public const int RESSOUND_SND_SE_08 = 27;

	public const int RESSOUND_SND_SE_04 = 28;

	public const int RESSOUND_SND_SE_05 = 29;

	public const int RESSOUND_SND_SE_KIRAN2 = 30;

	public const int RESSOUND_SND_SE_ITEMGOLD = 31;

	public const int RESSOUND_SND_BGM_POOL_LOOP = 32;

	public const int RESSOUND_SND_SE_PINGPONG = 33;

	public const int RESSOUND_SND_SE_PURIN_A = 34;

	public const int RESSOUND_SND_SE_GUN00 = 35;

	public const int RESSOUND_SND_SE_GUN01 = 36;

	public const int RESSOUND_SND_SE_GUN02 = 37;

	public const int RESSOUND_SND_SE_HAPPY_SHORT = 38;

	public const int RESSOUND_SND_SE_SAD_SHORT = 39;

	public const int RESSOUND_SND_SE_BATTLE_INTRO1 = 40;

	public const int RESSOUND_SND_BGM_UKIUKI = 41;

	public const int RESSOUND_SND_JINGLE_DUNGEON_HAPPY2 = 42;

	public static readonly int[] BGM;

	public static readonly int[] SE;

	public static readonly int[] SHOP_SE;

	public int shopSeIndex;

	public ResourceManager resSound_;

	public const int SOFT_NONE = 0;

	public const int SOFT_END = 1;

	public const int SOFT_MODORU = 2;

	public const int SOFT_SAVE = 3;

	public const int SOFT_MENU = 4;

	public const int SOFT_SITE = 5;

	public const int SOFT_CHANGE = 6;

	public const int SOFT_INFO = 7;

	public const int SOFT_SCOPE = 8;

	public const int SOFT_ROTATE = 9;

	public const int SOFT_DISCONTINUE = 10;

	public const int SOFT_JOBCHANGE = 11;

	public const int SOFT_START = 12;

	public const int SOFT_CANCEL = 13;

	public const int SOFT_ADJUST = 14;

	public const int SOFT_REMOVE = 15;

	public const int SOFT_DECIDE = 16;

	public const int SOFT_CHANGENAME = 17;

	public const int SOFT_ATTRIBUTE = 18;

	public const int SOFT_ALLINFO = 19;

	public const int SOFT_MONSTER = 20;

	public const int SOFT_PARTNER = 21;

	public const int SOFT_SORT = 22;

	public const int SOFT_PRODUCT = 23;

	public static readonly string[] softLabels_;

	public const int SYSSAVEP_END = 0;

	public static readonly Property[] defSysSaveP_;

	public const int SYSSAVEI_VER = 0;

	public const int SYSSAVEI_FLAG = 1;

	public const int SYSSAVEI_DLCNT = 2;

	public const int SYSSAVEI_BGM_LEVEL = 3;

	public const int SYSSAVEI_SE_LEVEL = 4;

	public const int SYSSAVEI_REGIST_WAIT = 5;

	public const int SYSSAVEI_SAVE1_DATE = 6;

	public const int SYSSAVEI_SAVE2_DATE = 7;

	public const int SYSSAVEI_CURRENT_SAVE = 8;

	public const int SYSSAVEI_OPEN_HIGHSPEED = 9;

	public const int SYSSAVEI_TROPHY = 10;

	public const int SYSSAVEI_AUTO1_DATE = 11;

	public const int SYSSAVEI_AUTO2_DATE = 12;

	public const int SYSSAVEI_SCREEN_ORIENTATION = 13;

	public const int SYSSAVEI_CURRENCY = 14;

	public const int SYSSAVEI_PADMODE = 15;

	public const int SYSSAVEI_ENDING = 16;

	public const int SYSSAVEI_REVIEWED = 17;

	public const int SYSSAVEI_REVIEWED_GET_PREZENT = 18;

	public const int SYSSAVEI_END = 19;

	public static readonly int[] defSysSaveI_;

	public const int SYSSAVEL_HIGHSCORE = 0;

	public const int SYSSAVEL_NET_HIGHSCORE = 1;

	public const int SYSSAVEL_MONEY_HIGHSCORE = 2;

	public const int SYSSAVEL_MONEY_NET_HIGHSCORE = 3;

	public const int SYSSAVEL_END = 4;

	public static readonly long[] defSysSaveL_;

	public const int SYSSAVE_FLAG_RES_DOWNLOADED = 1;

	public const int SYSSAVES_HIGHSCORE_NAME = 0;

	public const int SYSSAVES_MONEY_HIGHSCORE_NAME = 1;

	public const int SYSSAVES_SAVE1_NAME = 2;

	public const int SYSSAVES_SAVE2_NAME = 3;

	public const int SYSSAVES_SAVE1_MONEY = 4;

	public const int SYSSAVES_SAVE2_MONEY = 5;

	public const int SYSSAVES_AUTO1_NAME = 6;

	public const int SYSSAVES_AUTO2_NAME = 7;

	public const int SYSSAVES_AUTO1_MONEY = 8;

	public const int SYSSAVES_AUTO2_MONEY = 9;

	public const int SYSSAVES_ERROR = 10;

	public const int SYSSAVES_ERROR_MATCH = 11;

	public const int SYSSAVES_END = 12;

	public static readonly string[] defSysSaveS_;

	public const int SYSSAVEB_WORK = 0;

	public const int SYSSAVEB_WORLDMAPDATA = 1;

	public const int SYSSAVEB_IMG_ATLAS = 2;

	public const int SYSSAVEB_CONTINU_TENANT = 3;

	public const int SYSSAVEB_CONTINU_JOB = 4;

	public const int SYSSAVEB_CONTINU_WEAPON = 5;

	public const int SYSSAVEB_END = 6;

	public static readonly byte[][] defSysSaveB_;

	public Property sysSave_;

	public const int DATA_CHIP = 0;

	public const int DATA_EVENT = 1;

	public const int DATA_TALK = 2;

	public const int DATA_FURNITURE = 3;

	public const int DATA_FURNITURESET = 4;

	public const int SAVEP_EVENT_NUM = 0;

	public const int SAVEP_EVENT_NUM1 = 1;

	public const int SAVEP_EVENT_NUM2 = 2;

	public const int SAVEP_END = 3;

	public static readonly Property[] defSaveP_;

	public const int SAVEI_SAVEVER = 0;

	public const int SAVEI_YEAR = 1;

	public const int SAVEI_MONTH = 2;

	public const int SAVEI_WEEK = 3;

	public const int SAVEI_TIME = 4;

	public const int SAVEI_TIME_OLD = 5;

	public const int SAVEI_GAMESEC = 6;

	public const int SAVEI_CUSTOMER_INSTORE = 7;

	public const int SAVEI_FLAG = 8;

	public const int SAVEI_RIDE_TALK_CHARA = 9;

	public const int SAVEI_MAIN_BGM_GRADE = 10;

	public const int SAVEI_REPORT = 11;

	public const int SAVEI_QUALITY = 12;

	public const int SAVEI_GAME_SPEED = 13;

	public const int SAVEI_ENDING = 14;

	public const int SAVEI_SAVEDATA_VERSION = 15;

	public const int SAVEI_END = 16;

	public static readonly int[] defSaveI_;

	public const int FLAG_REPORTER = 1;

	public const int SAVEL_MONEY = 0;

	public const int SAVEL_PR = 1;

	public const int SAVEL_VTR = 2;

	public const int SAVEL_END = 3;

	public static readonly long[] defSaveL_;

	public const int SAVES_NAME = 0;

	public const int SAVES_END = 1;

	public static readonly string[] defSaveS_;

	public const int SAVEB_MAP = 0;

	public const int SAVEB_ACCESSORYDATA = 1;

	public const int SAVEB_AREACHARADATA = 2;

	public const int SAVEB_ARMOURDATA = 3;

	public const int SAVEB_ASEVENTDATA = 4;

	public const int SAVEB_ATTRIBUTEDATA = 5;

	public const int SAVEB_CHARADATA = 6;

	public const int SAVEB_CONTESTDATA = 7;

	public const int SAVEB_GUESTDATA = 8;

	public const int SAVEB_ITEMDATA = 9;

	public const int SAVEB_JOBDATA = 10;

	public const int SAVEB_MPOTRECIPEDATA = 11;

	public const int SAVEB_MONSTERDATA = 12;

	public const int SAVEB_POPULARBONUSDATA = 13;

	public const int SAVEB_QUESTDATA = 14;

	public const int SAVEB_RANKUPTERMDATA = 15;

	public const int SAVEB_TENANTDATA = 16;

	public const int SAVEB_TUTORIALDATA = 17;

	public const int SAVEB_WEAPONDATA = 18;

	public const int SAVEB_WORLDMAPDATA = 19;

	public const int SAVEB_NICKNAMEDATA = 20;

	public const int SAVEB_TITLEDICTIONARYDATA = 21;

	public const int SAVEB_DELAY_EVENTS = 22;

	public const int SAVEB_CAMERA = 23;

	public const int SAVEB_CHARA_HUMAN = 24;

	public const int SAVEB_CHARA_MONSTER = 25;

	public const int SAVEB_CHARA_GUEST = 26;

	public const int SAVEB_CHARA_VEHICLE = 27;

	public const int SAVEB_GROUP = 28;

	public const int SAVEB_MAA = 29;

	public const int SAVEB_MISSIBLEOBJ = 30;

	public const int SAVEB_ITEM = 31;

	public const int SAVEB_QUEST = 32;

	public const int SAVEB_TENANT = 33;

	public const int SAVEB_USERDATA = 34;

	public const int SAVEB_SAVELAST = 35;

	public const int SAVEB_WORLDMAP00 = 36;

	public const int SAVEB_WORLDMAP01 = 37;

	public const int SAVEB_WORLDMAP02 = 38;

	public const int SAVEB_WORLDMAP03 = 39;

	public const int SAVEB_WORLDMAP04 = 40;

	public const int SAVEB_WORLDMAP05 = 41;

	public const int SAVEB_WORLDMAP06 = 42;

	public const int SAVEB_JOB_MASTER_POP = 43;

	public const int SAVEB_END = 44;

	public static readonly byte[][] defSaveB_;

	public Property save_;

	public const int WEEK_VALUE = 10800;

	public static int MONTH_SECOND;

	public static int MONTH_FRAME;

	public static int FRAME_TIME;

	public const int ONE_DAY_WEEK = 4;

	public const int POPUP_ASSIST = 0;

	public Vector popupMessages_;

	public Vector popupScriptBuffer_;

	public static string[] talks_;

	public const int TALK_INDEX_CHARATYPE = 0;

	public const int TALK_INDEX_DATAID = 1;

	public const int TALK_INDEX_SPPROCTYPE = 2;

	public const int TALK_INDEX_NEXT = 3;

	public const int SUBFORM_TALKFORM_SPEED = 2000;

	public const int SYSMSG_TABLESET = 0;

	public const int SYSMSG_TABLESET_SAME = 1;

	public const int SYSMSG_CLERK_TORESTROOM = 2;

	public const int SYSMSG_SET_GOING = 3;

	public int[] newsTypes_;

	public string[] newsTitles_;

	public string[] newsTexts_;

	public const int CHIP_KOUZI = 0;

	public const int CHIP_GROUND = 4;

	public const int CHIP_LOBBY_OUTCOUNTER = 38;

	public const int CHIP_LOBBY_CORRIDOR = 39;

	public const int CHIP_LOBBY_INCOUNTER = 40;

	public const int CHIP_LOBBY_ENTRANCE = 41;

	public ResourceManager resChip_;

	public ResourceManager resChipSeason_;

	public int loadedChipResourceSeason_;

	public int offSeason_;

	public int offYear_;

	public int offMonth_;

	public int offWeek_;

	public int offHour_;

	public int offSec_;

	public long offMoney_;

	public int offWeatherAlpha_;

	public int offScore1_;

	public int offScore2_;

	private int[] tmpInt4_;

	public EventData[] eventData_;

	public int[] eventNum_;

	public Vector delayEvents_;

	public const int EVENT_NEWGAME = 0;

	public const int EVENT_TEST_EVENTMSG1 = 1;

	public const int EVENT_TEST_EVENTMSG2 = 2;

	public const int EVENT_ED_1 = 3;

	public const int EVENT_ED_HIGHSCORE_1 = 4;

	public const int EVENT_ED_HIGHSCORE_2 = 5;

	public const int EVENT_ED_2 = 6;

	public const int EVENT_INTRODUCTION = 7;

	public const int EVENT_DUNGEON_GATHEREND = 8;

	public const int EVENT_DUNGEON_FIRST_GATHEREND = 9;

	public const int EVENT_SHOP_ALWAYS = 10;

	public const int EVENT_NONE_MONEY = 11;

	public const int EVENT_NONE_TOWNPOINT = 12;

	public const int EVENT_SHOP_NONE = 13;

	public const int EVENT_SHOP_NONE_SELL = 14;

	public const int EVENT_ITEM_NONE = 15;

	public const int EVENT_RESIDENT_NONE = 16;

	public const int EVENT_TENANT_NONE = 17;

	public const int EVENT_MPOT_POINTSHORT = 18;

	public const int EVENT_MPOT_MATERIALOVER = 19;

	public const int EVENT_COMMON_JOB = 20;

	public const int EVENT_MEDAL_START = 21;

	public const int EVENT_MEDAL_NONE = 22;

	public const int EVENT_MEDAL_EXIST = 23;

	public const int EVENT_MEDAL_GET1 = 24;

	public const int EVENT_MEDAL_GET2 = 25;

	public const int EVENT_MEDAL_CENEMONY = 26;

	public const int EVENT_MEDAL_SHORT = 27;

	public const int EVENT_DUNGEON_FINISH = 28;

	public const int EVENT_DUNGEON_NUM0 = 29;

	public const int EVENT_DUNGEON_DISCOVER = 30;

	public const int EVENT_DUNGEON_LETSGO = 31;

	public const int EVENT_MYHOME_NEED = 32;

	public const int EVENT_MYHOME_GLAD = 33;

	public const int EVENT_MYHOME_GLAD2 = 34;

	public const int EVENT_RANKUP_NEWS = 35;

	public const int EVENT_RANKUP_ACHIEVE = 36;

	public const int EVENT_RANKUP_ACHIEVE_ONESELF = 37;

	public const int EVENT_RANKUP_YET = 38;

	public const int EVENT_RANKUP_YET_REST1 = 39;

	public const int EVENT_RANKUP_AFTER_ACHIEVE = 40;

	public const int EVENT_RANKUP_NEXT = 41;

	public const int EVENT_RANKUP_AFTER_ACHIEVE_AWARD1 = 42;

	public const int EVENT_RANKUP_AFTER_ACHIEVE_AWARD_LAST = 46;

	public const int EVENT_RANKUP_AFTER_ACHIEVE_LAST = 47;

	public const int EVENT_RANKUP_MAX = 48;

	public const int EVENT_ASEVENT_NUM0 = 49;

	public const int EVENT_ASEVENT_SEASONEND = 50;

	public const int EVENT_ADVERTISE_NUM0 = 51;

	public const int EVENT_ASEVENT_GENERIC_MSG = 52;

	public const int EVENT_RANKUP1 = 53;

	public const int EVENT_TOWNPULAR_STOCK = 58;

	public const int EVENT_FIRST_QUEST_DUNGEON = 59;

	public const int EVENT_FIRST_QUEST_MONSTER = 60;

	public const int EVENT_FIRST_ASEVENT_DISCOVER = 61;

	public const int EVENT_QUEST_SELECTING = 62;

	public const int EVENT_QUEST_JOIN_NOT = 63;

	public const int EVENT_QUEST_JOIN_ADD = 64;

	public const int EVENT_QUEST_CONTINUE = 65;

	public const int EVENT_CHARA_ARRIVE = 66;

	public const int EVENT_TEST_NEWS = 72;

	public const int EVENT_QUEST_QUIT = 76;

	public const int EVENT_FIRST_TENANT_RESIDENT = 77;

	public const int EVENT_FIRST_RESIDENT = 78;

	public const int EVENT_TENANTRESIDENT_NONE = 79;

	public const int EVENT_FIRST_TENANT_WEAPON = 80;

	public const int EVENT_FIRST_TENANT_ARMOUR = 81;

	public const int EVENT_FIRST_TENANT_ACCESSORY = 82;

	public const int EVENT_FIRST_TENANT_INN = 83;

	public const int EVENT_TOWONPOPULAR = 84;

	public const int EVENT_FIRST_CHARA = 85;

	public const int EVENT_FIRST_BATTLE = 86;

	public const int EVENT_FIRST_BATTLE_END = 87;

	public const int EVENT_FIRST_DUNGEON_END = 88;

	public const int EVENT_HOPE_MYHOME1 = 89;

	public const int EVENT_HOPE_MYHOME2 = 90;

	public const int EVENT_HOPE_MYHOME3 = 91;

	public const int EVENT_HOPE_MYHOME4 = 92;

	public const int EVENT_FIRST_SHOP = 93;

	public const int EVENT_FIRST_PRESENT = 94;

	public const int EVENT_FIRST_PRESENTSELECT = 95;

	public const int EVENT_FIRST_ASEVENT = 96;

	public const int EVENT_FIRST_MPOT = 97;

	public const int EVENT_ASEVENT_EXMPOT1 = 98;

	public const int EVENT_ASEVENT_EXMPOT2 = 99;

	public const int EVENT_MPOT_INTRODUCE = 100;

	public const int EVENT_FIRST_MPOT_AFTERITEM = 101;

	public const int EVENT_MPOT_PREGETRECIPE = 102;

	public const int EVENT_MPOT_CREATE = 103;

	public const int EVENT_MEDAL_GET = 104;

	public const int EVENT_FIRST_LVUP = 105;

	public const int EVENT_FIRST_WEAPON = 106;

	public const int EVENT_FIRST_CHARAINFO = 107;

	public const int EVENT_FIRST_JOBCHANGE = 108;

	public const int EVENT_FIRST_NEWJOB = 109;

	public const int EVENT_FIRST_BUILDWINDOW = 110;

	public const int EVENT_FIRST_NOTGOTHROUGH = 111;

	public const int EVENT_FIRST_AURA = 112;

	public const int EVENT_FIRST_BUILD_RESIDENT = 113;

	public const int EVENT_FIRST_BUILD_MYHOME = 114;

	public const int EVENT_FIRST_LVMAX_JOBCHANGE = 115;

	public const int EVENT_SHOP_OPEN1 = 116;

	public const int EVENT_SHOP_OPEN2 = 117;

	public const int EVENT_MYHOME_TAX1 = 118;

	public const int EVENT_MYHOME_TAX2 = 119;

	public const int EVENT_TOWNPOPULAR100 = 120;

	public const int EVENT_TP_LOCKOFF = 121;

	public const int EVENT_QUEST_FINISH2 = 122;

	public const int EVENT_ADD_SHOPITEM = 123;

	public const int EVENT_ADD_SHOP = 124;

	public const int EVENT_CHARA_COME = 125;

	public const int EVENT_FIRST_TOWNSPRED = 126;

	public const int EVENT_FIRST_DOWN5OVER = 127;

	public const int EVENT_QUESTDISCOVER_DUNGEON = 128;

	public const int EVENT_QUESTDISCOVER_MONSTER = 129;

	public const int EVENT_QUESTDISCOVER_BOSS = 130;

	public const int EVENT_DESTRUCT_MYHOME1 = 131;

	public const int EVENT_DESTRUCT_MYHOME2 = 132;

	public const int EVENT_CHARA_NOT_INTOWN = 133;

	public const int EVENT_BOSS_APPEAR = 134;

	public const int EVENT_ITEM_EXPLAIN = 135;

	public const int EVENT_BOSS_DIE_AWARD = 136;

	public const int EVENT_POPULARBONUS_DELAY = 137;

	public const int EVENT_RANKUP_EXPLAIN = 138;

	public const int EVENT_MONEY_MINUS = 145;

	public const int EVENT_QUEST_QUIT_MSG = 146;

	public const int EVENT_LET_BUILDTENANT = 147;

	public const int EVENT_MONEY_MINUS_ITEM20 = 148;

	public const int EVENT_BOSS_2LAPS = 149;

	public const int EVENT_BOSS_LAPS_LAST = 150;

	public const int EVENT_MANYMONSTER_ADD_RETURN = 151;

	public const int EVENT_DUNGEON_ONLY_TRESURE1 = 152;

	public const int EVENT_DUNGEON_ONLY_TRESURE2 = 153;

	public const int EVENT_DUNGEON_ONLY_MONSTER1 = 154;

	public const int EVENT_DUNGEON_ONLY_MONSTER2 = 155;

	public const int EVENT_DUNGEONSEARCH_LIMIT2 = 156;

	public const int EVENT_JOINQUESTCHARA_NONE = 157;

	public const int EVENT_NEWS_FIRST = 200;

	public const int EVENT_NEWS_FIRST_DUNGEON = 201;

	public const int EVENT_NEWS_FIRST_MONSTER = 202;

	public const int EVENT_NEWS_FIRST_MYHOME = 203;

	public const int EVENT_NEWS_ALL_MYHOME = 204;

	public const int EVENT_NEWS_FIRST_PUTUP = 205;

	public const int EVENT_NEWS_RANKUP1 = 206;

	public const int EVENT_NEWS_RANKUP2 = 207;

	public const int EVENT_NEWS_RANKUP3 = 208;

	public const int EVENT_NEWS_RANKUP4 = 209;

	public const int EVENT_NEWS_RANKUP5 = 210;

	public const int EVENT_NEWS_BUILD_SORD = 211;

	public const int EVENT_NEWS_BUILD_MAGIC = 212;

	public const int EVENT_NEWS_BUILD_SWEET = 213;

	public const int EVENT_NEWS_BUILD_CASINO = 214;

	public const int EVENT_NEWS_BUILD_MUSEUM = 215;

	public const int EVENT_NEWS_KINGSORD = 216;

	public const int EVENT_NEWS_DIE_DOSUKOI = 217;

	public const int EVENT_NEWS_FIRST_MAGIC = 218;

	public const int EVENT_NEWS_FIRST_MPOT = 219;

	public const int EVENT_NEWS_POPULAR1000 = 220;

	public const int EVENT_NEWS_POPULAR3000 = 221;

	public const int EVENT_NEWS_POPULAR5000 = 222;

	public const int EVENT_NEWS_POPULAR10000 = 223;

	public const int EVENT_NEWS_POPULAR20000 = 224;

	public const int EVENT_NEWS_YEAR10 = 225;

	public const int EVENT_NEWS_YEAR20 = 226;

	public const int EVENT_NEWS_YEAR50 = 227;

	public const int EVENT_NEWS_BUILD_MONSTERFARM = 228;

	public const int EVENT_NEWS_FIRST_TAMER = 229;

	public const int EVENT_NEWS_TENANT_USEITEM = 230;

	public const int EVENT_NEWS_BUILD_CASTLE = 231;

	public const int EVENT_NEWS_CONTEST_PASS = 232;

	public const int EVENT_NEWS_FIRST_MIDDLEBOSS = 233;

	public const int EVENT_NEWS_FIRST_MOVING = 234;

	public const int EVENT_NEWS_MYHOME30 = 235;

	public const int EVENT_NEWS_FIRST_AREACHARA = 236;

	public const int EVENT_NEWS_DECRE_TOWNATTRIBUTE = 237;

	public const int EVENT_RANKUPJUDGE_START = 500;

	public const int EVENT_RANKUPJUDGE_RANKUP = 501;

	public const int EVENT_QUESTDISCOVER_CAPTURE = 502;

	public const int EVENT_QUESTDISCOVER_REVENGE00 = 503;

	public const int EVENT_QUESTDISCOVER_REVENGE01 = 504;

	public const int EVENT_QUESTDISCOVER_REVENGE02 = 505;

	public const int EVENT_REVENGEMATCH_LOSECOMMENT00 = 506;

	public const int EVENT_REVENGEMATCH_LOSECOMMENT01 = 507;

	public const int EVENT_REVENGEMATCH_LOSECOMMENT02 = 508;

	public const int EVENT_CAPTURE_LOSECOMMENT00 = 509;

	public const int EVENT_CAPTURE_LOSECOMMENT01 = 510;

	public const int EVENT_CAPTURE_LOSECOMMENT02 = 511;

	public const int EVENT_MONSTER_BECOMEMEMBER = 512;

	public const int EVENT_MONSTER_SELECT = 513;

	public const int EVENT_INIT_FRIENDMONSTER_CHANGENAME = 514;

	public const int EVENT_CONTEST_ENTRY = 515;

	public const int EVENT_CONTEST_START = 516;

	public const int EVENT_CONTEST_RESEARCH1_R = 517;

	public const int EVENT_CONTEST_RESEARCH2_HISHO = 518;

	public const int EVENT_WORK_TOWNPOPULAR_ACT = 519;

	public const int EVENT_INIT_CHARA_MONSTER = 520;

	public const int EVENT_INIT_FRIEND_MONSTER = 521;

	public const int EVENT_INIT_BUILD_MONSTERFARM = 522;

	public const int EVENT_ATTRIBUTE_BONUS_CHARACTERS = 523;

	public const int EVENT_INIT_RETURN_WORLDMAP1 = 524;

	public const int EVENT_INIT_RETURN_WORLDMAP2 = 525;

	public const int EVENT_NONE_JOINCHARA = 526;

	public const int EVENT_WORLDMAP_SELECT = 527;

	public const int EVENT_NEWWORLDMAP_ARRIVE1 = 528;

	public const int EVENT_NEWWORLDMAP_DECIDE_TOWNNAME = 529;

	public const int EVENT_PRIMANAGE_WORLDMAP_SELECT = 530;

	public const int EVENT_PRIMANAGE_NEWWORLDMAP_ARRIVE1 = 531;

	public const int EVENT_PRIMANAGE_NEWWORLDMAP_DECIDE_TOWNNAME = 532;

	public const int EVENT_AREACHARA_OK = 533;

	public const int EVENT_CONTEST_ALREADY_ENTRY = 534;

	public const int EVENT_CONTEST_ALREADY_CLEAR = 535;

	public const int EVENT_REMOVEPARTNER_CHARA1 = 536;

	public const int EVENT_REMOVEPARTNER_CHARA2 = 537;

	public const int EVENT_REMOVEPARTNER_CHARA3 = 538;

	public const int EVENT_REMOVEPARTNER_HISHO = 539;

	public const int EVENT_TOWNGUIDE_ANNOUNCE = 540;

	public const int EVENT_TOWNGUIDE_REPORT_INIT = 541;

	public const int EVENT_TOWNGUIDE_REPORT_SECOND = 542;

	public const int EVENT_TOWNGUIDE_REPORT_EVA = 543;

	public const int EVENT_TOWNGUIDE_REPORT_RESULT_P1 = 544;

	public const int EVENT_TOWNGUIDE_REPORT_RESULT_P3_00 = 545;

	public const int EVENT_TOWNGUIDE_REPORT_RESULT_P3_01 = 546;

	public const int EVENT_TOWNGUIDE_REPORT_RESULT_P3_02 = 547;

	public const int EVENT_TOWNGUIDE_REPORT_RESULT_P3_03 = 548;

	public const int EVENT_TOWNGUIDE_REPORT_RESULT_P4_00 = 549;

	public const int EVENT_TOWNGUIDE_REPORT_RESULT2_00 = 550;

	public const int EVENT_TOWNGUIDE_REPORT_RESULT2_01 = 551;

	public const int EVENT_TOWNGUIDE_REPORT_RESULT2_01_FIRST = 552;

	public const int EVENT_TOWNGUIDE_REPORT_RESULT2_01_SECOND = 553;

	public const int EVENT_TOWNGUIDE_REPORT_RESULT2_RARE0 = 554;

	public const int EVENT_TOWNGUIDE_REPORT_RESULT2_RARE1 = 555;

	public const int EVENT_TOWNGUIDE_REPORT_RESULT2_RARE2 = 556;

	public const int EVENT_TOWNGUIDE_REPORT_RESULT2_RARE3 = 557;

	public const int EVENT_TOWNGUIDE_REPORT_RESULT2_RARE4 = 558;

	public const int EVENT_TOWNGUIDE_REPORT_RESULT2_RARE5 = 559;

	public const int EVENT_TOWNGUIDE_REPORT_RESULT2_END_FIRST = 560;

	public const int EVENT_TOWNGUIDE_REPORT_RESULT2_END_COMMON = 561;

	public const int EVENT_INIT_TOWNGUIDE_VICTORY = 562;

	public const int EVENT_CLEAR_QUEST_MONSTER_COMMENT00 = 563;

	public const int EVENT_CLEAR_QUEST_MONSTER_COMMENT01 = 564;

	public const int EVENT_CLEAR_QUEST_MONSTER_COMMENT02 = 565;

	public const int EVENT_CLEAR_QUEST_MONSTER_COMMENT03 = 566;

	public const int EVENT_CLEAR_QUEST_MONSTER2 = 567;

	public const int EVENT_CLEAR_QUEST_MONSTER3_FRIEND00 = 568;

	public const int EVENT_CLEAR_QUEST_MONSTER3_FRIEND01 = 569;

	public const int EVENT_CLEAR_QUEST_MONSTER3_FRIEND02 = 570;

	public const int EVENT_CLEAR_QUEST_MONSTER3_FRIEND03 = 571;

	public const int EVENT_BREAKUPMONSTER_PRI_COMMENT00 = 572;

	public const int EVENT_BREAKUPMONSTER_PRI_COMMENT01 = 573;

	public const int EVENT_BREAKUPMONSTER_PRI_COMMENT02 = 574;

	public const int EVENT_BREAKUPMONSTER_COMMENT00 = 575;

	public const int EVENT_BREAKUPMONSTER_COMMENT01 = 576;

	public const int EVENT_BREAKUPMONSTER_COMMENT02 = 577;

	public const int EVENT_BREAKUPMONSTER_HISHO = 578;

	public const int EVENT_INIT_NOT_ENOUGH_MONSTERFARM = 579;

	public const int EVENT_INIT_BUILD_FARM = 580;

	public const int EVENT_INIT_SELECT_FARMOBJ = 581;

	public const int EVENT_FIND_WORLDMAP3 = 582;

	public const int EVENT_ALREADY_FIND_WORLDMAP = 583;

	public const int EVENT_NUMTENANT_NONE = 584;

	public const int EVENT_DIAMONDPOINT_NONE = 585;

	public const int EVENT_INIT_CONTEST_LIST = 586;

	public const int EVENT_INIT_TOWNPOPULAR100 = 587;

	public const int EVENT_INIT_TOWNPOPULAR100_2 = 588;

	public const int EVENT_INIT_OPEN_FLOWERSHOP = 589;

	public const int EVENT_INIT_FRIENDMONSTER_INTOWN = 590;

	public const int EVENT_INIT_TAMER_JOINQUEST1 = 591;

	public const int EVENT_INIT_TAMER_JOINQUEST2 = 592;

	public const int EVENT_INIT_FRIENDMONSTERINFO1 = 593;

	public const int EVENT_INIT_FRIENDMONSTERINFO2 = 594;

	public const int EVENT_INIT_FRIENDMONSTERINFO1_NOTPARTNER = 595;

	public const int EVENT_INIT_FRIENDMONSTERINFO2_NOTPARTNER = 596;

	public const int EVENT_JOBCHANGETERM_NEEDJOB = 597;

	public const int EVENT_BUILDTENANT_FINDASEVENT = 598;

	public const int EVENT_QUEST_REST1 = 599;

	public const int EVENT_CONTEST_NONE_POINT = 600;

	public const int EVENT_PUNCH_ONLYJOB_NOTCHANGEWEAPON = 601;

	public const int EVENT_CAL_CLEARPOINT = 602;

	public const int EVENT_INIT_BUILDMYHOME = 603;

	public const int EVENT_BUILDMYHOME = 604;

	public const int EVENT_NOT_FRIENDMONSTER = 605;

	public const int EVENT_NOTACT_ASEVENT_SEASON = 606;

	public const int EVENT_MONSTERQUEST_SELECTABLE2 = 607;

	public const int EVENT_ATTRIBUTEBONUS_PLUS = 608;

	public const int EVENT_ATTRIBUTEBONUS_MINUS = 609;

	public const int EVENT_VEHICLEPLACE_HORSE = 610;

	public const int EVENT_VEHICLEPLACE_BALLOON = 611;

	public const int EVENT_VEHICLEPLACE_AIRSHIP = 612;

	public const int EVENT_FRIENDMONSTER_PARTNER = 613;

	public const int EVENT_JOBMASTER_NOTJOBCHANGE = 614;

	public const int EVENT_INIT_FRIENDPOINTMAX = 615;

	public const int EVENT_BUILD_MAGICPOT = 616;

	public const int EVENT_BUILD_PORT = 617;

	public const int EVENT_WINDOW_SELECT_FARMOBJ = 618;

	public const int EVENT_BUILD_FARM = 619;

	public const int EVENT_SETMYHOME_AGAIN = 620;

	public const int EVENT_SETMYHOME_AGAIN2 = 621;

	public const int EVENT_NEWMAP_RANKUPTERM = 622;

	public const int EVENT_MONEY_MINUS_DIAPOINT = 623;

	public const int EVENT_SPCHARA_NOTJOBCHANGE = 624;

	public const int EVENT_REVIEW_PLEASE = 625;

	public const int EVENT_REVIEW_RECEIVE = 626;

	public const int EVENT_PORT_NOT_MOVE = 627;

	public const int EVENT_PORT_NOT_DESTRUCT = 628;

	public const int EVENT_INIT_RELEASE_PARTNER = 629;

	public const int EVENT_INIT_VISIT_CHARA2 = 630;

	public const int EVENT_MEDALCELEMONY_CANCEL = 631;

	public const int EVENT_BOSS_DIE_AWARD2 = 632;

	public const int EVENT_BOSS_DIE_AWARD3 = 633;

	public const int EVENT_BOSS_DIE_AWARD4 = 634;

	public const int EVENT_BOSS_DIE_AWARD5 = 635;

	public const int EVENT_BOSS_DIE_AWARD6 = 636;

	public const int EVENT_PRIMANAGE_NEWWORLDMAP_DECIDE_TOWNNAME2 = 637;

	public string[] eventMsgs_;

	public const int CTASK_CHARA = 0;

	public const int CTASK_REPEATER = 1;

	public const int CTASK_WAIT = 2;

	public const int CTASK_END = 3;

	public static int currentSaveSlot_;

	public const int CHARA_MINAKO = 0;

	public const int CHARA_REPORTER = 1;

	public const int CHARA_WAITRESS = 2;

	public const int CHARA_ARCHITECT = 3;

	public const int CHARA_CUSTOMER_START = 4;

	public const int NODE_COST = 0;

	public const int NODE_HCOST = 1;

	public const int NODE_X = 2;

	public const int NODE_Y = 3;

	public const int NODE_FROM_X = 4;

	public const int NODE_FROM_Y = 5;

	public const int NODE_FIX = 6;

	public const int NODE_QUEUE = 7;

	public const int NODE_END = 8;

	public string platform_;

	public bool alphaRectPossible_;

	public int scriptArgCharacter_;

	public const int ENDING_YEAR = 16;

	public const int STAY_WEEK = 2;

	public static readonly int[][] DIRECT1;

	public static readonly int[][] DIRECT2;

	public static readonly int[][] DIRECT3;

	public const int EVA_MAX = 1000;

	public const int GAMEEVA_MAX = 100;

	public static int FLG_FUKIDASHI_DISP;

	public static int FLG_NYUUKIN;

	public static int FLG_SHOPPING_BAG;

	public static int NUM_MOVESEARCH;

	public static long TIME_MOVESEARCH;

	public static int ROOPCNT_MOVESEARCH;

	public const int DATA_NONE = -1;

	public const int DATA_NG = -9999;

	public const int DIRECT_UP = 0;

	public const int DIRECT_RIGHT = 1;

	public const int DIRECT_DOWN = 2;

	public const int DIRECT_LEFT = 3;

	public const int YES = 1;

	public const int NO = 0;

	public const int ON = 1;

	public const int OFF = 0;

	public const int SELECT_OK = 9999;

	public static readonly string[] STR_RANK;

	public static readonly int COLOR_SELECT;

	public static readonly int COLOR_BLACK;

	public static readonly int COLOR_LIGHTBLACK;

	public static readonly int COLOR_GRAY;

	public static readonly int COLOR_BLUE;

	public static readonly int COLOR_GREEN;

	public static readonly int COLOR_AQUA;

	public static readonly int COLOR_RED;

	public static readonly int COLOR_WHITE;

	public static readonly int COLOR_MAINMENU_SELECT;

	public static readonly int COLOR_MAINMENU_SELECT2;

	public static readonly int COLOR_MAINMENU_NOTSELECT;

	public static readonly int COLOR_MAINMENU_NOTSELECT2;

	public static readonly int COLOR_FUKIDASHI1;

	public static readonly int COLOR_FUKIDASHI2;

	public static readonly int COLOR_SELECTRECT;

	public static readonly string COLOR_TAG_BLUE;

	public static readonly string COLOR_TAG_RED;

	public static readonly string COLOR_TAG_END;

	private int[] screen_pos;

	private int[] camera_pos;

	public Camera camera;

	public Map map_;

	public Mapchip[][] mapchip_;

	public Vector<Character2> humanList_;

	public Vector<Character2> monsterList_;

	public Vector<Character2> guestList_;

	public Vector<Character2> vehicleList_;

	public Vector<Group> groupList_;

	public Vector<MAA> monsterAppearAreaList_;

	public Vector<MissibleObj> missibleObjList_;

	public Vector<ItemObj> itemObjList_;

	public Vector<Quest> questList_;

	public TenantData[] tenantData_;

	public MapchipData[] mapchipData_;

	public WeaponData[] weaponData_;

	public JobData[] jobData_;

	public CharacterData[] characterData_;

	public MonsterData[] monsterData_;

	public AsEventData[] asEventData_;

	public ItemData[] itemData_;

	public ArmourData[] armourData_;

	public AccessoryData[] accessoryData_;

	public RankUpTermData[] rankUpTermData_;

	public PopularBonusData[] popularBonusData_;

	public QuestData[] questData_;

	public MagicPotRecipeData[] magicPotRecipeData_;

	public CharaSebData[] charaSebData_;

	public CharaSebSetData[] charaSebSetData_;

	public WorldMapData[] worldMapData_;

	public AttributeData[] attributeData_;

	public CharaFukidashiData[] charaFukidashiData_;

	public ContestData[] contestData_;

	public GuestData[] guestData_;

	public TutorialData[] tutorialData_;

	public AreaCharaData[] areaCharaData_;

	public PopupData[] popupData_;

	public NickNameData[] nickNameData_;

	public SurportItemData[] surportItemData_;

	public JobSkillData[] jobSkillData_;

	public TitleDictionaryData[] titleDictionaryData_;

	public ManualData[] manualData_;

	public static string[] resourceString;

	public const int ERRMSG_LICENSE_00 = 0;

	public const int ERRMSG_LICENSE_01 = 1;

	public const int ERRMSG_LICENSE_02 = 2;

	public const int ERRMSG_LICENSE_03 = 3;

	public const int ERRMSG_LICENSE_04 = 4;

	public const int ERRMSG_LICENSE_05 = 5;

	public const int ERRMSG_LICENSE_CH = 6;

	public const int ERRMSG_LICENSE_ERROR = 7;

	public bool commonFramesUpdate_;

	public int saveLine_;

	public const int DRAWWINDOWFLAG_TITLEBAR_NOTDRAW = 1;

	public const int DRAWWINDOWFLAG_WINDOW_NOTDRAW = 2;

	public const int DRAWWINDOWFLAG_TITLEBAR_ADD_W = 4;

	public const int DRAWWINDOWFLAG_TITLEBAR_CHARROWSTR = 8;

	public static int[][] DRAWWINDOW_EDGE;

	private const int SENDSTATE_WAIT = 0;

	private const int SENDSTATE_CONNECTING = 1;

	private int sendState_;

	private int[] rotatePoint_tmp;

	private Image imgOutline1_;

	private Graphics graOutline1_;

	private Image imgOutline2_;

	private Graphics graOutline2_;

	public const int FILL_MARGIN_W = 4;

	public const int FILL_MARGIN_H = 1;

	private int[] drawCommand_tmp;

	private int[] getEvenlyDivisionArea_tmp_;

	public const int STEP_X = 30;

	public const int STEP_Y = 15;

	public const int SIZE_W = 60;

	public const int SIZE_H = 29;

	public int settleX_;

	public int settleY_;

	public StringBuilder sb_;

	private static string[] SEASON_NAME;

	public const int DRAWSTAR_TYPE_NONE = 0;

	public const int DRAWSTAR_TYPE_NORMAL = 1;

	public const int DRAWSTAR_TYPE_EFF1 = 2;

	public const int DRAWSTAR_TYPE_EFF2 = 3;

	public const int EXTENDIMG_ARY_SX = 0;

	public const int EXTENDIMG_ARY_SY = 1;

	public const int EXTENDIMG_ARY_SW = 2;

	public const int EXTENDIMG_ARY_SH = 3;

	public const int EXTENDIMG_ARY_MAX = 4;

	public static int[] EXTENDIMG_ARY1;

	public static int[] EXTENDIMG_ARY2;

	public static int[] EXTENDIMG_ARY3;

	public static int[] EXTENDIMG_ARY4;

	public static int[] EXTENDIMG_ARY5;

	public static int[] EXTENDIMG_ARY6;

	public const int GOBJTYPE_HUMAN = 0;

	public const int GOBJTYPE_GUEST = 1;

	public const int GOBJTYPE_MONSTER = 2;

	public const int GOBJTYPE_PLAYER_USERMODE = 3;

	public const int GOBJTYPE_MAPCHIP = 4;

	public const int GOBJTYPE_BOUKENCOM_SEB = 5;

	public const int GOBJTYPE_BOUKENCOM_IMG = 6;

	public const int GOBJTYPE_COM_SEB = 7;

	public const int GOBJTYPE_COM_IMG = 8;

	public const int GOBJTYPE_WEAPON_ARROW = 9;

	public const int GOBJTYPE_EFFECT_SEB = 10;

	public const int GOBJTYPE_EFFECT_SEB_SCALE = 11;

	public const int GOBJTYPE_DUNGEON_SELECT = 12;

	public const int GOBJTYPE_TRESUREICON = 13;

	public const int GOBJTYPE_MAPCHIP_COLOR = 14;

	public const int GOBJTYPE_VEHICLE = 15;

	public const int GOBJTYPE_GATE_SEB = 16;

	public const int GOBJTYPE_IMAGEELSE_SEB = 17;

	public const int GOBJTYPE_QUEST_FUKIDASHI = 18;

	public const int GOBJTYPEBITS_ALL = 65535;

	public const int GOBJP_TYPE = 0;

	public const int GOBJP_ID = 1;

	public const int GOBJP_DEPTH = 2;

	public const int GOBJP_IMG = 3;

	public const int GOBJP_SEB = 4;

	public const int GOBJP_FRAME = 5;

	public const int GOBJP_X = 6;

	public const int GOBJP_Y = 7;

	public const int GOBJP_DARK = 8;

	public const int GOBJP_LAYER = 9;

	public const int GOBJP_ALPHA = 10;

	public const int GOBJP_SCALE = 11;

	public const int GOBJP_END = 12;

	public const int ZLIST_TMP = 0;

	public const int ZLIST_END = 1;

	private int[] gameObjectSize_;

	public static int ZSCALE;

	public static int ZSCALE_INSERT;

	private int[][][] gameObjects_;

	public static Matrix matrix_draw;

	public const int POPUPMESSAGE_INDEX_TEXT = 0;

	public const int POPUPMESSAGE_INDEX_INTARY = 1;

	public const int POPUPMESSAGE_INDEX_PARAMARY = 2;

	public const int POPUPMESSAGE_INDEX_DATAID = 3;

	public const int POPUPMESSAGE_INDEX_MONSTERLV = 4;

	public const int POPUPMESSAGE_INDEX_MAX = 5;

	public const int POPUPMESSAGE_ARY_INDEX_ID = 0;

	public const int POPUPMESSAGE_ARY_INDEX_CNT = 1;

	public const int POPUPMESSAGE_ARY_INDEX_TIME = 2;

	public const int POPUPMESSAGE_ARY_INDEX_MAX = 3;

	private const int POPUPMESSAGE_SPEED = 8;

	private int[] drawPopupMessage_heights;

	public const int PARAM_MA1 = 10;

	public const int PARAM_MA2 = 7;

	public const int EFTYPE_NO = 0;

	public const int EFTYPE_VSTOP = 1;

	public const int EFTYPE_ANIME = 2;

	public const int EFF_DAMAGE = 0;

	public const int EFF_DAMAGE2 = 1;

	public const int EFF_GETMONEY = 2;

	public const int EFF_GETMONEY_MONSTER = 3;

	public const int EFF_COIN = 4;

	public const int EFF_ITEM = 5;

	public const int EFF_MAGICSTART = 6;

	public const int EFF_EXPLOSION = 7;

	public const int EFF_RECOVER1 = 8;

	public const int EFF_RECOVER2 = 9;

	public const int EFF_SATSMOKE_DEST = 10;

	public const int EFF_CHARGE = 11;

	public const int EFF_DROPITEM = 12;

	public const int EFF_SATSMOKE01 = 13;

	public const int EFF_SATSMOKE02 = 14;

	public const int EFF_SATSMOKE03 = 15;

	public const int EFF_TENANT_OPEN = 16;

	public const int EFF_TOWNPP = 17;

	public const int EFID_BASEBALL_GET_ICON = 18;

	public const int EFID_BASEBALL_GET_RESEARCHPOINT = 19;

	public const int EFF_MAX = 20;

	public static int[][] EFFECT_DATA;

	public int[] effectV0_;

	public int[] effectA_;

	public const int ED_TYPE = 0;

	public const int ED_DIS = 1;

	public const int ED_TIME = 2;

	public const int ED_END = 3;

	public const int OFF_M_SY = 100;

	public Vector<int[]> effect_;

	public static int[][][] EFPOS_DATA;

	public static readonly int[] EFF_DAMAGE_DIS_Y;

	public const int EFF_DAMAGE_TIME = 12;

	public static readonly int[] EFF_DAMAGE2_DIS_Y;

	public static readonly int[] EFF_DAMAGE2_TIME;

	public static readonly int[] EFF_GETMONEY_DIS_Y;

	public static readonly int[] EFF_GETMONEY_TIME;

	public static readonly int[] EFF_GETMONEYMONSTER_DIS_Y;

	public static readonly int[] EFF_GETMONEYMONSTER_TIME;

	public static readonly int[] EFF_COIN_DIS_Y;

	public static readonly int[] EFF_COIN_TIME;

	public static readonly int[] EFF_MAGICSTART_TIME;

	public static readonly int[] EFF_MAGICSTART_SEBF;

	public static readonly int[] EFF_EXPLOSION_TIME;

	public static readonly int[] EFF_RECOVER1_TIME;

	public static readonly int[] EFF_RECOVER2_TIME;

	public static readonly int[][] EFF_RECOVER1_POS;

	public static readonly int[][] EFF_RECOVER2_POS;

	public static readonly int[] EFF_RECOVER2_SEBF;

	public static readonly int[] EFF_SATSMOKE_TIME;

	public static readonly int[] EFF_SATSMOKE_SEBF;

	public static readonly int[] EFF_SATSMOKEDEST_TIME;

	public const int EFF_CHARGE_TIME = 5;

	public static readonly int[] EFF_DROPITEM_TIME;

	public static readonly int[] EFF_TENANT_OPEN_TIME;

	public static readonly int[] EFF_TOWNPP_DIS_Y;

	public static readonly int[] EFF_TOWNPP_TIME;

	public static readonly int[] EFF_ITEM_DIS_Y;

	public static readonly int[] EFF_ITEM_TIME;

	private int[] ef_cpos;

	public static int DRAWQUALITY_HIGH;

	public static int DRAWQUALITY_LOW;

	public const int TROPHY_KAIROKUN = 0;

	public const int TROPHY_GAMECLEAR = 1;

	public const int TROPHY_RANK = 2;

	public const int TROPHY_TITLE = 3;

	public const int TROPHY_MYHOME = 4;

	public const int TROPHY_MONSTER = 5;

	public const int TROPHY_RANK_3 = 6;

	public const int TROPHY_RANK_1 = 7;

	public const int TROPHY_TITLE_30 = 8;

	public const int TROPHY_TITLE_10 = 9;

	public const int TROPHY_END = 10;

	public AppData()
		: base(existAutoSave: false)
	{
	}

	public new static AppData GetInstance()
	{
		return null;
	}

	private void Init()
	{
	}

	private string GetCgiUrl(int cgiId)
	{
		return null;
	}

	public byte[][] PhpDlFile(string dir, string file)
	{
		return null;
	}

	public byte[] CgiRegist(string cm, string r)
	{
		return null;
	}

	public string CgiRegistURL(string cm, string r)
	{
		return null;
	}

	public byte[] CgiRegistScore(string m, string s, string r)
	{
		return null;
	}

	public string CgiRegistScoreURL(string m, string s, string r)
	{
		return null;
	}

	public byte[] CgiGetScore(string m)
	{
		return null;
	}

	public string CgiGetScoreURL(string m)
	{
		return null;
	}

	public byte[] CgiRanking(string m, string r, string p)
	{
		return null;
	}

	public string CgiRankingURL(string m, string r, string p)
	{
		return null;
	}

	public static string MakeQuery(string query, string param)
	{
		return null;
	}

	public bool IsPushSoftLabel(int softlabel)
	{
		return false;
	}

	public bool IsPushStateSoftLabel(int softlabel)
	{
		return false;
	}

	public bool IsPushSoftLabel(int softlabel, int key)
	{
		return false;
	}

	public static int Clamp(int val, int min, int max)
	{
		return 0;
	}

	public static float Clamp(float val, float min, float max)
	{
		return 0f;
	}

	public static long Clamp(long val, long min, long max)
	{
		return 0L;
	}

	public static int ClampMin(int val, int min)
	{
		return 0;
	}

	public static float ClampMin(float val, float min)
	{
		return 0f;
	}

	public static int ClampMax(int val, int max)
	{
		return 0;
	}

	public static float ClampMax(float val, float max)
	{
		return 0f;
	}

	public static long ClampMin(long val, long min)
	{
		return 0L;
	}

	public static long ClampMax(long val, long max)
	{
		return 0L;
	}

	public static int Max(int v1, int v2)
	{
		return 0;
	}

	public static int Min(int v1, int v2)
	{
		return 0;
	}

	public void InitSystemSaveData()
	{
	}

	public bool LoadSystem()
	{
		return false;
	}

	public override void OnSaveSystem()
	{
	}

	public new void SaveSystem()
	{
	}

	public void NewGame(int slot, string name, bool isGameStart, int worldMapDataId = 0)
	{
	}

	public void OnSaveGame()
	{
	}

	public override void OnSaveGame(bool auto)
	{
	}

	public void _saveGame(bool auto)
	{
	}

	public void LoadGame(int slot, bool auto = false)
	{
	}

	private void Deserialize_final()
	{
	}

	public bool ChTenantHitTenant(Tenant t1, Tenant t2)
	{
		return false;
	}

	public void ChTenantMapchip()
	{
	}

	public int Draw_window(Graphics g, int windowW, int windowH, int topHeight, string titleStr, int windowFlag = 0)
	{
		return 0;
	}

	public void Draw_box(Graphics g, int ox1, int oy1, int ox2, int oy2, int mode = 0)
	{
	}

	public void DrawBox2(Graphics g, int BoxX1, int BoxY1, int BoxX2, int BoxY2)
	{
	}

	public void DrawArcRect(Graphics g, int x, int y, int w, int h, int r)
	{
	}

	public void FillArcRect(Graphics g, int x, int y, int w, int h, int r)
	{
	}

	public void DrawFillArcRect(Graphics g, int x, int y, int w, int h, int r, int r0, int g0, int b0, int r1, int g1, int b1)
	{
	}

	public void Draw3DBox(Graphics g, int offset_x, int offset_y, int width, int height, int[][] colors)
	{
	}

	public bool IsTopForm(FormBase formBase)
	{
		return false;
	}

	public float DrawSeb(Graphics g, float x, float y, Seb seb, Image[] imgs, int frame, int w1000, int h1000)
	{
		return 0f;
	}

	public float DrawSeb(Graphics g, float x, float y, Seb seb, Image[] imgs, int frame, int w1000, int h1000, int maxWidth, int maxHeight)
	{
		return 0f;
	}

	public void DrawSeb(Graphics g, float x, float y, Seb seb, Image[] imgs, int frame, int ucnt)
	{
	}

	public void DrawSebV(Graphics g, float x, float y, Seb seb, Image[] imgs, int frame, int vcnt)
	{
	}

	public void DrawSeb(Graphics g, float x, float y, Seb seb, Image img, int frame)
	{
	}

	public void DrawSebScale(Graphics g, float x, float y, Seb seb, int frame, int width, int height)
	{
	}

	public void DrawSebReverse(Graphics g, float x, float y, Seb seb, int frame, Image[] imgs)
	{
	}

	public void DrawSeb_halfSize(Graphics g, float x, float y, Seb seb, Image img, int frame)
	{
	}

	public void DrawImage_halfSize(Graphics g, float x, float y, Image img)
	{
	}

	public static bool ColRect(int x, int y, int left, int top, int right, int bottom)
	{
		return false;
	}

	public static bool ColRect(int left1, int top1, int right1, int bottom1, int left2, int top2, int right2, int bottom2)
	{
		return false;
	}

	public static bool ColRect(float left1, float top1, float right1, float bottom1, float left2, float top2, float right2, float bottom2)
	{
		return false;
	}

	public static string CommaSeparate(long value, bool textDraw = true)
	{
		return null;
	}

	public int[] GetBRectSeb(Seb seb, int x, int y, int frame)
	{
		return null;
	}

	public void DrawVerticalScroll(Graphics g, int x, int y, int w, int h, int value, int maximum, int largeChange)
	{
	}

	public void DrawVerticalScroll2(Graphics g, int x, int y, int w, int h, int value, int maximum, int largeChange)
	{
	}

	public void DrawVerticalScroll2_select2(Graphics g, int x, int y, int w, int h, int value, int maximum, int largeChange)
	{
	}

	public void DrawVerticalScroll_2line(Graphics g, int x, int y, int w, int h, int value, int maximum, int largeChange, int accessType)
	{
	}

	public void DrawVerticalScroll_4line(Graphics g, int x, int y, int w, int h, int value, int maximum, int largeChange, int accessType)
	{
	}

	public void DrawHorizontallScroll(Graphics g, int x, int y, int w, int h, int value, int maximum, int largeChange)
	{
	}

	public void DrawNumImage(Graphics g, int seb, string header, long value, string footer, int x, int y)
	{
	}

	public void DrawNumImage(Graphics g, int seb, string header, long value, string footer, int x, int y, int padding)
	{
	}

	public void DrawNumImage(Graphics g, int seb, long value, int x, int y, int padding, int anchor)
	{
	}

	public void DrawNumImage(Graphics g, int seb, long value, int x, int y)
	{
	}

	public void DrawNumImage(Graphics g, int seb, string header, long value, string footer, int x, int y, int padding, int anchor)
	{
	}

	public void DrawNumImageComma(Graphics g, int seb, long in_value, int x, int y, int padding, int comma_padding, int anchor)
	{
	}

	public void DrawNumImage_damage(Graphics g, int seb, long value, int x, int y, int padding, int cnt, int anchor)
	{
	}

	public bool Push(FormBase form)
	{
		return false;
	}

	public int GetSeason(int month)
	{
		return 0;
	}

	public int[] IntegerVectorToIntAry(Vector ary)
	{
		return null;
	}

	public void PlayBgmMain()
	{
	}

	public void PlayBgm(int bgm)
	{
	}

	public void StopBgm(int bgm)
	{
	}

	public void PlaySe(int se)
	{
	}

	public void PlayJingle(int jingle)
	{
	}

	public string GetHttpErrorText()
	{
		return null;
	}

	public bool ShowNews(int id, string arg)
	{
		return false;
	}

	public long GetHighScore()
	{
		return 0L;
	}

	public void SetHighScore(long score)
	{
	}

	public long GetNetHighScore()
	{
		return 0L;
	}

	public void SetNetHighScore(long score)
	{
	}

	public long GetMoneyHighScore()
	{
		return 0L;
	}

	public void SetMoneyHighScore(long score)
	{
	}

	public long GettMoneyNetHighScore()
	{
		return 0L;
	}

	public void SettMoneyNetHighScore(long score)
	{
	}

	public void SendSaveData(string text)
	{
	}

	public void SendSaveData(string text, bool scratchpad)
	{
	}

	public void SendSaveData(string text, int type)
	{
	}

	private void Draw()
	{
	}

	private void Post(string url, string file, string index, string date, byte[] data)
	{
	}

	public int DateToTime(int year, int month, int day, int time)
	{
		return 0;
	}

	public int DateToDays(int year, int month, int week)
	{
		return 0;
	}

	public void DrawIcon(Graphics g, int x, int y, int icon)
	{
	}

	public long Add_money(long add, int recordId)
	{
		return 0L;
	}

	public long Sub_money(int sub, int recordId)
	{
		return 0L;
	}

	public bool ChPayMoney(int cost)
	{
		return false;
	}

	public int[] RotatePoint(int x, int y, int dir)
	{
		return null;
	}

	public void UpdatePassiveScript()
	{
	}

	public bool RemoveAllMenuForms()
	{
		return false;
	}

	public int[] GetNearNeighborNode(int[][][] nodeMap, int x, int y)
	{
		return null;
	}

	public int[] GetNearNeighborNode(int[][][] nodeMap, int x, int y, int[] priority)
	{
		return null;
	}

	public int[][] GetNeighborNodeList(int[][][] nodeMap, int x, int y)
	{
		return null;
	}

	public static int[] GetIntArray(string src)
	{
		return null;
	}

	public static int[][] GetInt2Array(string src)
	{
		return null;
	}

	public byte[] BooleanToByteArray(bool[] bools)
	{
		return null;
	}

	public bool[] SbyteArrayToBoolean(byte[] src)
	{
		return null;
	}

	public bool[] SbyteArrayToBoolean(byte[] src, int size)
	{
		return null;
	}

	public byte[] IntToByteArray(int[] ints)
	{
		return null;
	}

	public int[] SbyteArrayToInt(byte[] src)
	{
		return null;
	}

	public int[] SbyteArrayToInt(byte[] src, int size)
	{
		return null;
	}

	public int FrameToMilliSecond(int frame)
	{
		return 0;
	}

	public void DrawOutline(Graphics g, int x, int y, Seb seb, Image[] images, int frame, int lineWidth, int color)
	{
	}

	public void DrawOutline(Graphics g, int x, int y, Image img, int u, int v, int w, int h, int lineWidth, int color)
	{
	}

	public static bool CheckTimeZone(int time, int start, int end)
	{
		return false;
	}

	public void ResourceReDownload()
	{
	}

	public void DrawMeter(Graphics g, int x, int y, int value, int max, int scaleNum, bool reverse, int anchor)
	{
	}

	public void DrawMeter(Graphics g, int x, int y, int value, int max, int scaleNum, bool reverse, int anchor, int height)
	{
	}

	public int GetAllStock(int itemId)
	{
		return 0;
	}

	public int GetStockTotal(int[] stock)
	{
		return 0;
	}

	public static int SearchInteger(int[] array, int key)
	{
		return 0;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, FormBase form, int frame)
	{
		return null;
	}

	public void DrawCommand(Graphics g, string str, int x, int y, int w, int anchor, bool active, bool cursor, FormBase form, int frame)
	{
	}

	public int GetMainBGM()
	{
		return 0;
	}

	public static void Gc()
	{
	}

	public static void Sort(int[] list)
	{
	}

	public int GetTime(int week, int time)
	{
		return 0;
	}

	public bool CheckNightTime(int time)
	{
		return false;
	}

	public bool CheckSleepingTime(int time)
	{
		return false;
	}

	internal bool CheckPointInPolygon(int x, int y, int[][] aPoint)
	{
		return false;
	}

	public int[] GetEvenlyDivisionArea(int left, int right, int padding, int index, int max)
	{
		return null;
	}

	public void BubbleSort(int[] list)
	{
	}

	public int GetIsometricX(int xi, int yi)
	{
		return 0;
	}

	public int GetIsometricY(int xi, int yi)
	{
		return 0;
	}

	public BaseData[] AdjustDataList(BaseData[] list, int id)
	{
		return null;
	}

	public void SerializeScripts(OutputStream os, Vector scripts)
	{
	}

	public Vector DeserializeScripts(InputStream stream)
	{
		return null;
	}

	public SubForm ExecEvent(int id, string args, int[] argi)
	{
		return null;
	}

	public SubForm ExecEvent2(int id, string args, int[] argi, int talkCharaType, int talkCharaIndex, int talkSpProc = 0)
	{
		return null;
	}

	public bool CheckAlreadyEvent(int id)
	{
		return false;
	}

	public SubForm ExecuteScript(int[][] script, bool popup, string args, int[] argi, int line)
	{
		return null;
	}

	public SubForm ExecuteScript(int[][] script, bool popup, string args, int[] argi, int line, int talkCharaType, int talkCharaIndex)
	{
		return null;
	}

	public SubForm ExecuteScript(int[] scr, bool popup, string args, int[] argi)
	{
		return null;
	}

	public SubForm ExecuteScript(int[] scr, bool popup, string args, int[] argi, int[][] script)
	{
		return null;
	}

	public bool CheckTermScript(int[][] terms)
	{
		return false;
	}

	public bool CheckTermScript(int[] terms)
	{
		return false;
	}

	public static void Print(string str)
	{
	}

	public void AddPopupScriptBuffer(int[] script, int popId, string popMsg)
	{
	}

	public void Sb_clear()
	{
	}

	public int Get_season()
	{
		return 0;
	}

	public string Get_seasonStr()
	{
		return null;
	}

	public void Draw_money_old(Graphics g, int dx, int dy, long value, int seb)
	{
	}

	public void Draw_money(Graphics g, int dx, int dy, long value, int seb, int anchor = 4)
	{
	}

	public void Draw_plusMoney(Graphics g, int dx, int dy, long value, int seb, int anchor)
	{
	}

	public void Draw_minusMoney(Graphics g, int dx, int dy, long value, int seb, int anchor)
	{
	}

	public void Draw_researchPoint(Graphics g, int dx, int dy, int researchPointId, long value, int seb, int anchor = 1)
	{
	}

	public void Draw_parsent_old(Graphics g, int dx, int dy, long value, int seb)
	{
	}

	public void Draw_parsent(Graphics g, int dx, int dy, long value, int seb, int padding, int anchor = 1)
	{
	}

	public void Draw_count(Graphics g, int dx, int dy, long value, int seb)
	{
	}

	public void Draw_count2(Graphics g, int dx, int dy, long value, int seb)
	{
	}

	public void Draw_count3(Graphics g, int dx, int dy, long value, int seb)
	{
	}

	public void Draw_count4(Graphics g, int dx, int dy, long value, int seb)
	{
	}

	public void Draw_point(Graphics g, int dx, int dy, long value, int seb, int anchor = 1)
	{
	}

	public void Draw_div(Graphics g, int dx, int dy, long value1, long value2, int seb)
	{
	}

	public void Draw_divValue_new(Graphics g, int ox, int oy, int value1, int value2, int seb1, int seb2, int ma, int anchor)
	{
	}

	public void Draw_multiValue_old(Graphics g, int dx, int dy, long value, int seb)
	{
	}

	public void Draw_multiValue(Graphics g, int ox, int oy, long value, int sebId, int signSebF, int padding, int anchor = 1)
	{
	}

	public void Draw_signValue(Graphics g, int ox, int oy, long value, int sebId, int signSebF, int padding, int anchor = 1, bool isSignFront = false)
	{
	}

	public void Draw_plusValue(Graphics g, int dx, int dy, long value, int seb, int anchor = 4, int padding = 0)
	{
	}

	public void Draw_minusValue(Graphics g, int dx, int dy, long value, int seb, int anchor = 4, int padding = 0)
	{
	}

	public void Draw_plus(Graphics g, int dx, int dy, int num, int seb)
	{
	}

	public void Draw_plus_left(Graphics g, int dx, int dy, int num, int seb)
	{
	}

	public void Draw_star(Graphics g, int ox, int oy, int starNum, int starMax, int anchor, bool isMini = false)
	{
	}

	public void Draw_star_one(Graphics g, int ox, int oy, int drawStarType)
	{
	}

	public void Draw_star_mini(Graphics g, int ox, int oy, int starNum, int padding, int anchor)
	{
	}

	public void Draw_medal_new(Graphics g, int dx, int dy, int num, bool drawMulti, int seb, int anchor)
	{
	}

	public void Draw_fukidashi(Graphics g, string str, int ox, int oy)
	{
	}

	public void Draw_fukidashiBack(Graphics g, int ox, int oy, int len, int tipOx = 0)
	{
	}

	public static int GetFig(long value)
	{
		return 0;
	}

	public static void JumpFullVersion()
	{
	}

	public static bool IsSystemLanguage()
	{
		return false;
	}

	public static string Get_removeColorTagStr(string text)
	{
		return null;
	}

	public static string Get_removeTagStr(string text)
	{
		return null;
	}

	public static int Get_picTagNum(string text)
	{
		return 0;
	}

	public void Draw_extendImg_yoko(Graphics g, Image img, int ox, int oy, int w, int h, int l_sx, int l_sy, int l_sw, int l_sh, int c_sx, int c_sy, int c_sw, int c_sh, int r_sx, int r_sy, int r_sw, int r_sh)
	{
	}

	public void Draw_extendImg_yoko(Graphics g, Image img, int ox, int oy, int w, int h, int[] img_left, int[] img_center, int[] img_right)
	{
	}

	public void Draw_extendImg_yoko2(Graphics g, Image img, int ox, int oy, int w, int h, int l_sx, int l_sy, int l_sw, int l_sh, int c_sx, int c_sy, int c_sw, int c_sh, int r_sx, int r_sy, int r_sw, int r_sh, float scale = 1f)
	{
	}

	public void Draw_extendImg_yoko2(Graphics g, Image img, int ox, int oy, int w, int h, int[] img_left, int[] img_center, int[] img_right, float scale = 1f)
	{
	}

	public void Draw_extendImg_tate(Graphics g, Image img, int ox, int oy, int w, int h, int t_sx, int t_sy, int t_sw, int t_sh, int c_sx, int c_sy, int c_sw, int c_sh, int b_sx, int b_sy, int b_sw, int b_sh)
	{
	}

	public void Draw_extendImg_tate(Graphics g, Image img, int ox, int oy, int w, int h, int[] img_top, int[] img_center, int[] img_btm)
	{
	}

	public void Draw_extendImg_tate2(Graphics g, Image img, int ox, int oy, int w, int h, int t_sx, int t_sy, int t_sw, int t_sh, int c_sx, int c_sy, int c_sw, int c_sh, int b_sx, int b_sy, int b_sw, int b_sh, float scale = 1f)
	{
	}

	public void Draw_extendImg_tate2(Graphics g, Image img, int ox, int oy, int w, int h, int[] img_top, int[] img_center, int[] img_btm, float scale = 1f)
	{
	}

	public void Draw_extendImg_tate_scale(Graphics g, Image img, int ox, int oy, int w, int h, int t_sx, int t_sy, int t_sw, int t_sh, int c_sx, int c_sy, int c_sw, int c_sh, int b_sx, int b_sy, int b_sw, int b_sh, float scale)
	{
	}

	public void Draw_extendImg_tate_scale(Graphics g, Image img, int ox, int oy, int w, int h, int[] img_top, int[] img_center, int[] img_btm, float scale)
	{
	}

	public void Draw_extendImg_tateYoko(Graphics g, Image img, int ox, int oy, int w, int h, int l_sx, int l_sy, int l_sw, int l_sh, int c_sx, int c_sy, int c_sw, int c_sh, int r_sx, int r_sy, int r_sw, int r_sh, int t_sx, int t_sy, int t_sw, int t_sh, int m_sx, int m_sy, int m_sw, int m_sh, int b_sx, int b_sy, int b_sw, int b_sh)
	{
	}

	public void Draw_extendImg_tateYoko(Graphics g, Image img, int ox, int oy, int w, int h, int[] img_left, int[] img_center, int[] img_right, int[] img_top, int[] img_middle, int[] img_btm)
	{
	}

	public void Draw_extendImg_tateYoko2(Graphics g, Image img, int ox, int oy, int w, int h, int sx1, int sy1, int sw1, int sh1)
	{
	}

	public void Draw_extendImg_tateYoko2(Graphics g, Image img, int ox, int oy, int w, int h, int[] img1)
	{
	}

	public void ClearZSortObjects()
	{
	}

	public void InsertGameObject(int type, int id, int depth, int img, int seb, int frame, int x, int y, bool dark, int layer, int alpha = 255, int scale = 100)
	{
	}

	public void DrawZSortObjects(Graphics g, int zlist)
	{
	}

	public void DrawZSortObjects(Graphics g, bool offscreen)
	{
	}

	public void DrawZSortObjects(Graphics g, int zlist, uint typeBits)
	{
	}

	public void zsort(int zlist)
	{
	}

	private void quickSort(int[][] a, int i, int j)
	{
	}

	private int pivot(int[][] a, int i, int j)
	{
		return 0;
	}

	private int partition(int[][] a, int i, int j, int x)
	{
		return 0;
	}

	public void ClearPopupMessages()
	{
	}

	public void AddPopupMessage(int id, string args)
	{
	}

	public void AddPopupMessage(int id, string args, int wait)
	{
	}

	public void AddPopupMessage(int id, string msg, int wait, int time)
	{
	}

	public void AddPopuupMessageLvUp(int id, string args, int[][] param, int charaDataId, int monsterLv = 0)
	{
	}

	public void AddPopuupMessageBossExist(int id, string args, int dataId)
	{
	}

	public void RemovePopupMessages(int id)
	{
	}

	public void Update_popupMessage()
	{
	}

	public void Draw_popupMessage(Graphics g, int bottom)
	{
	}

	public void Draw_helpMessage(Graphics g, int popupId, string text, int y, object[] objs = null)
	{
	}

	public int Draw_helpMessageMain(Graphics g, bool isDraw, int popupId, string text, int y, int backLen, object[] objs = null)
	{
		return 0;
	}

	public object[] GetPopupMessage(int key)
	{
		return null;
	}

	public bool Cheack_existPopup(int id)
	{
		return false;
	}

	public int GetExistPopupNum(int id)
	{
		return 0;
	}

	public static bool IsAmazon()
	{
		return false;
	}

	public bool IsCheatApk()
	{
		return false;
	}

	public static bool IsSC()
	{
		return false;
	}

	public static void OpenAmazonStoreBrowser(string destPackageName, string srcPackageName, string referrerName)
	{
	}

	public static void OpenGooglePlayBrowser(string destPackageName, string srcPackageName, string referrerName)
	{
	}

	public void AddEffectMagicStart(int sx, int sy)
	{
	}

	public void AddEffectMoneyUp(int sx, int sy, int value, int wait)
	{
	}

	public void AddEffectMoneyMonsterUp(int sx, int sy, int value, int wait)
	{
	}

	public void AddEffectCoin(int sx, int sy, int wait)
	{
	}

	public void Add_effectItem(int sx, int sy, int wait, int iconType, int iconIndex)
	{
	}

	public void AddEffectExplosion(int sx, int sy)
	{
	}

	public void AddEffectRecover1(int sx, int sy)
	{
	}

	public void AddEffectRecover2(int sx, int sy)
	{
	}

	public void AddEffectSatSmokeDestruct(int wait, int sx, int sy)
	{
	}

	public void AddEffectDropItem(int wait, int sx, int sy)
	{
	}

	public void AddEffectSatSmoke(int effId, int wait, int sx, int sy)
	{
	}

	public void AddEffectVStop(int id, int sx, int sy, int wait, params int[] ary)
	{
	}

	public void AddEffectAnime(int effId, int sx, int sy, int wait, int value)
	{
	}

	public void Update_effect()
	{
	}

	public void RemoveeEffect()
	{
	}

	public void DrawEffect(Graphics g)
	{
	}

	public void SetEffectData()
	{
	}

	public int GetEffectV0(int effectId)
	{
		return 0;
	}

	public int GetEffectA(int effectId)
	{
		return 0;
	}

	public bool Is_openHighSpeed()
	{
		return false;
	}

	public void Set_openHighSpeed(bool ok)
	{
	}

	public bool Is_ending()
	{
		return false;
	}

	public void Set_ending(bool ok)
	{
	}

	public bool Is_qualityDraw()
	{
		return false;
	}

	public void Set_qualityDraw(int value)
	{
	}

	public int Get_qualityDraw()
	{
		return 0;
	}

	public bool Is_qualityDraw2()
	{
		return false;
	}

	public bool GetIsJobMasterSkip()
	{
		return false;
	}
}
