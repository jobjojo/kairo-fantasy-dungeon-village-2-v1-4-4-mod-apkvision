using game;
using java.io;
using java.util;
using main;

namespace data;

public class WorldMapData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string tag_;

	public string name_;

	public int spProcType_;

	public string initTownName_;

	public string mapFileName_;

	public int[] fenceId_;

	public int[] gateId_;

	public int isGateSeb8_;

	public int gateDirect_;

	public int[] bossQuestDataIds_;

	public int[] versatilityQuestDatas_;

	public int[][] execsScript_worldMapDiscover_;

	public int monsterLvMin_;

	public int myHomeTenantDataId_;

	public int[] rankUp_guestDatas_;

	public int[][] portObjData_;

	public int[] paramI_;

	public string[] paramS_;

	public const int FLAG_INIT = 1;

	public const int FLAG_GAMESTART = 2;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int PARAMI_GAMEFLAG = 0;

	public const int PARAMI_MANAGENUM = 1;

	public const int PARAMI_CLEARNUM = 2;

	public const int PARAMI_HIGHSCORE = 3;

	public const int PARAMI_HIGHSCORE_CHARADATA1 = 4;

	public const int PARAMI_HIGHSCORE_CHARADATA2 = 5;

	public const int PARAMI_HIGHSCORE_CHARADATA3 = 6;

	public const int PARAMI_HIGHSCORE_CHARADATA4 = 7;

	public const int PARAMI_QUESTCLEAR_NUM = 8;

	public const int PARAMI_PORT_ASEVENTABLE = 9;

	public const int PARAMI_SAVEVERSION = 10;

	public const int PARAMI_SAVE_EVENTNUM_LEN = 11;

	public const int PARAMI_MANAGE_MONTHNUM = 12;

	public const int PARAMI_RANKUP_MONTHSELLTOP = 13;

	public const int PARAMI_RANKUP_QUESTCLEARNUM = 14;

	public const int PARAMI_RANKUP_ASEVENTNUM = 15;

	public const int PARAMI_TOWNRANK = 16;

	public const int PARAMI_MAX = 17;

	public const int PARAMS_TOWNNAME = 0;

	public const int PARAMS_MAX = 1;

	public bool[] save_eventNum_;

	public static WorldMapData data_testGameStartData;

	public const int SPPROCTYPE_TEST_WEAPON = 1;

	public const int GAMEFLAG_GET_VEICLEPLACE_HORSE = 1;

	public const int GAMEFLAG_GET_VEICLEPLACE_BALLOON = 2;

	public const int GAMEFLAG_GET_VEICLEPLACE_AIRSHIP = 4;

	private static Vector<CharacterData> work_highScoreCharaDataList;

	private static Vector<CharacterData> work_highScoreCharaDataList2;

	public const int WORLDMAPDATA_SAVEDATA_VERSION = 1;

	public WorldMapData()
	{
	}

	public WorldMapData(string src)
	{
	}

	public static void Setting()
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

	public bool IsSpProc(int spProcType)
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

	public void Set_townName(string townName, bool isUpdateSaveName = true)
	{
	}

	public string Get_townName()
	{
		return null;
	}

	public WorldMapData Get_nextWorldMapData()
	{
		return null;
	}

	public void Add_manageNum()
	{
	}

	public bool Is_manageOnce()
	{
		return false;
	}

	public bool Is_existHighScore()
	{
		return false;
	}

	public int Get_highScore()
	{
		return 0;
	}

	public void Set_highScore(int highScore)
	{
	}

	public Vector<CharacterData> Get_highScoreCharaDataList()
	{
		return null;
	}

	public void Set_highScoreCharaDataList()
	{
	}

	public TenantData Get_myHomeData()
	{
		return null;
	}

	public int Get_areaCharaFindNum()
	{
		return 0;
	}

	public void Set_portAsEventAble(bool isAble)
	{
	}

	public bool Is_portAsEventAble()
	{
		return false;
	}

	public void Set_saveDataVersion()
	{
	}

	public int Get_saveDataVersion()
	{
		return 0;
	}

	public void Add_manageMonthNum()
	{
	}

	public int Get_manageMonthNum()
	{
		return 0;
	}

	public void Set_townRank()
	{
	}

	public int Get_townRank()
	{
		return 0;
	}

	public bool Is_areaCharaAllClear()
	{
		return false;
	}
}
