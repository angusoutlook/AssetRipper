using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.Playables;

[RequireComponent(typeof(PlayableDirector))]
public class TimelineLooper : MonoBehaviour
{
	public float LoopPoint;

	private PlayableDirector m_PlayableDirector;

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
	public TimelineLooper()
	{
	}
}
