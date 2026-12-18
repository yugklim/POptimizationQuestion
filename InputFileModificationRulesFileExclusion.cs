namespace POptimizationQuestion
{
    public static class InputFileModificationRulesFileExclusion
    {
        public static IEnumerable<string> ExcludeRulesFileStoredInInputFolder(TestScenario scenario, IEnumerable<string> inputFilePaths)
        {
            if (!RulesFileIsStoredInInputFolder(scenario))
            {
                return inputFilePaths;
            }

            var rulesFileName = Path.GetFileName(scenario.InputFileModificationRulesFileFull);

            return inputFilePaths.Where(inputFilePath => !string.Equals(
                Path.GetFileName(inputFilePath),
                rulesFileName,
                StringComparison.OrdinalIgnoreCase));
        }

        private static bool RulesFileIsStoredInInputFolder(TestScenario scenario)
        {
            var inputFolderPath = scenario.InputFileFull;
            var rulesFilePath = scenario.InputFileModificationRulesFileFull;

            if (string.IsNullOrWhiteSpace(inputFolderPath) || string.IsNullOrWhiteSpace(rulesFilePath))
            {
                return false;
            }

            return rulesFilePath.StartsWith(inputFolderPath, StringComparison.OrdinalIgnoreCase);
        }
    }
}
