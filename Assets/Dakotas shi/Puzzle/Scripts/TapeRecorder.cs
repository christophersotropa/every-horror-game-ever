using UnityEngine;

// press E on it to play the tape (SawGameMaster shows the subtitles and starts the timer)
public class TapeRecorder : MonoBehaviour
{
    public string prompt = "Press play";

    private bool played = false;
    private SawGameMaster gameMaster;

    void Start()
    {
        gameMaster = FindAnyObjectByType<SawGameMaster>();
    }

    public bool HasPlayed()
    {
        return played;
    }

    public void Use()
    {
        played = true;
        gameMaster.PlayTape();
    }
}
