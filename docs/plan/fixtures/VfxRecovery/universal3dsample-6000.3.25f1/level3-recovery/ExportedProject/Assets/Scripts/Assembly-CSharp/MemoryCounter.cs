using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class MemoryCounter : MonoBehaviour
{
	private Text m_GuiText;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Start()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Update()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public MemoryCounter()
	{
	}
}
