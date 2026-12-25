using UnityEngine;

// Starts the game in whatever scene is open: everything in the world is made from code and data.
public static class Boot
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Go() { Debug.Log("Wispwild " + Application.version + " on " + SystemInfo.graphicsDeviceName + " " + SystemInfo.graphicsDeviceVersion); Wisp.Game.Go(); }
}
