using java.io;

namespace data;

public class BaseData
{
	public int id_;

	public int flag_;

	public int state_;

	public int stateCnt_;

	public bool new_;

	public bool Check(int bit)
	{
		return false;
	}

	public virtual void Serialize(OutputStream os)
	{
	}

	public virtual void Deserialize(InputStream var_is)
	{
	}
}
