using Cpp2ILInjected.CallAnalysis;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

public class GraphicsStateCollectionManager : MonoBehaviour
{
	public enum Mode
	{
		Tracing = 0,
		WarmUp = 1
	}

	public Mode mode;

	public static GraphicsStateCollectionManager Instance;

	public GraphicsStateCollection[] collections;

	private const string k_CollectionFolderPath = "SharedAssets/GraphicsStateCollections/";

	private string m_OutputCollectionName;

	private GraphicsStateCollection m_GraphicsStateCollection;

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private GraphicsStateCollection FindExistingCollection()
	{
		return null;
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Awake()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void Start()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnApplicationFocus(bool focus)
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	private void OnDestroy()
	{
	}

	[CallAnalysisNotSupported]
	[CallerCount(Count = 0)]
	public GraphicsStateCollectionManager()
	{
	}
}
