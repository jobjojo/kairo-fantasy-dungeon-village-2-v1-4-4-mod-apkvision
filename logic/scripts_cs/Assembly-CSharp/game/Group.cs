using java.io;
using java.util;
using main;

namespace game;

public class Group
{
	private static AppData apdat_;

	private static UserData udat_;

	public int[] paramI_;

	public Vector<Character2> memberList_;

	public const int PARAMI_OBJID = 0;

	public const int PARAMI_GAMEFLAG = 1;

	public const int PARAMI_MAX = 2;

	public Vector<int[]> deserializeFinal_memberIdList_;

	private static Vector<Character2> work_charaList;

	public static string TEST_MERGE_GROUP_LOG;

	private static Vector<Vector<Character2>> takeApartHumanList;

	private static Vector<Character2> takeApartMonsterList;

	private static Vector<Group> takeApartGroupList;

	public static string TEST_TAKEAPART_GROUP_HUMAN_LOG;

	public static void Setting()
	{
	}

	public void Init()
	{
	}

	public void Init_param()
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream var_is)
	{
	}

	public void Deserialize_final()
	{
	}

	public void Update()
	{
	}

	public void Set_objId(int objId)
	{
	}

	public int Get_objId()
	{
		return 0;
	}

	public static int Get_groupObjId()
	{
		return 0;
	}

	public static Group Get_group_fromObjId(int objId)
	{
		return null;
	}

	public Character2 Get_leader()
	{
		return null;
	}

	public bool Is_leader(Character2 chara)
	{
		return false;
	}

	public void Add_member(Character2 chara)
	{
	}

	public void Remove_member(Character2 chara)
	{
	}

	public Character2 Get_frontMember(Character2 chara)
	{
		return null;
	}

	public static Group Create_group(Character2 chara)
	{
		return null;
	}

	public static void Remove_group(Group group)
	{
	}

	public static void Merge_group(Group group1, Group group2)
	{
	}

	public void Leave_group(Character2 chara)
	{
	}

	public static Vector<Group> TakeApart_group_human(Group group)
	{
		return null;
	}

	public int Get_humanNum()
	{
		return 0;
	}

	public void Proc_checkDeleteGroup(bool isLoad = false)
	{
	}

	public static void Proc_checkDeleteGroupAll(bool isLoad = false)
	{
	}
}
