namespace FoodTour.Pipeline;

public partial class Build : FalloutBuild {
    public Target OssScan => _ => _
        .DependsOn(BuildSolution)
        .Executes(() => {
            Log.Information("Scanning source code with Trivy");
            string arguments = $"fs --skip-dirs .vs --exit-code 1 --severity HIGH,CRITICAL \"{RootDirectory}\" --scanners vuln";
            RunTrivy(arguments);
        });

    private void RunTrivy(string arguments) {
        try {
            ProcessTasks.StartProcess("trivy", arguments, RootDirectory).AssertZeroExitCode();
        } catch (Win32Exception exception) {
            throw new InvalidOperationException(
                "Could not start Trivy. Install the Trivy CLI and ensure 'trivy' is available on PATH.",
                exception);
        }
    }
}
