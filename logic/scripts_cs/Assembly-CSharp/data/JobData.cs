using game;
using java.io;
using java.util;
using main;

namespace data;

public class JobData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string tag_;

	public string name_;

	public int xlsEva_;

	public int xls_appearImage_value_;

	public int xls_appearImage_worldMap_;

	public int[] needJobDatas_;

	public int older_;

	public int spProcType_;

	public int[] imgId_;

	public int[] jobFaceImgId_;

	public int genderType_;

	public int battleType_;

	public int presentType_;

	public int jobBonusType_;

	public int[] xls_paramRate_;

	public int[] xls_paramMax_;

	public int[] xls_jobRate_;

	public int[] salary_;

	public int[] tenantUseDifficult_;

	public int jobChangeCost_;

	public int jobChangeCost_diamondPoint_;

	public int jobChangeMedalNum_;

	public int[] presentItemType_;

	public int masterBonusType_;

	public int masterBonusValue_;

	public int lvUpDifficult_;

	public int lvUpBPRoot_;

	public int jobSkillDataId_;

	public int[] xls_magicDatas_;

	public int[] surportItemDatas_;

	public int initEquipWeaponType_;

	public int[][] attributeParam_;

	public const int CHARGETYPE_SLASH = 0;

	public const int CHARGETYPE_BOW = 1;

	public const int BATTLETYPE_NIGHT = 0;

	public const int BATTLETYPE_MAGIC = 1;

	public const int BATTLETYPE_MONK = 2;

	public const int BATTLETYPE_BOW = 3;

	public const int BATTLETYPE_KING = 4;

	public const int FLAG_INIT = 1;

	public const int FLAG_MAGIC = 2;

	public const int FLAG_ADVENTURE = 4;

	public const int GENDER_MAN = 0;

	public const int GENDER_WOMAN = 1;

	public const int GENDER_TYPE_COMMON = -1;

	public const int GENDER_TYPE_MAN = 0;

	public const int GENDER_TYPE_WOMAN = 1;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public Vector<CharacterData> work_charaDataList;

	public static JobData data_monsterTamerData;

	public static JobData magicJobData;

	public static JobData adventureJobData;

	public int value1_;

	public int value2_;

	private int[] imgInfo_;

	public const int SPPROCTYPE_SPGENDER = 1;

	public const int SPPROCTYPE_NOTDRAW_HAT = 2;

	public const int SPPROCTYPE_MONSTER_TAMER = 4;

	public const int SPPROCTYPE_COSTTYPE_DIAMONDPOINT = 8;

	public const int SPPROCTYPE_NOT_JOBCHANGE = 16;

	public const int SPPROCTYPE_JOB_BOW = 32;

	public const int SPPROCTYPE_JOB_GUN = 64;

	public const int SPPROCTYPE_WEAPON_PUNCH = 128;

	public const int SPPROCTYPE_MAGIC = 256;

	public const int JOBGENDERINFO_NORMAL = 0;

	public const int JOBGENDERINFO_ONLY_MAN = 1;

	public const int JOBGENDERINFO_ONLY_WOMAN = 2;

	public const int JOBGENDERINFO_WHICHONE = 3;

	public JobData()
	{
	}

	public JobData(string src)
	{
	}

	public static void Setting()
	{
	}

	public void Load(string src)
	{
	}

	public int Get_imgId(int gender)
	{
		return 0;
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

	public int[] Get_imgInfo(int headImg, int weaponDataId = -1)
	{
		return null;
	}

	public bool IsSpProc(int spProcType)
	{
		return false;
	}

	public int Get_costType()
	{
		return 0;
	}

	public int Get_cost()
	{
		return 0;
	}

	public int Get_jobGenderInfo()
	{
		return 0;
	}

	public JobSkillData Get_jobSkillData()
	{
		return null;
	}
}
