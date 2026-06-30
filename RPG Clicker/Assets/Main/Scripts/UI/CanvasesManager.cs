using System.Collections.Generic;
using UnityEngine;

public class CanvasesManager
{
    public Dictionary<CanvasType, Canvas> Canvases { get; private set; }

    public CanvasesManager(Canvas mainCanvas, Canvas achivmentsCanvas, Canvas skillTreeCanvas, Canvas mapCanvas)
    {
        Canvases = new()
        {
            { CanvasType.Main, mainCanvas },
            { CanvasType.Achievments, achivmentsCanvas },
            { CanvasType.SkillTree, skillTreeCanvas },
            { CanvasType.Map, mapCanvas }
        };
    }

    public void ShowCanvas(CanvasType type)
    {
        foreach (var canvas in Canvases)
        {
            canvas.Value.enabled = canvas.Key == type;
        }
    }
}

public enum CanvasType
{
    Main,
    Achievments,
    SkillTree,
    Map
}