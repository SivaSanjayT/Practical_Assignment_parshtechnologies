using System;
using System.Collections.Generic;
using UnityEngine;

public class ProcedureController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TextAsset procedureFile;
    [SerializeField] private HelmetInteraction helmet;
    [SerializeField] private WorkpieceInteraction workpiece;
    [SerializeField] private GuardInteraction guard;
    [SerializeField] private ValveSpinner valve;
    [SerializeField] private PlayerInputController pointerInput;

    [Header("Scoring")]
    [SerializeField] private int scorePerMistake = 10;
    [SerializeField] private int passScore = 70;

    private readonly List<ProcedureStep> steps = new List<ProcedureStep>();
    private readonly HashSet<string> completedActions = new HashSet<string>();

    private int currentIndex;
    private int mistakes;
    private float elapsedTime;
    private bool isFinished;
    private string configurationError;

    public event Action StateChanged;
    public event Action StepCompleted;
    public event Action<string> WarningRaised;

    public bool HasConfigurationError
    {
        get { return !string.IsNullOrEmpty(configurationError); }
    }

    public string ConfigurationError
    {
        get { return configurationError; }
    }

    public int TotalSteps
    {
        get { return steps.Count; }
    }

    public int CurrentStepNumber
    {
        get { return Mathf.Clamp(currentIndex + 1, 1, Mathf.Max(1, steps.Count)); }
    }

    public ProcedureStep CurrentStep
    {
        get { return currentIndex >= 0 && currentIndex < steps.Count ? steps[currentIndex] : null; }
    }

    public string Instruction
    {
        get { return CurrentStep != null ? CurrentStep.description : string.Empty; }
    }

    public float ElapsedTime
    {
        get { return elapsedTime; }
    }

    public int Mistakes
    {
        get { return mistakes; }
    }

    public int Score
    {
        get { return Mathf.Max(0, 100 - mistakes * scorePerMistake); }
    }

    public int ScorePerMistake
    {
        get { return scorePerMistake; }
    }

    public int PassScore
    {
        get { return passScore; }
    }

    public bool IsFinished
    {
        get { return isFinished; }
    }

    public bool IsPassed
    {
        get { return isFinished && Score >= passScore; }
    }

    public bool AllStepsCompleted
    {
        get { return steps.Count > 0 && currentIndex >= steps.Count; }
    }

    public bool CanStartMachine
    {
        get { return !HasConfigurationError && !isFinished && AllStepsCompleted; }
    }

    private void Start()
    {
        LoadProcedure();
        ResetState();
    }

    private void Update()
    {
        if (isFinished || HasConfigurationError)
        {
            return;
        }

        elapsedTime += Time.deltaTime;
    }

    public bool RequestAction(string action)
    {
        if (HasConfigurationError || isFinished)
        {
            return false;
        }

        ProcedureStep step = CurrentStep;
        if (step == null)
        {
            return false;
        }

        if (completedActions.Contains(action))
        {
            ReportMistake("This step is already completed.");
            return false;
        }

        if (step.action != action)
        {
            ReportMistake("Complete the current step first.");
            return false;
        }

        return true;
    }

    public void CompleteStep(string action)
    {
        ProcedureStep step = CurrentStep;
        if (step == null || step.action != action)
        {
            return;
        }

        completedActions.Add(action);
        currentIndex++;
        StepCompleted?.Invoke();
        StateChanged?.Invoke();
    }

    public void ShowWarning(string message)
    {
        if (isFinished || HasConfigurationError)
        {
            return;
        }

        WarningRaised?.Invoke(message);
    }

    public void StartMachine()
    {
        if (HasConfigurationError || isFinished)
        {
            return;
        }

        if (!AllStepsCompleted)
        {
            ReportMistake("Complete all safety checks before starting.");
            return;
        }

        isFinished = true;
        StateChanged?.Invoke();
    }

    public void Restart()
    {
        if (pointerInput != null)
        {
            pointerInput.CancelInteraction();
        }

        ResetState();
    }

    private void ResetState()
    {
        mistakes = 0;
        elapsedTime = 0f;
        currentIndex = 0;
        isFinished = false;
        completedActions.Clear();

        if (helmet != null)
        {
            helmet.ResetState();
        }

        if (workpiece != null)
        {
            workpiece.ResetState();
        }

        if (guard != null)
        {
            guard.ResetState();
        }

        if (valve != null)
        {
            valve.ResetRotation();
        }

        StateChanged?.Invoke();
        WarningRaised?.Invoke(string.Empty);
    }

    private void ReportMistake(string message)
    {
        mistakes++;
        WarningRaised?.Invoke(message);
        StateChanged?.Invoke();
    }

    private void LoadProcedure()
    {
        steps.Clear();
        configurationError = null;

        if (helmet == null || workpiece == null || guard == null || valve == null)
        {
            configurationError = "The procedure controller is missing an interaction reference.";
            Debug.LogWarning("[Trainer] " + configurationError);
            return;
        }

        ProcedureDefinition definition;
        string error;
        if (!ProcedureLoader.TryLoad(procedureFile, SupportedActions(), out definition, out error))
        {
            configurationError = error;
            Debug.LogWarning("[Trainer] " + error);
            return;
        }

        foreach (ProcedureStep step in definition.steps)
        {
            if (step.required)
            {
                steps.Add(step);
            }
        }

        if (steps.Count == 0)
        {
            configurationError = "The procedure file does not contain any required steps.";
            Debug.LogWarning("[Trainer] " + configurationError);
            return;
        }

        ApplyValveTarget();
    }

    private List<string> SupportedActions()
    {
        List<string> actions = new List<string>();

        if (helmet != null)
        {
            actions.Add(helmet.ActionName);
        }

        if (workpiece != null)
        {
            actions.Add(workpiece.ActionName);
        }

        if (guard != null)
        {
            actions.Add(guard.ActionName);
        }

        if (valve != null)
        {
            actions.Add(valve.ActionName);
        }

        return actions;
    }

    private void ApplyValveTarget()
    {
        ProcedureStep valveStep = steps.Find(step => step.action == valve.ActionName);
        if (valveStep == null)
        {
            return;
        }

        Vector3 axis;
        if (valveStep.target == null || !valveStep.target.TryGetAxis(out axis))
        {
            configurationError = "The valve step needs a valid rotation target.";
            Debug.LogWarning("[Trainer] " + configurationError);
            return;
        }

        valve.Configure(axis, valveStep.target.IsClockwise, valveStep.target.degrees);
    }
}
