using UnityEngine;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using System.IO;

public class PostBuildStep
{
    [PostProcessBuild(1)]
    public static void OnPostProcessBuild(BuildTarget target, string pathToBuiltProject)
    {
        if (target == BuildTarget.iOS)
        {
            // Get the path to the Info.plist file
            string plistPath = pathToBuiltProject + "/Info.plist";
            PlistDocument plist = new PlistDocument();
            plist.ReadFromString(File.ReadAllText(plistPath));

            // Get the root of the plist
            PlistElementDict rootDict = plist.root;

            // --- ADD THE TRACKING DESCRIPTION HERE ---
            string trackingDescription = "This identifier will be used to deliver personalized ads to you.";
            rootDict.SetString("NSUserTrackingUsageDescription", trackingDescription);

            // Write the file back
            File.WriteAllText(plistPath, plist.WriteToString());

            Debug.Log("iOS: Added NSUserTrackingUsageDescription to Info.plist successfully.");
        }
    }
}