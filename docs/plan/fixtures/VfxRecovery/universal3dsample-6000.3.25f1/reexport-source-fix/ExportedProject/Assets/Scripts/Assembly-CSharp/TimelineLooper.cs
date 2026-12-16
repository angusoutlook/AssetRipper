using UnityEngine;
using UnityEngine.Playables;

[RequireComponent(typeof(PlayableDirector))]
public class TimelineLooper : MonoBehaviour
{
	public float LoopPoint;

	private PlayableDirector m_PlayableDirector;

	private void Start()
	{
	}

	private void Update()
	{
	}
}
