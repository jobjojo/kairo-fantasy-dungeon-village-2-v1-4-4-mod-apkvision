using System.Collections.Generic;

namespace ext.util;

public class ArrayPool<T>
{
	private readonly Dictionary<int, Stack<T[]>> pools_;
}
