using game;
using java.io;
using main;

namespace data;

public class RankUpTermData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string name_;

	public int worldMapDataId_;

	public int worldMapIndex_;

	public int[] terms_;

	public int[] termValues_;

	public int[][] execsScript_;

	public int[] paramI_;

	public const int PARAMI_MAX = 0;

	public const int FLAG_INIT = 1;

	public const int RANK_MIN = 0;

	public const int RANK_MAX = 5;

	public const int TERMTYPE_MONTHSELL = 0;

	public const int TERMTYPE_TENANTNUM = 1;

	public const int TERMTYPE_MYHOMENUM = 2;

	public const int TERMTYPE_TENANT = 3;

	public const int TERMTYPE_QUESTCLEAR = 4;

	public const int TERMTYPE_TOWNPOPULAR = 5;

	public const int TERMTYPE_ASEVENTNUM = 6;

	public const int TERMTYPE_MAX = 7;

	public static readonly string[][] TERM_NAME;

	public static readonly int[][] TERM_NUM_SEB;

	public static readonly int[] TERMTYPE_ICON_INDEX;

	public static readonly int[] TERMTYPE_STR_LIMIT;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public static int[] TERM_VALUE;

	public static bool[] rankUpTerm_ch;

	public static int[] rankUpTerm_value;

	public RankUpTermData()
	{
	}

	public RankUpTermData(string src)
	{
	}

	public void Load(string src)
	{
	}

	public static bool ChRankUpTerm(int nowRank)
	{
		return false;
	}

	public void NewGame()
	{
	}

	public void Init()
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

	public static RankUpTermData Get_rankUpTerm()
	{
		return null;
	}

	public static RankUpTermData Get_rankUpTerm(int townRank)
	{
		return null;
	}
}
