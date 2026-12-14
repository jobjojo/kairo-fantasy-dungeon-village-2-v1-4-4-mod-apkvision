using game;
using main;

namespace data;

public class CharaSebSetData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string name_;

	public int[] sebDataId_;

	public int[] animeFrame_;

	public int spProcType_;

	public const int FLAG_ROOP = 1;

	public const int FLAG_BATTLETYPE_DATA = 2;

	public static CharaSebSetData data_rideChargeData;

	public const int SPPROCTYPE_HEAD_2F_INVERSION = 1;

	public const int SPPROCTYPE_HEAD_1F_MAGIC = 2;

	public const int SPPROCTYPE_RIDECHARGE2 = 4;

	public CharaSebSetData()
	{
	}

	public CharaSebSetData(string src)
	{
	}

	public static void Setting()
	{
	}

	public void Load(string src)
	{
	}

	public bool IsSpProc(int spProcType)
	{
		return false;
	}

	public int Get_allAnimeTime()
	{
		return 0;
	}

	public static int Get_allAnimeTime(int seb)
	{
		return 0;
	}

	public int Get_actionTime()
	{
		return 0;
	}

	public int Get_animeTime(int index)
	{
		return 0;
	}

	public void NewGame()
	{
	}

	public void Init()
	{
	}

	public static CharaSebData Get_charaSebData(int seb, int direct)
	{
		return null;
	}

	public static CharaSebSetData Get_charaSebSetData(int seb)
	{
		return null;
	}

	public int Get_animeIndex(int cnt)
	{
		return 0;
	}
}
