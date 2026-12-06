using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CraftingMiniGame : MonoBehaviour
{
    [Header("Screen Objects")]
    public RectTransform playerBar;    //the bar the player controls
    public RectTransform targetMarker; //the moving target
    public TMP_Text infoText;
    public TMP_Text resultText;
    public GameObject continueButton;

    [Header("Settings")]
    public float duration = 10f;        //how long the mini game lasts 
    public float playerBarSize = 0.25f; //height of the player bar (0 to 1 of the track)
    public float targetSize = 0.06f;    //height of the target
    public float riseSpeed = 0.6f;      //how fast the bar rises while holding space
    public float fallSpeed = 0.5f;      //how fast the bar falls when not holding space
    public float targetSpeed = 0.35f;   //how fast the target moves

    private float playerPos = 0.5f;
    private float targetPos = 0.5f;
    private float targetDestination = 0.5f;

    private float timeLeft;
    private float timeInside;

    private bool started = false;
    private bool finished = false;

    void Start()
    {
        timeLeft = duration;

        resultText.text = "";
        continueButton.SetActive(false);

        infoText.text = "Press SPACE to start!\nHold SPACE to raise the bar, let go to lower it.\nKeep the target inside your bar.";

        UpdateVisuals();
    }

    void Update()
    {
        if (finished) return;

        //Wait for the first space press to start
        if (!started)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                started = true;
            }

            return;
        }

        float dt = Time.deltaTime;

        //Don't count more time than is left
        if (dt > timeLeft)
        {
            dt = timeLeft;
        }

        MovePlayerBar(dt);
        MoveTarget(dt);

        //Count the time the target is inside the bar
        if (Mathf.Abs(targetPos - playerPos) <= playerBarSize / 2f)
        {
            timeInside += dt;
        }

        timeLeft -= dt;

        UpdateVisuals();

        //Show the live time and accuracy
        float elapsed = duration - timeLeft;
        float accuracy = elapsed > 0f ? timeInside / elapsed : 0f;

        infoText.text = "Time: " + timeLeft.ToString("0.0") + "\nAccuracy: " + Mathf.RoundToInt(accuracy * 100f) + "%";

        if (timeLeft <= 0f)
        {
            Finish();
        }
    }

    void MovePlayerBar(float dt)
    {
        if (Input.GetKey(KeyCode.Space))
        {
            playerPos += riseSpeed * dt;
        }
        else
        {
            playerPos -= fallSpeed * dt;
        }

        //Keep the bar inside the track
        playerPos = Mathf.Clamp(playerPos, playerBarSize / 2f, 1f - playerBarSize / 2f);
    }

    void MoveTarget(float dt)
    {
        targetPos = Mathf.MoveTowards(targetPos, targetDestination, targetSpeed * dt);

        //Reached the spot, so pick a new random one
        if (Mathf.Approximately(targetPos, targetDestination))
        {
            targetDestination = Random.Range(targetSize / 2f, 1f - targetSize / 2f);
        }
    }

    //Moves the two bars on screen. Positions are percentages of the track, so it looks the same at any screen size.
    void UpdateVisuals()
    {
        SetBar(playerBar, playerPos, playerBarSize, 0f);
        SetBar(targetMarker, targetPos, targetSize, 20f);
    }

    void SetBar(RectTransform bar, float center, float size, float sideInset)
    {
        bar.anchorMin = new Vector2(0f, center - size / 2f);
        bar.anchorMax = new Vector2(1f, center + size / 2f);
        bar.offsetMin = new Vector2(sideInset, 0f);
        bar.offsetMax = new Vector2(-sideInset, 0f);
    }

    void Finish()
    {
        finished = true;

        float accuracy = timeInside / duration;
        int percent = Mathf.RoundToInt(accuracy * 100f);

        string itemName = CraftingSession.itemName;

        // Lets you test the mini game scene on its own
        if (itemName == "")
        {
            itemName = "Test Item";
        }

        PlayerData playerData = PlayerData.GetOrCreate();

        if (accuracy >= ItemQuality.GoodAccuracy)
        {
            playerData.UpdateResource(itemName + ItemQuality.GoodTag, CraftingSession.amount);

            resultText.text = "Accuracy: " + percent + "%\nGood quality " + itemName + "!\nSells for " + ItemQuality.GoodPrice + " coins.";
        }
        else
        {
            playerData.UpdateResource(itemName + ItemQuality.PoorTag, CraftingSession.amount);

            resultText.text = "Accuracy: " + percent + "%\nPoor quality " + itemName + ".\nSells for " + ItemQuality.PoorPrice + " coins.";
        }

        //Reset so the next craft starts fresh
        CraftingSession.itemName = "";
        CraftingSession.amount = 1;

        infoText.text = "";
        continueButton.SetActive(true);
    }

    //Hooked up to the finish
    public void ReturnToCrafting()
    {
        SceneManager.LoadScene("craftingScene");
    }
}