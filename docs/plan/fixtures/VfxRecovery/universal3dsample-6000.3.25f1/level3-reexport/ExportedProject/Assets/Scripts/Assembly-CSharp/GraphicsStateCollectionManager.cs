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

	private GraphicsStateCollection FindExistingCollection()
	{
		return null;
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnApplicationFocus(bool focus)
	{
	}

	private void OnDestroy()
	{
	}
}
