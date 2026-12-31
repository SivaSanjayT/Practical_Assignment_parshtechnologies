using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ProcedureTarget
{
    public string rotationAxis;
    public string direction;
    public float degrees;

    public bool IsClockwise
    {
        get { return direction == "clockwise"; }
    }

    public bool IsEmpty
    {
        get { return string.IsNullOrEmpty(rotationAxis) && string.IsNullOrEmpty(direction) && degrees <= 0f; }
    }

    public bool TryGetAxis(out Vector3 axis)
    {
        switch (rotationAxis)
        {
            case "localX":
                axis = Vector3.right;
                return true;
            case "localY":
                axis = Vector3.up;
                return true;
            case "localZ":
                axis = Vector3.forward;
                return true;
            default:
                axis = Vector3.up;
                return false;
        }
    }
}

[Serializable]
public class ProcedureStep
{
    public string id;
    public string action;
    public string description;
    public bool required = true;
    public ProcedureTarget target;
}

[Serializable]
public class ProcedureDefinition
{
    public int version;
    public string procedureName;
    public ProcedureStep[] steps;
}

public static class ProcedureLoader
{
    public static bool TryLoad(TextAsset file, IEnumerable<string> supportedActions, out ProcedureDefinition definition, out string error)
    {
        definition = null;

        if (file == null)
        {
            error = "No procedure file is assigned to the trainer.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(file.text))
        {
            error = "The procedure file is empty.";
            return false;
        }

        try
        {
            definition = JsonUtility.FromJson<ProcedureDefinition>(file.text);
        }
        catch (Exception)
        {
            error = "The procedure file does not contain valid JSON.";
            return false;
        }

        if (definition == null || definition.steps == null || definition.steps.Length == 0)
        {
            error = "The procedure file does not contain any steps.";
            return false;
        }

        return ValidateSteps(definition, supportedActions, out error);
    }

    private static bool ValidateSteps(ProcedureDefinition definition, IEnumerable<string> supportedActions, out string error)
    {
        List<string> actions = supportedActions != null ? new List<string>(supportedActions) : new List<string>();

        for (int i = 0; i < definition.steps.Length; i++)
        {
            ProcedureStep step = definition.steps[i];
            string label = "Step " + (i + 1);

            if (step == null)
            {
                error = label + " is missing.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(step.action))
            {
                error = label + " has no action.";
                return false;
            }

            if (actions.Count > 0 && !actions.Contains(step.action))
            {
                error = label + " uses an unsupported action: " + step.action;
                return false;
            }

            if (string.IsNullOrWhiteSpace(step.description))
            {
                step.description = step.action;
            }

            // JsonUtility always creates nested objects, so a step without a target arrives as an empty instance.
            if (step.target != null && step.target.IsEmpty)
            {
                step.target = null;
            }

            if (step.target != null && !ValidateTarget(step.target, label, out error))
            {
                return false;
            }
        }

        error = null;
        return true;
    }

    private static bool ValidateTarget(ProcedureTarget target, string label, out string error)
    {
        Vector3 axis;
        if (!target.TryGetAxis(out axis))
        {
            error = label + " has an unsupported rotation axis: " + target.rotationAxis;
            return false;
        }

        if (target.direction != "clockwise" && target.direction != "counterclockwise")
        {
            error = label + " has an unsupported rotation direction: " + target.direction;
            return false;
        }

        if (target.degrees <= 0f)
        {
            error = label + " must rotate by a positive number of degrees.";
            return false;
        }

        error = null;
        return true;
    }
}
