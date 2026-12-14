using data;
using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace game;

public class MAA
{
	public AppData apdat_;

	private UserData udat_;

	public int objId_;

	public int[] address_;

	public int appearNumSum_;

	public int appearNumMax_;

	public int getExpSum_;

	public int maType_;

	public MAAGroup maaGroup_;

	public Quest quest_;

	public int state_;

	public int stateCnt_;

	public int withdrawalCnt_;

	public int appearNum_;

	public int[] paramI_;

	public int aroundHumanNum_;

	public int[][] mapEva_human_base;

	public int[][] mapEva_human_chara;

	public int[][] mapEva_monster_base;

	public int[][] mapEva_monster_chara;

	public Vector monsterList_;

	public const int PARAMI_WORK = 0;

	public const int PARAMI_MAX = 1;

	public const int STATE_NORMAL = 0;

	public const int STATE_DISAPPEAR = 1;

	public const int STATE_BOSS = 2;

	public const int STATE_QUEST = 3;

	public const int DISAPPEAR_TIME = 100;

	public const int MAA_APPEAR_W = 3;

	public const int MAA_GENERATE_W = 4;

	public const int MATYPE_NORMAL = 0;

	public const int MATYPE_BOSS = 1;

	public const int MATYPE_QUEST = 2;

	public const int WITHDRAWAL_TIME = 600;

	public int temp_disAddress;

	public int deserializeFinal_questId_;

	private static Vector walkAreaList;

	private static Vector getExpCharaList;

	public static readonly int[] APPEAR_NUM;

	public static readonly int[] APPEAR_NUM_AFTER5YEAR;

	public static int GMAB_ERROR_LINE;

	public static string[] GMAB_ERROR_STR;

	public void Init()
	{
	}

	public void ChangeState(int nextState)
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

	public bool Update()
	{
		return false;
	}

	public bool IsAppearMonster()
	{
		return false;
	}

	public bool IsAppearMonster2(QuestData questData)
	{
		return false;
	}

	public int GetAppearRate()
	{
		return 0;
	}

	public Character2 Appear_monster(int[] appear_address, bool sizeCheck, int monsterDataId, int monsterObjType)
	{
		return null;
	}

	public void Draw(Graphics g)
	{
	}

	public void Draw_afterZSort(Graphics g)
	{
	}

	public static MAA Generate_monsterAppearBox(int maType, int[] appear_address, Character2 boss)
	{
		return null;
	}

	public static void AddMyExp(Character2 monster)
	{
	}

	public static void Generate_MAAGroupFromChara(MAA maa, Character2 charger, Character2 target)
	{
	}

	public void Proc_monsterAppear()
	{
	}

	public void Proc_monsterAppear2(QuestData questData)
	{
	}

	public static void AppearMonsterFromHuman(Character2 chara)
	{
	}

	public void Dissolution()
	{
	}

	public void Set_objId(int objId)
	{
	}

	public int Get_objId()
	{
		return 0;
	}

	public static int GetUniqueId()
	{
		return 0;
	}

	public void Set_quest(Quest quest)
	{
	}

	public Quest Get_quest()
	{
		return null;
	}
}
