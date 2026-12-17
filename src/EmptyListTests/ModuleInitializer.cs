public static class ModuleInitializer
{
    [ModuleInitializer]
    public static void Initialize()
    {
        VerifierSettings.AddExtraSettings(_ => _.OmitTrailingIndentSpace = true);
        UseProjectRelativeDirectory("");
        ValidatorConventions.ValidateEmptyLists();
        VerifierSettings.InitializePlugins();
        VerifierSettings.Inline();
    }
}