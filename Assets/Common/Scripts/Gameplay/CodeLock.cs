using System.Collections.Generic;
using UnityEngine;

// CodeLock is a padlock with number wheels ("Crack the Code"). The player turns each wheel (a CodeWheel) to a number,
// then presses the OPEN button (a CodeLockButton). If every wheel shows the right number, the lid swings open and
// that counts as the task step "open it". If not, the button flashes red, it stays locked, and it counts as a mistake
// (so guessing costs stars - working out the code from the clues is the way to win).
public class CodeLock : MonoBehaviour
{
    const float OpenSeconds = 0.8f;
    const float OpenDegrees = 110f;     // the box's lid swings up and back
    const float FlashSeconds = 0.8f;    // how long the button glows red or green after a try
    static readonly Color ButtonIdle = new Color(0.85f, 0.2f, 0.2f);
    static readonly Color ButtonWrong = new Color(1f, 0.05f, 0.05f);
    static readonly Color ButtonRight = new Color(0.2f, 1f, 0.3f);

    // ---------- Set by the game ----------
    public Transform lid;               // the lid that opens when the code is right (optional)
    public Renderer buttonPaint;        // the OPEN button (it flashes red for wrong, green for right)
    // Set from code only (never saved in the scene), so Unity doesn't try to serialize it
    [System.NonSerialized] public TaskStep openStep; // the task step "open it"
    public System.Action opened;        // something extra to do when it opens (or null)

    readonly List<CodeWheel> wheels = new List<CodeWheel>();
    readonly List<int> code = new List<int>();
    float openStart = -1f, flashEnd = -1f;

    public bool IsOpen { get; private set; }

    // Add the next wheel, and the number it must show
    public void AddWheel(CodeWheel wheel, int rightNumber)
    {
        wheels.Add(wheel);
        code.Add(rightNumber);
    }

    // The OPEN button was pressed: is every wheel right?
    public void TryOpen()
    {
        if (IsOpen) return;
        for (int i = 0; i < wheels.Count; i++)
        {
            if (wheels[i].Number == code[i]) continue;
            Flash(ButtonWrong);
            UIManager.Instance.ShowMessage("Still locked! " + ShownCode() + " is not the code. Check the clues on the note!");
            GameManager.Instance.OnTaskMistake();
            return;
        }

        IsOpen = true;
        Flash(ButtonRight);
        foreach (CodeWheel wheel in wheels) wheel.Freeze();
        openStart = Time.time;
        SparkleBurst.Spawn(transform.position + Vector3.up * 0.2f);
        UIManager.Instance.ShowMessage("CLICK! " + ShownCode() + " is right - it's open!");
        opened?.Invoke();
        GameManager.Instance.OnTaskStepDone(openStep);
    }

    // The numbers the wheels show now, e.g. "1-2-3"
    string ShownCode()
    {
        string text = "";
        foreach (CodeWheel wheel in wheels) text += (text == "" ? "" : "-") + wheel.Number;
        return text;
    }

    // Make the button glow a colour for a moment
    void Flash(Color color)
    {
        if (buttonPaint == null) return;
        buttonPaint.material.color = color;
        buttonPaint.material.EnableKeyword("_EMISSION");
        buttonPaint.material.SetColor("_EmissionColor", color * 0.8f);
        flashEnd = Time.time + FlashSeconds;
    }

    // Every frame: swing the lid open once the code is cracked, and stop a red flash
    void Update()
    {
        if (flashEnd > 0f && Time.time >= flashEnd)
        {
            flashEnd = -1f;
            if (!IsOpen && buttonPaint != null)
            {
                buttonPaint.material.color = ButtonIdle;
                buttonPaint.material.SetColor("_EmissionColor", Color.black);
            }
        }

        if (openStart < 0f || lid == null) return;
        float t = Mathf.Clamp01((Time.time - openStart) / OpenSeconds);
        lid.localRotation = Quaternion.Euler(OpenDegrees * t * t * (3f - 2f * t), 0f, 0f);
        if (t >= 1f) openStart = -1f;
    }
}
