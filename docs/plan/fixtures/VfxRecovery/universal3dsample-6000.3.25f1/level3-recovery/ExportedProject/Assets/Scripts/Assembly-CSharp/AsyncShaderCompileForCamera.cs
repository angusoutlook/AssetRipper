using Cpp2ILInjected.CallAnalysis;
using UnityEngine;

public class AsyncShaderCompileForCamera : MonoBehaviour
{
	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public AsyncShaderCompileForCamera()
	{
	}
}
