using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;

public static class SanctuaryPackageSetup
{
    static AddAndRemoveRequest request;
    static double deadline;
    public static void Install()
    {
        request=Client.AddAndRemove(new[]{"com.unity.modules.animation@1.0.0","com.unity.modules.assetbundle@1.0.0"},new string[0]);
        deadline=EditorApplication.timeSinceStartup+120;
        EditorApplication.update+=Poll;
    }
    static void Poll()
    {
        if(!request.IsCompleted)
        {
            if(EditorApplication.timeSinceStartup>deadline){Debug.LogError("Package setup timed out");EditorApplication.Exit(2);}
            return;
        }
        EditorApplication.update-=Poll;
        if(request.Status!=StatusCode.Success){Debug.LogError(request.Error.message);EditorApplication.Exit(1);return;}
        Debug.Log("Animation and AssetBundle modules installed through Package Manager.");
        EditorApplication.Exit(0);
    }
}
