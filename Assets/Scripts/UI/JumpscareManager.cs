using UnityEngine;
using UnityEngine.UI;
using System.Collections;

//Manages jumpscare effects used for the screaming doll
public class JumpscareManager : MonoBehaviour
{
    private static JumpscareManager instance;
    public static JumpscareManager Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject("JumpscareManager");
                instance = go.AddComponent<JumpscareManager>();
            }
            return instance;
        }
    }
    
    [Header("Jumpscare Settings")]
    [SerializeField] private Sprite jumpscareSprite;
    [SerializeField] private float fadeDuration = 2f;
    [SerializeField] private float displayScale = 1.5f;
    
    private Canvas jumpscareCanvas;
    private GameObject jumpscareObject;
    private Image jumpscareImage;
    private bool isShowingJumpscare = false;
    
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        instance = this;
        DontDestroyOnLoad(gameObject);
        
        SetupJumpscareUI();
    }
    
    private void SetupJumpscareUI()
    {
        GameObject canvasObj = new GameObject("JumpscareCanvas");
        canvasObj.transform.SetParent(transform);
        jumpscareCanvas = canvasObj.AddComponent<Canvas>();
        jumpscareCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        jumpscareCanvas.sortingOrder = 9999;
        
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        
        canvasObj.AddComponent<GraphicRaycaster>();
        
        jumpscareObject = new GameObject("JumpscareImage");
        jumpscareObject.transform.SetParent(canvasObj.transform, false);
        
        jumpscareImage = jumpscareObject.AddComponent<Image>();
        jumpscareImage.raycastTarget = false;
        
        RectTransform rectTransform = jumpscareObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = Vector2.zero;
        rectTransform.sizeDelta = new Vector2(800, 800);
        rectTransform.localScale = Vector3.one * displayScale;
        
        jumpscareObject.SetActive(false);
    }
    
    public void ShowJumpscare()
    {
        ShowJumpscare(jumpscareSprite);
    }
    
    public void ShowJumpscare(Sprite customSprite)
    {
        if (isShowingJumpscare) return;
        if (customSprite == null)
        {
            Debug.LogWarning("JumpscareManager: No sprite provided!");
            return;
        }
        
        StartCoroutine(JumpscareCoroutine(customSprite));
    }
    
    private IEnumerator JumpscareCoroutine(Sprite sprite)
    {
        isShowingJumpscare = true;
        
        jumpscareImage.sprite = sprite;
        jumpscareImage.color = Color.white;
        jumpscareObject.SetActive(true);
        
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = 1f - (elapsed / fadeDuration);
            jumpscareImage.color = new Color(1f, 1f, 1f, alpha);
            yield return null;
        }
        
        jumpscareObject.SetActive(false);
        isShowingJumpscare = false;
    }
    
    public void SetDefaultSprite(Sprite sprite)
    {
        jumpscareSprite = sprite;
    }
    
    public void SetFadeDuration(float duration)
    {
        fadeDuration = duration;
    }
    
    public void SetDisplayScale(float scale)
    {
        displayScale = scale;
        if (jumpscareObject != null)
        {
            jumpscareObject.GetComponent<RectTransform>().localScale = Vector3.one * displayScale;
        }
    }
}





