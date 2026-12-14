using game;
using java.io;
using main;

namespace data;

public class MagicPotRecipeData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string name_;

	public int procType_;

	public int objType_;

	public int objDataId_;

	public int xlsEva_;

	public int mpotKnowLedge_;

	public int findWorldMapDataId_;

	public int[] xls_paramRate_;

	public int[] xls_paramMulti_;

	public int[] mpotParam_;

	public const int FLAG_INIT = 1;

	public const int FLAG_ISGAMEDATA = 2;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int PROCTYPE_EXCHANGEPOINT = 0;

	public const int PROCTYPE_WEAPON = 1;

	public const int TYPE_ITEM = 0;

	public const int TYPE_WEAPON = 1;

	public const int TYPE_ARMOUR = 2;

	public const int TYPE_ACCESSORY = 3;

	public const int TYPE_TENANT = 4;

	public int value1_;

	private const int MAGICPOTPARAM_COSTUPLV = 5;

	public MagicPotRecipeData()
	{
	}

	public MagicPotRecipeData(string src)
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

	public void Set_drawInfo(ref int icon_mode, ref int icon_index, ref string objName, ref int haveNum)
	{
	}

	public void Set_createInfo(ref bool chCreate, ref string chCreateName)
	{
	}

	public int Get_magicPotParam(int id)
	{
		return 0;
	}

	public string Get_name()
	{
		return null;
	}
}
