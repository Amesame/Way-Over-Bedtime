using System.IO;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

/// <summary>Runs the real Editor test suite with domain reload, preserving results across reloads.</summary>
[InitializeOnLoad]
public static class AcceptanceTestRunner
{
    private const string Active = "WOB.Acceptance.Active";
    private static readonly TestRunnerApi Api;
    static AcceptanceTestRunner()
    {
        Api = ScriptableObject.CreateInstance<TestRunnerApi>();
        Api.RegisterCallbacks(new Results());
    }
    [MenuItem("Tools/Way Over Bedtime/Run PlayMode acceptance")]
    public static void RunPlayMode()
    {
        SessionState.SetString("WOB.Acceptance.Mode","playmode");
        SessionState.SetBool(Active, true);
        // The project's normal setting uses domain reload. The MCP test shortcut disables it.
        EditorSettings.enterPlayModeOptionsEnabled = true;
        EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.None;
        Api.Execute(new ExecutionSettings(new Filter { testMode = TestMode.PlayMode }));
    }
    [MenuItem("Tools/Way Over Bedtime/Run panel UI checks")]
    public static void RunPanelUiChecks()
    {
        SessionState.SetString("WOB.Acceptance.Mode", "panel-ui");
        SessionState.SetBool(Active, true);
        EditorSettings.enterPlayModeOptionsEnabled = true;
        EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.None;
        Api.Execute(new ExecutionSettings(new Filter
        {
            testMode = TestMode.PlayMode,
            testNames = new[] { "MetaMenuTests", "UiCompositionTests", "UiResponsiveTests",
                "UiInteractionTests", "GuidancePointerTests", "ResultNavigationTests" }
        }));
    }
    [MenuItem("Tools/Way Over Bedtime/Run EditMode acceptance")]
    public static void RunEditMode()
    {
        SessionState.SetString("WOB.Acceptance.Mode","editmode");
        SessionState.SetBool(Active,true);
        Api.Execute(new ExecutionSettings(new Filter {testMode=TestMode.EditMode}));
    }
    private sealed class Results : ICallbacks
    {
        public void RunStarted(ITestAdaptor testsToRun) { }
        public void TestStarted(ITestAdaptor test) { }
        public void TestFinished(ITestResultAdaptor result) { }
        public void RunFinished(ITestResultAdaptor result)
        {
            if (!SessionState.GetBool(Active, false)) return;
            SessionState.SetBool(Active, false);
            Directory.CreateDirectory("TestResults");
            TestRunnerApi.SaveResultToFile(result, "TestResults/android-acceptance-" + SessionState.GetString("WOB.Acceptance.Mode","playmode") + ".xml");
            Debug.Log($"Android acceptance: {result.PassCount} passed, {result.FailCount} failed.");
        }
    }
}
