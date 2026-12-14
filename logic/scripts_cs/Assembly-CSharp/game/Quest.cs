using data;
using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace game;

public class Quest
{
	public static AppData apdat_;

	private static UserData udat_;

	public int objId_;

	public int dataId_;

	public int treasureLv_;

	public int[] address_;

	public Tenant dungeon_;

	public MAA maa_;

	public int state_;

	public int stateCnt_;

	public bool new_;

	public int[] paramI_;

	public Vector<CharacterData> joinQuestCharaDataList_;

	public const int STATE_NORMAL = 0;

	public const int LOOT_MONEY = 0;

	public const int LOOT_ITEM = 1;

	public const int LOOT_WEAPON = 2;

	public const int LOOT_ARMOUR = 3;

	public const int LOOT_ACCESSORY = 4;

	public const int PARAMI_QUESTACTWEEKNUM = 0;

	public const int PARAMI_EXIST_WEEKNUM = 1;

	public const int PARAMI_MAX = 2;

	public int deserializeFinal_dungeonId_;

	public int deserializeFinal_maaId_;

	private static int[] camera_pos;

	public const int QUEST_REVENGE_EXISTMONTHNUM = 2;

	public static void Setting()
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

	public bool Update()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public void Change_state(int nextState)
	{
	}

	public static Quest Generate_quest(QuestData guestData, int[] address)
	{
		return null;
	}

	public void Set_dungeonData(Tenant dungeon)
	{
	}

	public void Set_dungeon(Tenant dungeon)
	{
	}

	public Tenant Get_dungeon()
	{
		return null;
	}

	public static int[] Get_questAppearAddress()
	{
		return null;
	}

	public static bool GetQuestAppearAddress2(int[] address)
	{
		return false;
	}

	public void Finish_quest()
	{
	}

	public void Clear_quest()
	{
	}

	public void Quit_quest()
	{
	}

	public QuestData Get_questData()
	{
		return null;
	}

	public void Set_objId(int objId)
	{
	}

	public int Get_objId()
	{
		return 0;
	}

	public static int Get_uniqueId()
	{
		return 0;
	}

	public static Quest Get_quest_fromObjId(int objId)
	{
		return null;
	}

	public bool Is_selectQuest()
	{
		return false;
	}

	public CharacterData Get_monsterTamer()
	{
		return null;
	}

	public int Get_dungeonDifficultEva()
	{
		return 0;
	}

	public void Cnt_weekNum()
	{
	}
}
