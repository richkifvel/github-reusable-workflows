using FluentAssertions;
using JsonPathsToLocationInfo = System.Collections.Generic.Dictionary<string, StepFunctionChecks.TokenLocationInfo>;

namespace StepFunctionChecks.Unit.Test;

public class YamlStepFunctionTests
{
    private static readonly FileInfo MockAdapptrFile = new("stateMachine.adapptr.yml");
    private readonly string _adapptrStepFunctionDefinition = File.ReadAllText(MockAdapptrFile.FullName);
        
    [Test]
    public void CheckingAdapptrStepFunction_Works()
    {
        WarningGenerator.GenerateWarnings(_adapptrStepFunctionDefinition, MockAdapptrFile)
            .Should()
            .HaveCountGreaterThan(0)
            .And.Subject.Should().NotContain(warning => warning.WarningKind == WarningKind.ErrorWhileProcessing);
    }
    
    private static readonly FileInfo MockPretradeFile = new("state-machine.baseline-roll.yml");
    private readonly string _pretradeStepFunctionDefinition = File.ReadAllText(MockPretradeFile.FullName);
        
    [Test]
    public void CheckingPretradeStepFunction_Works()
    {
        WarningGenerator.GenerateWarnings(_pretradeStepFunctionDefinition, MockPretradeFile)
            .Should()
            .HaveCountGreaterThan(0)
            .And.Subject.Should().NotContain(warning => warning.WarningKind == WarningKind.ErrorWhileProcessing);
    }
    
    
    private static readonly FileInfo MockPretradeFileUpdated = new("state-machine.baseline-roll-updated.yml");
    private readonly string _pretradeStepFunctionDefinitionUpdated = File.ReadAllText(MockPretradeFileUpdated.FullName);
        
    [Test]
    public void CheckingPretradeStepFunctionAfterFixingWarnings_HasNoWarnings()
    {
        WarningGenerator.GenerateWarnings(_pretradeStepFunctionDefinitionUpdated, MockPretradeFileUpdated)
            .Should()
            .HaveCount(0);
    }
    
    private static readonly FileInfo MockCorporateActionsFile = new("stateMachine.corporateActions.yml");
    private readonly string _corporateActionsStepFunctionDefinition = File.ReadAllText(MockCorporateActionsFile.FullName);
        
    [Test]
    public void CheckingCorporateActionsStepFunction_Works()
    {
        WarningGenerator.GenerateWarnings(_corporateActionsStepFunctionDefinition, MockCorporateActionsFile)
            .Should()
            .HaveCount(0);
    }
}