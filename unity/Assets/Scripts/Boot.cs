using UnityEngine;

// Starts the game in whatever scene is open: everything in the world is made from code and data.
public static class Boot
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Go() {
#if ENABLE_WINMD_SUPPORT
        // On the Xbox: use the whole television, not the part inside a border.
        UnityEngine.WSA.Application.InvokeOnUIThread(() => { try { Windows.UI.ViewManagement.ApplicationView.GetForCurrentView().SetDesiredBoundsMode(Windows.UI.ViewManagement.ApplicationViewBoundsMode.UseCoreWindow); } catch (System.Exception e) { Debug.Log("bounds: " + e.Message); } }, false);
        // B is the game's dodge, but the console also takes it for "back" and would leave the game.
        UnityEngine.WSA.Application.InvokeOnUIThread(() => { try { Windows.UI.Core.SystemNavigationManager.GetForCurrentView().BackRequested += (s, a) => { a.Handled = true; }; } catch (System.Exception e) { Debug.Log("back: " + e.Message); } }, false);
#endif
        Debug.Log("Wispwild " + Application.version + " on " + SystemInfo.graphicsDeviceName + " " + SystemInfo.graphicsDeviceVersion); 
#if WISP_GAME
        Wisp.Show.Go();
#else
        Wisp.Game.Go();
#endif
    }
}
