
using UnityEngine;
using TMPro;

public class RopeUI : MonoBehaviour
{
    public Magnet magnet;
    public Rope rope;

    [Header("Force UI")]
    public TMP_Text maxForceText;
    public TMP_Text currentForceText;
    public TMP_Text magnetStatusText;

    [Header("Box Counter")]
    public TMP_Text boxCounterText;
    public GameOverManager gameOverManager;

    void Update()
    {
        maxForceText.text =
            "Max tillåten kraft: " +
            rope.breakForce.ToString("F1") + " N";

        currentForceText.text =
            "Aktuell maxkraft: " +
            rope.currentMaxForce.ToString("F1") + " N";

        magnetStatusText.text =
            "Magnet: " +
            (magnet.magnetActive ? "AKTIV" : "AV");

        boxCounterText.text =
            gameOverManager.BoxesOnPlatform +
            "/" + gameOverManager.boxesToWin +
            " lådor på mål";
    }
}
