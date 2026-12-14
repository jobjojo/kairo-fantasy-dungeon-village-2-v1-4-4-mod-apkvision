using game;
using java.io;
using main;

namespace data;

public class GuestData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string tag_;

	public string name_;

	public int imgId_;

	public int worldMapDataId_;

	public int incomeRate_;

	public int[] paramI_;

	public const int PARAMI_GAMEFLAG = 0;

	public const int PARAMI_MAX = 1;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int FLAG_INIT = 1;

	public GuestData()
	{
	}

	public GuestData(string src)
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

	public string Get_name()
	{
		return null;
	}

	public WorldMapData Get_worldMapData()
	{
		return null;
	}
}
