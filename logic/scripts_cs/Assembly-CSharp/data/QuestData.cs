using game;
using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace data;

public class QuestData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	private string name_;

	private string nameDiscover_;

	public int spProcType_;

	public int type_;

	public int dungeonSearchBack_;

	public int appearQuestRank_;

	public int xls_cost_;

	public int[] dungeon_tenantData_;

	public int[] dungeon_treasureNum_;

	public int[] xls_monster_zakoData_;

	public int xls_monster_bossData_;

	private int xls_monster_num_;

	public int xls_monster_sameTimeAdd_;

	public int[] dieEventParam_;

	public int[][] execsScript_;

	public int[][] execsScript_bossQuest_appear_;

	public int[][] execsScript_bossQuest_win_;

	public int[][] execsScript_bossQuest_appear2_;

	public int[][] execsScript_bossQuest_win2_;

	public int upTownPopular_;

	public int appearMapFlag_;

	public int[][] attributeParam_;

	public int[] paramI_;

	public int[] monster_zakoData_;

	public const int FLAG_INIT = 1;

	public const int FLAG_QUEST_BOSS = 2;

	public const int FLAG_QUEST_MANYMONSTER = 4;

	public const int FLAG_QUEST_RARE_DUNGEON = 8;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int PARAMI_CLEARNUM = 0;

	public const int PARAMI_MONSTER_BOSSDATAID = 1;

	public const int PARAMI_MONSTER_NUM = 2;

	public const int PARAMI_GAMEFLAG = 3;

	public const int PARAMI_QUESTCOST = 4;

	public const int PARAMI_MAX = 5;

	public const int TYPE_DUNGEON = 0;

	public const int TYPE_MONSTER = 1;

	public const int TYPE_CAPTURE = 2;

	public const int TYPE_REVENGE = 3;

	public const int TREASURELV_MIN = 1;

	public const int TREASURELV_MAX = 9;

	public const int JOIN_MIN = 3;

	public const int JOIN_MAX = 9;

	public const int JOIN_ADD = -1;

	public static int CH_MODE;

	public static int CH_INDEX;

	public int value1_;

	private static Vector<QuestData> work_questDataList;

	private static Vector<MonsterData> work_monsterDataList;

	private static Vector<MonsterData> work_monsterDataList2;

	private static Vector<MonsterData> work_monsterDataList_notfind;

	private static Vector<MonsterData> work_beFriendMonsterDataList;

	private static Vector<MonsterData> work_beFriendMonsterDataList2;

	public const int GAMEFLAG_APPEAR_REVENGEMATCH = 1;

	public const int SPPROCTYPE_APPEAR_ALLZAKO = 1;

	public QuestData()
	{
	}

	public QuestData(string src)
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

	public void ChangeState(int state)
	{
	}

	public override void Serialize(OutputStream os)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}

	public string Get_name(bool pic = false)
	{
		return null;
	}

	public string Get_name(int bossQuestLoopNum, bool pic = false)
	{
		return null;
	}

	public string Get_nameDiscover()
	{
		return null;
	}

	public bool Is_typeDungeon()
	{
		return false;
	}

	public bool Is_typeMonster()
	{
		return false;
	}

	public bool Is_typeRevenge()
	{
		return false;
	}

	public static int Get_dieEventQuestType()
	{
		return 0;
	}

	public bool Check_dieEvent()
	{
		return false;
	}

	public void Draw_icon(Graphics g, int ox, int oy)
	{
	}

	public string Get_drawIconPicStr()
	{
		return null;
	}

	public bool Is_bossQuestData()
	{
		return false;
	}

	public bool Is_mapLastBossQuestData(WorldMapData worldMapData)
	{
		return false;
	}

	public int[] Get_monsterZakoDataIds()
	{
		return null;
	}

	public MonsterData Get_monsterZakoData(int index)
	{
		return null;
	}

	public MonsterData Get_bossMonsterData()
	{
		return null;
	}

	public int Get_monsterNum()
	{
		return 0;
	}

	public static QuestData Create_monsterInfo()
	{
		return null;
	}

	public MonsterData Get_beFriendMonsterData()
	{
		return null;
	}

	public int Get_dungeonBackImgId()
	{
		return 0;
	}

	public bool Is_appearAbleQuest(int worldMapDataId)
	{
		return false;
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

	public int Get_questCost()
	{
		return 0;
	}

	public void Set_questCost()
	{
	}

	public bool IsSpProc(int spProcType)
	{
		return false;
	}

	public void Proc_updateQuestMonsterData()
	{
	}
}
