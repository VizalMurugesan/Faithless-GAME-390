using UnityEngine;

public class Cage : MonoBehaviour
{
    public GameObject[] cageDoors;

    public void OpenCage()
    {
        foreach (GameObject door in cageDoors)
        {
            door.SetActive(false);
        }
    }

    public void CloseCage()
    {
        foreach (GameObject door in cageDoors)
        {
            door.SetActive(true);
        }
    }
}
