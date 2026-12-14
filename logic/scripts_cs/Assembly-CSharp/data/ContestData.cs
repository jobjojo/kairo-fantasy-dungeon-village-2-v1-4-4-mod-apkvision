using game;
using java.io;
using kairo.unity.ui;
using main;

namespace data;

public class ContestData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string name_;

	public int spProcType_;

	public int[][] termsScript_;

	public int[][] execsScript_;

	public int rankUpTermValue_;

	public int rank_;

	public int dispRank_;

	public int rare_;

	public int passingScore_;

	public int joinCost_;

	public string theme_;

	public int[] attributeDataIds_;

	public string[] judge_comment_;

	public int[][][] termsScripts_judge_;

	public int[][][] termsScripts_chara_;

	public int[][] termsScript_join_;

	public int[][] execsScript_victory_;

	public int[][] execsScript_victory2_;

	public int[][] execsScript_victory_second_;

	public int[][] execsScript_victory_second2_;

	public int appearMapFlag_;

	public string explain_;

	public int[] paramI_;

	public const int PARAMI_PASSOK_NUM = 0;

	public const int PARAMI_PASSOK_NUM_WORLDMAPSAVE = 1;

	public const int PARAMI_PRI_SCORE = 2;

	public const int PARAMI_JOINNUM = 3;

	public const int PARAMI_CONTEST_SCORE1 = 4;

	public const int PARAMI_CONTEST_SCORE2 = 5;

	public const int PARAMI_CONTEST_SCORE3 = 6;

	public const int PARAMI_CONTEST_CHEERFLAG = 7;

	public const int PARAMI_MAX = 8;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int FLAG_INIT = 1;

	public const int TROPHY_FIRST = 0;

	public const int TROPHY_NONE = 1;

	public const int TROPHY_COPPER = 2;

	public const int TROPHY_SILVER = 3;

	public const int TROPHY_GOLD = 4;

	public const int SPPROCTYPE_RANKUPCONTEST = 1;

	public const int SPPROCTYPE_MOVING_REFLESH = 2;

	public ContestData()
	{
	}

	public ContestData(string src)
	{
	}

	public void Load(string src)
	{
	}

	public static void Setting()
	{
	}

	public void NewGame()
	{
	}

	public void Init()
	{
	}

	public void ChangeState(int nextState)
	{
	}

	public override void Serialize(OutputStream os)
	{
	}

	public override void Deserialize(InputStream var_is)
	{
	}

	public int Get_judgeScore_judge(int judgeScriptIndex)
	{
		return 0;
	}

	public int Get_judgeScore_oneElement(int[] judgeScript)
	{
		return 0;
	}

	public void Add_passOkNum()
	{
	}

	public bool Is_passOnce()
	{
		return false;
	}

	public bool Is_passOnce_worldMapSave()
	{
		return false;
	}

	public static void Proc_chFindInfo()
	{
	}

	public static void Draw_judgeIcon(Graphics g, int ox, int oy, int[] judgeScript)
	{
	}

	public int[][] Get_victoryScript(bool isFullScore)
	{
		return null;
	}

	public string Get_judgeComment(int judgeIndex)
	{
		return null;
	}

	public AttributeData Get_judgeAttributeData(int index)
	{
		return null;
	}

	public void Draw_judgeChara(Graphics g, int ox, int oy, int index, int direct, int charaSeb = 0, int updateCnt = 0)
	{
	}

	public void Draw_judgeChara_icon(Graphics g, int ox, int oy, int index, int direct, int clipW, int clipH, int charaSeb = 0, int updateCnt = 0)
	{
	}

	public GuestData Get_judgeGuestData()
	{
		return null;
	}

	public void Set_contestScore(int index, int score)
	{
	}

	public int Get_contestScore(int index)
	{
		return 0;
	}

	public int Get_contestScoreSum()
	{
		return 0;
	}

	public bool IsSpProc(int spProcType)
	{
		return false;
	}

	public static int Get_nextRankUpContestParcent()
	{
		return 0;
	}

	public static void Proc_checkAppearContestAll()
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

	public void Set_joinInfo(int score)
	{
	}

	public bool Is_belongWorldMap(WorldMapData worldMapData)
	{
		return false;
	}

	public void Set_termValue(int index, ref int attributeDataId, ref int termValue)
	{
	}

	public bool Is_termOk(int index)
	{
		return false;
	}

	public bool Is_termOkAll()
	{
		return false;
	}

	public string Get_name(bool addStrContest = true)
	{
		return null;
	}

	public TitleDictionaryData Get_titleDictionaryData()
	{
		return null;
	}

	public static bool Is_existClear()
	{
		return false;
	}
}
