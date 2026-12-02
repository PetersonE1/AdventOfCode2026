namespace AdventOfCode
{
    public abstract class TestableDay : BaseDay
    {
        protected override string InputFileDirPath => this.GetType().CustomAttributes.Any(n => n.AttributeType == (typeof(RunTestAttribute)))
            ? "TestInputs"
            : "Inputs";
    }
}