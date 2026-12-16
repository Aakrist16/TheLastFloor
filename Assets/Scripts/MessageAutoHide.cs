
using UnityEngine;
using System.Collections;

public class MessageAutoHide : MonoBehaviour
{
    public void ShowMessage(float duration)
    {
        gameObject.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(HideAfterTime(duration));
    }

    IEnumerator HideAfterTime(float duration)
    {
        yield return new WaitForSeconds(duration);
        gameObject.SetActive(false);
    }
}
