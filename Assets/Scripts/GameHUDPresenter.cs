using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameHUDPresenter : MonoBehaviour
{
    [SerializeField] private Slider fuelBar;
    [SerializeField] private TMP_Text fuelLabel;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultTitle;

    private void Awake()
    {
        HideResult();
    }

    public void SetFuel(float fuel01)
    {
        float value = Mathf.Clamp01(fuel01);

        fuelBar.value = value;
        fuelLabel.text = $"FUEL {Mathf.RoundToInt(value * 100f)}%";
    }

    public void ShowResult(bool won)
    {
        resultTitle.text = won
            ? "LANDING SUCCESSFUL"
            : "GAME OVER";

        resultTitle.color = won
            ? new Color32(32, 214, 181, 255)
            : new Color32(255, 107, 107, 255);

        resultPanel.SetActive(true);
    }

    public void HideResult()
    {
        resultPanel.SetActive(false);
    }

#if UNITY_EDITOR
    [ContextMenu("Preview/Fuel 50 Percent")]
    private void PreviewHalfFuel()
    {
        SetFuel(0.5f);
    }

    [ContextMenu("Preview/Win")]
    private void PreviewWin()
    {
        ShowResult(true);
    }

    [ContextMenu("Preview/Lose")]
    private void PreviewLose()
    {
        ShowResult(false);
    }

    [ContextMenu("Preview/Playing")]
    private void PreviewPlaying()
    {
        SetFuel(1f);
        HideResult();
    }
#endif
}