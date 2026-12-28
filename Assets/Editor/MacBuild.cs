#if UNITY_STANDALONE_OSX
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using UnityEditor.OSXStandalone;

namespace Halfstep;

static class MacBuild
{
    [PostProcessBuild]
    static void ConfigureBundle(BuildTarget target, string app)
    {
        if (target != BuildTarget.StandaloneOSX)
            return;

        string path = Path.Combine(app, "Contents", "Info.plist");
        var plist = new PlistDocument();
        plist.ReadFromFile(path);
        plist.root.SetString("CFBundleIdentifier", "com.outofstack.halfstep");
        plist.root.SetString("NSLocalNetworkUsageDescription",
            "Halfstep finds and connects to another player on your network for a private High Noon duel.");
        plist.WriteToFile(path);

        // Unity signs the bundle before build callbacks. Updating Info.plist invalidates that signature.
        MacOSCodeSigning.CodeSignAppBundle(app);
    }
}
#endif
