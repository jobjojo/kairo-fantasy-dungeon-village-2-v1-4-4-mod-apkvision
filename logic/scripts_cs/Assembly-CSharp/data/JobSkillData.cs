using game;
using main;

namespace data;

public class JobSkillData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string tag_;

	public string name_;

	public int type_;

	public int value1_;

	public int value2_;

	public string explain_;

	public const int TYPE_TAX = 0;

	public const int TYPE_PRICEUP_TENANT = 2;

	public const int TYPE_FARM_UP = 3;

	public const int TYPE_MAGIC_GROUP = 4;

	public const int TYPE_RECOVER_GROUP = 5;

	public const int TYPE_FRIENDMONSTER_UP = 6;

	public const int TYPE_GETEXP_UP = 9;

	public const int TYPE_GETMONEY_UP = 10;

	public const int TYPE_DUNGEONQUEST_UP = 11;

	public const int TYPE_BUILD_UP = 12;

	public const int TYPE_ITEMDROP_UP = 13;

	public const int TYPE_TENANT_PLANT_UP = 14;

	public const int TYPE_COST_ASEVENT_DOWN = 15;

	public const int TYPE_COST_PRESENT_DOWN = 16;

	public const int TYPE_STATUS_POISON = 17;

	public const int TYPE_STATUS_CONFUSE = 18;

	public const int TYPE_STATUS_SLEEP = 19;

	public const int TYPE_TENANTPRICEUP_GROUP_STORE = 20;

	public const int TYPE_TENANTPRICEUP_GROUP_COOK = 21;

	public const int TYPE_TENANTPRICEUP_GROUP_BATTLE = 22;

	public const int TYPE_TENANTPRICEUP_GROUP_ENTERTAINMENT = 23;

	public const int TYPE_TENANTPRICEUP_GROUP_STUDY = 24;

	public const int TYPE_TENANTPRICEUP_GROUP_CASTLE = 25;

	public const int TYPE_WEAPONBONUS_SORD = 30;

	public const int TYPE_WEAPONBONUS_AX = 31;

	public const int TYPE_WEAPONBONUS_WAND = 32;

	public const int TYPE_WEAPONBONUS_SPEAR = 33;

	public const int TYPE_WEAPONBONUS_RAPIR = 34;

	public const int TYPE_WEAPONBONUS_BOW = 35;

	public const int TYPE_WEAPONBONUS_GUN = 36;

	public const int TYPE_ARMOURBONUS_SHIELD = 38;

	public const int TYPE_MAX = 40;

	private static int[] TYPE_NUM_ARY;

	public JobSkillData()
	{
	}

	public JobSkillData(string src)
	{
	}

	public void Load(string src)
	{
	}

	public static void Setting()
	{
	}

	public void ChangeState(int nextState)
	{
	}

	public bool Is_type(int type)
	{
		return false;
	}

	public static void Set_typeNumAry()
	{
	}

	public static int Get_typeNum(int type)
	{
		return 0;
	}
}
