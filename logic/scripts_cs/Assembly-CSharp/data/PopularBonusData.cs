using game;
using java.io;
using java.util;
using main;

namespace data;

public class PopularBonusData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string name_;

	public int termValue_;

	public int[][][] execsScriptAry_;

	public int[] paramI_;

	public int[] findState_;

	public const int FLAG_INIT = 1;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int PARAMI_MAX = 0;

	private static Vector<CharacterData> work_charaDataList;

	public PopularBonusData()
	{
	}

	public PopularBonusData(string src)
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

	public void Set_findState(int state)
	{
	}

	public int Get_findState()
	{
		return 0;
	}

	public int[][] Get_exeScript()
	{
		return null;
	}

	public void Proc_exeScript()
	{
	}
}
