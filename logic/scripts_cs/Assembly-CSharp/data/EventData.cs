namespace data;

public class EventData : BaseData
{
	public const int TERM_NG = 0;

	public const int TERM_MONEY = 1;

	public const int TERM_EVENT = 2;

	public const int TERM_YEAR = 3;

	public const int TERM_MONTH = 4;

	public const int TERM_WEEK = 5;

	public const int TERM_HOUR = 6;

	public const int TERM_TOWN_POPULAR = 7;

	public const int TERM_CONTEST_POPULAR = 8;

	public const int TERM_CONTEST_ATTRIBUTE = 9;

	public const int TERM_CONTEST_CHARA_GUEST = 10;

	public const int TERM_CONTEST_CHARA_ELSE = 11;

	public const int TERM_TENANT_EXIST = 12;

	public const int TERM_EVENT_EXECUTE = 13;

	public const int TERM_PRESENT_NUM = 14;

	public const int TERM_ACT_BUILD = 15;

	public const int TERM_BUILD_MYHOMENUM = 16;

	public const int SCR_MONEY = 0;

	public const int SCR_EVENT = 1;

	public const int SCR_TALK = 2;

	public const int SCR_TALK_CHARA = 3;

	public const int SCR_NEWS = 4;

	public const int SCR_EVTMSG = 5;

	public const int SCR_DELAY = 6;

	public const int SCR_WAIT = 7;

	public const int SCR_FLAG_ON = 8;

	public const int SCR_FLAG_OFF = 9;

	public const int SCR_DUNGEON_SELECT = 10;

	public const int SCR_BOSS_APPEAR = 11;

	public const int SCR_FIRST_CHARA = 12;

	public const int SCR_FIRST_MAA = 13;

	public const int SCR_FIRST_DUNGEON = 14;

	public const int SCR_CONTESTJUDGE_APPEAR = 15;

	public const int SCR_MEALCENEMONY = 16;

	public const int SCR_RANKUP = 17;

	public const int SCR_ASEVENT_GENERIC = 18;

	public const int SCR_ALL_NICONICO_UP = 19;

	public const int SCR_ADVERTISE = 20;

	public const int SCR_TENANT = 21;

	public const int SCR_CHARA = 22;

	public const int SCR_CHARA_MONSTER = 23;

	public const int SCR_TOWNPOPULAR_STOCK = 24;

	public const int SCR_TOWNPOPULAR = 25;

	public const int SCR_THANKS_TENANT = 26;

	public const int SCR_THANKS_WEAPON = 27;

	public const int SCR_THANKS_ARMOUR = 28;

	public const int SCR_THANKS_ACCESSORY = 29;

	public const int SCR_THANKS_ITEM = 30;

	public const int SCR_MEDAL = 31;

	public const int SCR_GET_JOB_AWARD = 32;

	public const int SCR_TP_LOCKOFF = 33;

	public const int SCR_ADD_SHOP = 34;

	public const int SCR_TAX_INCOME = 35;

	public const int SCR_TENANT_BONUS = 36;

	public const int SCR_SUBFORM = 37;

	public const int SCR_BONUSGET_FROM_ASSOCIATION = 38;

	public const int SCR_BONUSGET_FROM_TOWNGUIDE = 39;

	public const int SCR_BONUSGET_NORMAL = 40;

	public const int SCR_BONUSGET_FROM_PUMPKIN = 41;

	public const int SCR_BONUSGET_FROM_CHARA = 42;

	public const int SCR_BONUSGET_FROM_CHARACTERS = 43;

	public const int SCR_BONUSGET_FROM_GUEST = 44;

	public const int SCR_TOWNPOPULAR_ACT = 45;

	public const int SCR_MENU_OPEN = 46;

	public const int SCR_WORLDMAP_DISCOVER = 47;

	public const int SCR_FADEIN = 48;

	public const int SCR_FADEOUT = 49;

	public const int SCR_CONTESTDATA = 50;

	public const int SCR_SUBWINDOW_REVIEW = 51;

	public const int SCR_RESEARCHP_TOWNPOINT = 52;

	public const int SCR_RESEARCHP_DIAPONIT = 53;

	public string name_;

	public int type_;

	public int[][] termsScript_;

	public int[][] execsScript_;

	public static string[] stringTable_;

	public const int SUBFORMID_RANKUPJUDGE = 0;

	public const int TYPE_SYSTEM = 0;

	public const int TYPE_ONCE_EVENT = 1;

	private static int LOAD_TITLESKIP;

	public EventData()
	{
	}

	public EventData(string src)
	{
	}

	public void Load(string src)
	{
	}

	public static int[][] ReadScript(string source)
	{
		return null;
	}

	public static bool CheckScript(int[][] script, int scrId)
	{
		return false;
	}

	public static int Search(EventData[] events, int id)
	{
		return 0;
	}

	public static void LoadStringTable(string src)
	{
	}
}
