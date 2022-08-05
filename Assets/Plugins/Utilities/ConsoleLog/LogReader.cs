
// Author: Paul Woerner
// 1. DrowsyFoxDev: 'You are using Debug.Log wrong, do THIS': https://youtu.be/lRqR4YF8iQs
// 2. samyam: 'Introduction to the Console and Types of Logging in Unity': https://youtu.be/YqhMhSLbeuw

using UnityEngine;
using Utils;

public enum EventAction { Raise, Subscribe, Unsubscribe, GetRaised }

///<summary>Better alternative to the direct approach of Unity Logging.</summary>
public static class LogReader
{
    ///<summary>Equivalent to Debug.Log();</summary>
    public static void Log(this Object myObj, object msg, bool showDebug = true)
    {
        if (!showDebug) { return; }
#if UNITY_EDITOR
        Debug.Log($"[{myObj.name}]: {msg}", myObj);
#endif
    }

    ///<summary>Equivalent to Debug.LogWarning();</summary>
    public static void LogWarning(this Object myObj, object msg)
    {
        string obj = $"[{myObj.name}]".ColorizeString("yellow");
        Debug.LogWarning($"{obj}: {msg}", myObj);
    }

    ///<summary>Equivalent to Debug.LogError();</summary>
    public static void LogError(this Object myObj, object msg)
    {
        string obj = $"[{myObj.name}]".ColorizeString("red");
        Debug.LogError($"{obj}: {msg}", myObj);
    }

    ///<summary>Equivalent to Debug.LogException</summary>
    public static void LogException(this Object myObj, System.Exception e ,object msg = null)
    {
        if (msg == null) { msg = ""; } else { msg = ": " + msg; }
        string obj = $"[{myObj.name}]".ColorizeString("red");
        Debug.LogError($"{obj}: {e}{msg}", myObj);
    }

    ///<summary>Equivalent to Debug.Assert();</summary>
    // this.LogAssert(3 - 1 = 5, "Optional Message");
    public static void LogAssert(this Object myObj, bool assertation, object msg = null)
    {
        if (assertation) { return; }
        if (msg == null) { msg = "."; } else { msg = ": " + msg; }

        string obj = $"[{myObj.name}]".ColorizeString("magenta");
        Debug.LogWarning($"{obj}: Assertation failed{msg}", myObj);
    }

    ///<summary>Mark Tasks to do in the future();</summary>
    public static void LogToDo(this Object myObj, object msg)
    {
#if UNITY_EDITOR
        Debug.Log($"[{ myObj.name}] ToDo: {msg}".ColorizeString("grey"), myObj);
#endif
    }

    ///<summary>Log successful operations.</summary>
    // this.LogSuccess("Fetched 'dataName'");
    public static void LogSuccess(this Object myObj, object msg)
    {
        string obj = $"[{myObj.name}]".ColorizeString("lime");
        Debug.Log($"{obj}: {msg}", myObj);
    }

    ///<summary>Keep track of eventChannels.</summary>
    // this.LogEvent(myEventSO, EventAction.Subscribe);

    public static void LogEvent(this Object myObj, Object eventSO, EventAction action, string msg = null)
    {
        string eventSOname = $"[{eventSO.name}]";
        string eventOperator = "";
        switch (action)
        {
            case EventAction.Raise:
                eventSOname = eventSOname.ColorizeString("orange");
                eventOperator = "<";
                break;
            case EventAction.GetRaised:
                eventSOname = eventSOname.ColorizeString("orange");
                eventOperator = ">";
                break;
            case EventAction.Subscribe:
                eventSOname = eventSOname.ColorizeString("lightblue");
                eventOperator = "+";
                break;
            case EventAction.Unsubscribe:
                eventSOname = eventSOname.ColorizeString("lightblue");
                eventOperator = "-";
                break;
        }

        if (msg != null)
        {
            msg = ": " + msg;
        }
        // [Reauthenticate] < [GraphAPIWriter]
        Debug.Log($"{eventSOname} {eventOperator} [{myObj.name}]{msg}", myObj);
    }
}
