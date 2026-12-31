using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProcedureUI : MonoBehaviour
{
    [SerializeField] private ProcedureController procedure;
    [SerializeField] private ValveSpinner valve;

    [Header("Top Bar")]
    [SerializeField] private TMP_Text stepText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text mistakeText;

    [Header("Instruction")]
    [SerializeField] private TMP_Text instructionText;
    [SerializeField] private TMP_Text hintText;
    [SerializeField] private TMP_Text warningText;
    [SerializeField] private GameObject valveProgressRoot;
    [SerializeField] private Image valveProgressFill;
    [SerializeField] private TMP_Text valveProgressText;

    [Header("Controls")]
    [SerializeField] private Button startMachineButton;
    [SerializeField] private TMP_Text startMachineLabel;
    [SerializeField] private Button restartButton;

    [Header("Results")]
    [SerializeField] private GameObject resultsPanel;
    [SerializeField] private TMP_Text resultsSummaryText;
    [SerializeField] private TMP_Text resultsScoreText;
    [SerializeField] private TMP_Text resultsResultText;
    [SerializeField] private TMP_Text resultsRuleText;
    [SerializeField] private Button resultsRestartButton;
    [SerializeField] private Color passedColor = new Color(0.45f, 0.83f, 0.55f);
    [SerializeField] private Color failedColor = new Color(0.9f, 0.45f, 0.4f);

    [Header("Feedback")]
    [SerializeField] private float warningDuration = 3f;

    private float warningTimer;

    private void OnEnable()
    {
        if (procedure != null)
        {
            procedure.StateChanged += Refresh;
            procedure.WarningRaised += ShowWarning;
        }

        startMachineButton.onClick.AddListener(OnStartMachineClicked);
        restartButton.onClick.AddListener(OnRestartClicked);
        resultsRestartButton.onClick.AddListener(OnRestartClicked);
    }

    private void OnDisable()
    {
        if (procedure != null)
        {
            procedure.StateChanged -= Refresh;
            procedure.WarningRaised -= ShowWarning;
        }

        startMachineButton.onClick.RemoveListener(OnStartMachineClicked);
        restartButton.onClick.RemoveListener(OnRestartClicked);
        resultsRestartButton.onClick.RemoveListener(OnRestartClicked);
    }

    private void Start()
    {
        Refresh();
    }

    private void Update()
    {
        if (procedure == null)
        {
            return;
        }

        timeText.text = "Time  " + FormatTime(procedure.ElapsedTime);

        UpdateWarning();
        UpdateValveProgress();
    }

    private void OnStartMachineClicked()
    {
        procedure.StartMachine();
    }

    private void OnRestartClicked()
    {
        procedure.Restart();
    }

    private void Refresh()
    {
        if (procedure == null)
        {
            return;
        }

        if (procedure.HasConfigurationError)
        {
            ShowConfigurationError();
            return;
        }

        stepText.text = procedure.IsFinished
            ? "Completed"
            : "Step " + procedure.CurrentStepNumber + " / " + procedure.TotalSteps;
        mistakeText.text = "Mistakes  " + procedure.Mistakes;
        instructionText.text = procedure.IsFinished
            ? "All safety checks complete."
            : procedure.Instruction;
        hintText.text = HintForCurrentStep();

        valveProgressRoot.SetActive(IsValveStep());
        UpdateValveProgress();

        startMachineButton.interactable = procedure.CanStartMachine;
        startMachineLabel.text = procedure.CanStartMachine ? "Start Machine" : "Start Machine (Locked)";

        resultsPanel.SetActive(procedure.IsFinished);

        if (procedure.IsFinished)
        {
            ShowResults();
        }
    }

    private void ShowConfigurationError()
    {
        stepText.text = "Configuration error";
        mistakeText.text = "Mistakes  0";
        instructionText.text = procedure.ConfigurationError;
        hintText.text = "Check the procedure file and reload the scene.";
        warningText.text = string.Empty;
        valveProgressRoot.SetActive(false);
        startMachineButton.interactable = false;
        startMachineLabel.text = "Start Machine (Locked)";
        resultsPanel.SetActive(false);
    }

    private void ShowResults()
    {
        resultsSummaryText.text = "Time  " + FormatTime(procedure.ElapsedTime) + "\nMistakes  " + procedure.Mistakes;
        resultsScoreText.text = "Score  " + procedure.Score + " / 100";
        resultsResultText.text = procedure.IsPassed ? "PASSED" : "FAILED";
        resultsResultText.color = procedure.IsPassed ? passedColor : failedColor;
        resultsRuleText.text = "Every mistake costs " + procedure.ScorePerMistake + " points. Pass mark: " + procedure.PassScore + ".";
    }

    private void ShowWarning(string message)
    {
        if (string.IsNullOrEmpty(message))
        {
            warningText.text = string.Empty;
            warningTimer = 0f;
            return;
        }

        warningText.text = message;
        warningTimer = warningDuration;
    }

    private void UpdateWarning()
    {
        if (warningTimer <= 0f)
        {
            return;
        }

        warningTimer -= Time.deltaTime;
        if (warningTimer <= 0f)
        {
            warningText.text = string.Empty;
        }
    }

    private void UpdateValveProgress()
    {
        if (valve == null || !valveProgressRoot.activeSelf)
        {
            return;
        }

        valveProgressFill.fillAmount = valve.Progress;
        valveProgressText.text = "Valve  " + Mathf.RoundToInt(valve.Progress * 100f) + "%";
    }

    private bool IsValveStep()
    {
        if (valve == null || procedure.IsFinished)
        {
            return false;
        }

        ProcedureStep step = procedure.CurrentStep;
        return step != null && step.action == valve.ActionName;
    }

    private string HintForCurrentStep()
    {
        if (procedure.IsFinished)
        {
            return "Press Restart to run the check again.";
        }

        ProcedureStep step = procedure.CurrentStep;
        if (step == null)
        {
            return string.Empty;
        }

        switch (step.action)
        {
            case "wear_helmet":
                return "Pick up the safety helmet.";
            case "position_workpiece":
                return "Place the workpiece inside the clamp.";
            case "close_guard":
                return "Close the safety guard.";
            case "rotate_valve":
                return RotationHint(step.target);
            default:
                return string.Empty;
        }
    }

    private static string RotationHint(ProcedureTarget target)
    {
        if (target == null)
        {
            return "Hold to turn the valve.";
        }

        return "Hold to turn the valve " + Mathf.RoundToInt(target.degrees) + "° " + target.direction + ".";
    }

    private static string FormatTime(float seconds)
    {
        int totalSeconds = Mathf.FloorToInt(seconds);
        return string.Format("{0:00}:{1:00}", totalSeconds / 60, totalSeconds % 60);
    }
}
