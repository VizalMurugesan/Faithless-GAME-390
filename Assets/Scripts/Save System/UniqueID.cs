using UnityEngine;

//To give game objects unique IDs based of their hierarchy name
public class UniqueID : MonoBehaviour
{
    [SerializeField] private string uniqueID = "";
    [SerializeField] private bool useHierarchyPath = true;
    
    //Generates an ID if none is set in inspector
    private void Awake()
    {
        if (string.IsNullOrEmpty(uniqueID))
        {
            if (useHierarchyPath)
            {
                uniqueID = GetHierarchyPath();
                //Debug.Log($"[UniqueID] Generated deterministic ID for {gameObject.name}: {uniqueID}");
            }
            else
            {
                uniqueID = System.Guid.NewGuid().ToString();
                //Debug.Log($"[UniqueID] Generated random ID for {gameObject.name}: {uniqueID}");
            }
        }
    }
    
    //Get the ID based on their hierarchy name
    private string GetHierarchyPath()
    {
        string path = gameObject.name;
        Transform current = transform.parent;
        
        while (current != null)
        {
            path = current.name + "/" + path;
            current = current.parent;
        }
        
        string sceneName = gameObject.scene.name;
        return sceneName + "::" + path;
    }
    
    public string GetID()
    {
        return uniqueID;
    }
    
    public void SetID(string id)
    {
        uniqueID = id;
    }
    
    [ContextMenu("Generate Random ID")]
    private void GenerateRandomID()
    {
        uniqueID = System.Guid.NewGuid().ToString();
        useHierarchyPath = false;
       // Debug.Log($"[UniqueID] Generated random ID: {uniqueID}");
    }
    
    [ContextMenu("Generate Hierarchy ID")]
    private void GenerateHierarchyID()
    {
        uniqueID = GetHierarchyPath();
        useHierarchyPath = true;
        //Debug.Log($"[UniqueID] Generated hierarchy ID: {uniqueID}");
    }
}

