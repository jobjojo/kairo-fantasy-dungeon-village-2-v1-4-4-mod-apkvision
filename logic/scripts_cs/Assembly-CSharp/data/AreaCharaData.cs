using game;
using java.io;
using kairo.unity.ui;
using main;

namespace data;

public class AreaCharaData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string tag_;

	public string name_;

	public int type_;

	public int charaDataId_;

	public string comment_;

	public int[][] termsScript_;

	public int[] attributeDataIds_;

	public int worldMapDataId_;

	public int worldMapIndex_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int FLAG_INIT = 1;

	public const int TYPE_GUEST = 0;

	public const int TYPE_CHARA = 1;

	public AreaCharaData()
	{
	}

	public AreaCharaData(string src)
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

	public bool Is_typeGuest()
	{
		return false;
	}

	public bool Is_typeChara()
	{
		return false;
	}

	public void Draw_icon(Graphics g, int ox, int oy, int direct)
	{
	}

	public string Get_name()
	{
		return null;
	}

	public static void Proc_checkAepparAll()
	{
	}

	private bool Check_appear()
	{
		return false;
	}

	public AttributeData Get_topAttributeData()
	{
		return null;
	}

	public CharacterData Get_charaData()
	{
		return null;
	}

	public GuestData Get_guestData()
	{
		return null;
	}

	public void Set_termValue(int index, ref int attributeDataId, ref int termValue)
	{
	}

	public bool Is_termOk(int index)
	{
		return false;
	}

	public bool Is_termOkAll()
	{
		return false;
	}

	public void Draw_chara(Graphics g, int ox, int oy, int seb, int direct, int animeIndex, int gameFlag, int updateCnt)
	{
	}
}
