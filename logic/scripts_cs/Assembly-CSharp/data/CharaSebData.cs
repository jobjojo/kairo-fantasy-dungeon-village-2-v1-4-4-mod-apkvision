using game;
using main;

namespace data;

public class CharaSebData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string name_;

	public int charaSebSetDataId_;

	public int direct_;

	public int[] sebId_;

	public int[][][] offset_;

	public int[] weapon_seb_;

	public int[] weapon_sebF_;

	public int[] weapon_degree_;

	public int[] weapon_inversion_;

	public int[] weaponEffect_act_;

	public int[] weaponEffect_type_;

	public int[] weaponEffect_sebF_;

	public int[][] weaponEffect_offset_;

	public int[] floatRing_type0_drawOreder_;

	public int[][] floatRing_type0_offset_;

	public int[] floatRing_type1_drawOreder_;

	public int[][] floatRing_type1_offset_;

	public int[] floatRing_type2_drawOreder_;

	public int[][] floatRing_type2_offset_;

	public int[] floatRing_type3_drawOreder_;

	public int[][] floatRing_type3_offset_;

	public int[] floatRing_type4_drawOreder_;

	public int[][] floatRing_type4_offset_;

	public int[] food_drawOrder_;

	public int[][] food_offset_;

	public int[] ballHaveInfo_;

	public const int PARTS_SEBID_BODY = 0;

	public const int PARTS_SEBID_HAND = 1;

	public const int PARTS_SEBID_HAT = 2;

	public const int PARTS_SEBID_HEAD = 3;

	public const int PARTS_SEBID_WEAPON = 4;

	public const int PARTS_SEBID_WEAPONEFFECT = 5;

	public static string[] PARTS_NAME;

	public CharaSebData()
	{
	}

	public CharaSebData(string src)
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
}
