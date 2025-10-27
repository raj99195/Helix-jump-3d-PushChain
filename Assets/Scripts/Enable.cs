using UnityEngine;

public class Enable : MonoBehaviour
{
    public GameObject one;
    public GameObject two;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            one.SetActive(true);
            two.SetActive(true);
        }
    }
}
