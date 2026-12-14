using game;
using java.io;
using java.util;
using main;

namespace data;

public class NickNameData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string tag_;

	public string name_;

	public int[] attributeDatas_;

	public int multiParsent_;

	public int rare_;

	public int[] paramI_;

	public const int PARAMI_MAX = 0;

	public const int FLAG_INIT = 1;

	public const int FLAG_ALL_CHECK = 2;

	public const int FLAG_NOT_USE = 4;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int[] workAry_;

	public int value1_;

	public static Vector<NickNameData> work_nickNameDataList;

	public const int MANNERI_VALUE = 3;

	public NickNameData()
	{
	}

	public NickNameData(string src)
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

	public static NickNameData Get_rankingNickNameData(Vector attributeDataList)
	{
		return null;
	}

	public int Get_rareNum(bool checkContinueNum)
	{
		return 0;
	}

	public TitleDictionaryData Get_titleDictionaryData()
	{
		return null;
	}
}
