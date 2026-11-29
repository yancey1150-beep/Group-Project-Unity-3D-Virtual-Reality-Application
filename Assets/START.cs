using UnityEngine;

public class StartGameUI : MonoBehaviour
{
    public GameObject titleScreenGroup;

    void Start()
    {
        if (titleScreenGroup != null)
            titleScreenGroup.SetActive(true);
    }

    public void OnPlayButtonClicked()
    {
        if (titleScreenGroup != null)
            titleScreenGroup.SetActive(false);
    }
}