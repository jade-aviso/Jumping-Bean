using UnityEngine;
using TMPro;

public class ClickScreen : MonoBehaviour
{

    public TMP_Text textObject;
    public void ClickAway()
    {
        if (Input.GetMouseButtonDown(0))
        {
            textObject.gameObject.SetActive(false);
        }
    }
}
