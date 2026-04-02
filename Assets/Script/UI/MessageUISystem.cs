using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MessageUISystem : MonoBehaviour
{
    public static MessageUISystem Instance;

    [SerializeField] private Transform content;
    [SerializeField] private GameObject messagePrefab;
    [SerializeField] private float lifeTime = 1.5f;
    [SerializeField] private float fadeTime = 1f;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void ShowMessage(string messge)
    {
        GameObject gameObject = Instantiate(messagePrefab, content);
        gameObject.transform.localRotation = Quaternion.Euler(0, 0, 180);
        Text text = gameObject.GetComponentInChildren<Text>();
        text.text = messge;
        StartCoroutine(FadeAndDestroy(gameObject));
    }
    private IEnumerator FadeAndDestroy(GameObject obj)
    {
        CanvasGroup canvasGroup = obj.GetComponent<CanvasGroup>();

        yield return new WaitForSeconds(lifeTime);

        float time = 0f;

        while (time < fadeTime)
        {
            time += Time.deltaTime;
            canvasGroup.alpha = 1f - (time / fadeTime);
            yield return null;
        }

        Destroy(obj);
    }
}
