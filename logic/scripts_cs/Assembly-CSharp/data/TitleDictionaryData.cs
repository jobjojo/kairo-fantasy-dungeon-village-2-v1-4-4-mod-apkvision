using game;
using java.io;
using kairo.unity.ui;
using main;

namespace data;

public class TitleDictionaryData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string tag_;

	public string name_;

	public int contestDataId_;

	public int nickNameDataId_;

	public int[] paramI_;

	public const int PARAMI_MAX = 0;

	public const int FLAG_INIT = 1;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int[] workAry_;

	public TitleDictionaryData()
	{
	}

	public TitleDictionaryData(string src)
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

	public ContestData Get_contestData()
	{
		return null;
	}

	public bool Is_contestData()
	{
		return false;
	}

	public NickNameData Get_nickNameData()
	{
		return null;
	}

	public bool Is_nickNameData()
	{
		return false;
	}

	public void Draw_icon(Graphics g, int ox, int oy)
	{
	}

	public string Get_name()
	{
		return null;
	}

	public int Get_rare()
	{
		return 0;
	}

	public static bool Is_existNew()
	{
		return false;
	}
}
