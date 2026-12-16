using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.UI;

namespace UnityStandardAssets.Utility
{
	[RequireComponent(typeof(Text))]
	public class FPSCounter : MonoBehaviour
	{
		public int TargetFps;

		private const float fpsMeasurePeriod = 0.5f;

		private int m_FpsAccumulator;

		private float m_FpsNextPeriod;

		private int m_CurrentFps;

		private const string display = "{0} FPS";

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
		public FPSCounter()
		{
		}
	}
}
