using UnityEngine;
using System.Collections.Generic;
using System.Text.RegularExpressions;

/// <summary>
/// GLDL 内靛甫 颇教窍咯 力距炼扒 积己
/// </summary>
public class GLDLParser : MonoBehaviour
{
    private GLDLValidator validator;

    void Awake()
    {
        validator = GetComponent<GLDLValidator>();
    }

    public List<GLDLConstraint> ParseGLDL(string gldlCode)
    {
        List<GLDLConstraint> constraints = new List<GLDLConstraint>();

        if (string.IsNullOrEmpty(gldlCode))
        {
            Debug.LogError("[Parser] GLDL code is empty!");
            return constraints;
        }

        string[] lines = gldlCode.Split(new[] { "\n", "\r\n" }, System.StringSplitOptions.RemoveEmptyEntries);
        Debug.Log($"[Parser]Parsed {lines.Length} lines");

        foreach (string line in lines)
        {
            string trimmedLine = line.Trim();

            // 林籍 棺 后 临 力芭
            if (string.IsNullOrEmpty(trimmedLine) || trimmedLine.StartsWith("#"))
                continue;

            GLDLConstraint constraint = ParseLine(trimmedLine);
            if (constraint != null)
            {
                constraints.Add(constraint);
            }
        }

        Debug.Log($"[Parser] Parsed {constraints.Count} constraints from GLDL code");

        return constraints;
    }

    private GLDLConstraint ParseLine(string line)
    {
        // NewFacility 颇教
        if (line.Contains("NewFacility"))
            return ParseNewFacility(line);

        // PredefinedFacility 颇教
        if (line.Contains("PredefinedFacility"))
            return ParsePredefinedFacility(line);

        // Near 力距 颇教
        if (line.StartsWith("Near"))
            return ParseNearConstraint(line);

        // Far 力距 颇教
        if (line.StartsWith("Far"))
            return ParseFarConstraint(line);

        // PlaceByWall 力距 颇教
        if (line.StartsWith("PlaceByWall"))
            return ParsePlaceByWallConstraint(line);

        // CanSee 力距 颇教
        if (line.StartsWith("CanSee"))
            return ParseCanSeeConstraint(line);

        // Alignment 力距 颇教
        if (line.StartsWith("Alignment"))
            return ParseAlignmentConstraint(line);

        // Focus 力距 颇教
        if (line.StartsWith("Focus"))
            return ParseFocusConstraint(line);

        // PlaceAroundPosition 力距 颇教
        if (line.StartsWith("PlaceAroundPosition"))
            return ParsePlaceAroundPositionConstraint(line);

        // PlaceInRange 力距 颇教
        if (line.StartsWith("PlaceInRange"))
            return ParsePlaceInRangeConstraint(line);

        return null;
    }

    private GLDLConstraint ParseNewFacility(string line)
    {
        // 抗: zombie = NewFacility(N=3, T=['enemy'], dimensions=(1,1,2))
        Match match = Regex.Match(line, @"(\w+)\s*=\s*NewFacility\(N=(\d+),\s*T=\[(.*?)\],\s*dimensions=\(([\d.,]+)\)\)");

        if (match.Success)
        {
            string facilityName = match.Groups[1].Value;
            int count = int.Parse(match.Groups[2].Value);
            string tagsStr = match.Groups[3].Value;
            string dimsStr = match.Groups[4].Value;

            // 怕弊 颇教
            List<string> tags = new List<string>();
            foreach (var tag in tagsStr.Split(','))
            {
                string cleanTag = tag.Replace("'", "").Replace("\"", "").Trim();
                if (!string.IsNullOrEmpty(cleanTag))
                    tags.Add(cleanTag);
            }

            // 瞒盔 颇教
            string[] dims = dimsStr.Split(',');
            Vector3 dimensions = new Vector3(
                float.Parse(dims[0].Trim()),
                float.Parse(dims[1].Trim()),
                float.Parse(dims[2].Trim())
            );

            return new GLDLConstraint
            {
                type = ConstraintType.Definition,
                facilityType = facilityName,
                facilityCount = count,
                tags = tags,
                dimensions = dimensions
            };
        }

        return null;
    }

    private GLDLConstraint ParsePredefinedFacility(string line)
    {
        // 抗: exit = PredefinedFacility(position=(25,0,0), rotation=(0,0,0))
        Match match = Regex.Match(line, @"(\w+)\s*=\s*PredefinedFacility\(position=\(([\d.,\-]+)\),\s*rotation=\(([\d.,\-]+)\)\)");

        if (match.Success)
        {
            string facilityName = match.Groups[1].Value;
            string posStr = match.Groups[2].Value;
            string rotStr = match.Groups[3].Value;

            string[] pos = posStr.Split(',');
            Vector3 position = new Vector3(
                float.Parse(pos[0].Trim()),
                float.Parse(pos[1].Trim()),
                float.Parse(pos[2].Trim())
            );

            string[] rot = rotStr.Split(',');
            Vector3 rotation = new Vector3(
                float.Parse(rot[0].Trim()),
                float.Parse(rot[1].Trim()),
                float.Parse(rot[2].Trim())
            );

            return new GLDLConstraint
            {
                type = ConstraintType.Definition,
                facilityType = facilityName,
                facilityCount = 1,
                isPredefined = true,
                predefinedPosition = position,
                predefinedRotation = rotation
            };
        }

        return null;
    }

    private GLDLConstraint ParseNearConstraint(string line)
    {
        Match match = Regex.Match(line, @"Near\((\w+),\s*(\w+),?\s*([\d.]+)?\)");

        if (match.Success)
        {
            return new GLDLConstraint
            {
                type = ConstraintType.Near,
                facility1 = match.Groups[1].Value,
                facility2 = match.Groups[2].Value,
                distance = match.Groups[3].Success ? float.Parse(match.Groups[3].Value) : 5f
            };
        }

        return null;
    }

    private GLDLConstraint ParseFarConstraint(string line)
    {
        Match match = Regex.Match(line, @"Far\((\w+),\s*(\w+),?\s*([\d.]+)?\)");

        if (match.Success)
        {
            return new GLDLConstraint
            {
                type = ConstraintType.Far,
                facility1 = match.Groups[1].Value,
                facility2 = match.Groups[2].Value,
                distance = match.Groups[3].Success ? float.Parse(match.Groups[3].Value) : 10f
            };
        }

        return null;
    }

    private GLDLConstraint ParseCanSeeConstraint(string line)
    {
        Match match = Regex.Match(line, @"CanSee\((\w+),\s*(\w+)\)");

        if (match.Success)
        {
            return new GLDLConstraint
            {
                type = ConstraintType.CanSee,
                facility1 = match.Groups[1].Value,
                facility2 = match.Groups[2].Value
            };
        }

        return null;
    }

    private GLDLConstraint ParseAlignmentConstraint(string line)
    {
        Match match = Regex.Match(line, @"Alignment\((\w+),\s*(\w+),\s*axis='(\w)'\)");

        if (match.Success)
        {
            return new GLDLConstraint
            {
                type = ConstraintType.Alignment,
                facility1 = match.Groups[1].Value,
                facility2 = match.Groups[2].Value,
                axis = match.Groups[3].Value
            };
        }

        return null;
    }

    private GLDLConstraint ParseFocusConstraint(string line)
    {
        Match match = Regex.Match(line, @"Focus\((\w+),\s*(\w+)\)");

        if (match.Success)
        {
            return new GLDLConstraint
            {
                type = ConstraintType.Focus,
                facility1 = match.Groups[1].Value,
                facility2 = match.Groups[2].Value
            };
        }

        return null;
    }

    private GLDLConstraint ParsePlaceByWallConstraint(string line)
    {
        Match match = Regex.Match(line, @"PlaceByWall\((\w+)\)");

        if (match.Success)
        {
            return new GLDLConstraint
            {
                type = ConstraintType.PlaceByWall,
                facility1 = match.Groups[1].Value
            };
        }

        return null;
    }

    private GLDLConstraint ParsePlaceAroundPositionConstraint(string line)
    {
        Match match = Regex.Match(line, @"PlaceAroundPosition\((\w+),\s*position=\(([\d.,\-]+)\),\s*radius=([\d.]+)\)");

        if (match.Success)
        {
            string[] pos = match.Groups[2].Value.Split(',');
            Vector3 position = new Vector3(
                float.Parse(pos[0].Trim()),
                float.Parse(pos[1].Trim()),
                float.Parse(pos[2].Trim())
            );

            return new GLDLConstraint
            {
                type = ConstraintType.PlaceAroundPosition,
                facility1 = match.Groups[1].Value,
                targetPosition = position,
                radius = float.Parse(match.Groups[3].Value)
            };
        }

        return null;
    }

    private GLDLConstraint ParsePlaceInRangeConstraint(string line)
    {
        Match match = Regex.Match(line, @"PlaceInRange\((\w+),\s*min_pos=\(([\d.,\-]+)\),\s*max_pos=\(([\d.,\-]+)\)\)");

        if (match.Success)
        {
            string[] minPos = match.Groups[2].Value.Split(',');
            Vector3 minPosition = new Vector3(
                float.Parse(minPos[0].Trim()),
                float.Parse(minPos[1].Trim()),
                float.Parse(minPos[2].Trim())
            );

            string[] maxPos = match.Groups[3].Value.Split(',');
            Vector3 maxPosition = new Vector3(
                float.Parse(maxPos[0].Trim()),
                float.Parse(maxPos[1].Trim()),
                float.Parse(maxPos[2].Trim())
            );

            return new GLDLConstraint
            {
                type = ConstraintType.PlaceInRange,
                facility1 = match.Groups[1].Value,
                minPosition = minPosition,
                maxPosition = maxPosition
            };
        }

        return null;
    }

    // PredefinedFacility 鞘靛 眠啊
    private bool isPredefined;
    private Vector3 predefinedPosition;
    private Vector3 predefinedRotation;
}
