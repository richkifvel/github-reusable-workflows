using System.Diagnostics.CodeAnalysis;
using FluentAssertions;

namespace StepFunctionChecks.Unit.Test;

public class Tests
{
    private static readonly FileInfo MockFile = new("fake-file-name.json");

    [StringSyntax(StringSyntaxAttribute.Json)]
    private const string TestJson =
        """
        {
          "a": "b",
          "c": {
            "d": {
              "e": 123,
              "f": false
            }
          }
        }
        """;

    [StringSyntax(StringSyntaxAttribute.Json)]
    private const string DynamoGetStepFunction =
        """
        {
          "StartAt": "DynamoDB GetItem",
          "States": {
            "DynamoDB GetItem": {
              "Type": "Task",
              "Resource": "arn:aws:states:::dynamodb:getItem",
              "Parameters": {
                "TableName": "MyDynamoDBTable",
                "Key": {
                  "Column": {
                    "S": "MyEntry"
                  }
                }
              },
              "End": true
            }
          }
        }
        """;

    [StringSyntax(StringSyntaxAttribute.Json)]
    private const string LambdaInvokeStepFunction =
        """
        {
          "StartAt": "Lambda Invoke",
          "States": {
            "Lambda Invoke": {
              "Type": "Task",
              "Resource": "arn:aws:states:::lambda:invoke",
              "OutputPath": "$.Payload",
              "Parameters": {
                "Payload.$": "$"
              },
              "End": true
            }
          }
        }
        """;

    [StringSyntax(StringSyntaxAttribute.Json)]
    private const string RetryWithoutErrorEquals =
        """
        {
          "StartAt": "Lambda Invoke",
          "States": {
            "Lambda Invoke": {
              "Type": "Task",
              "Resource": "arn:aws:states:::lambda:invoke",
              "OutputPath": "$.Payload",
              "Parameters": {
                "Payload.$": "$"
              },
              "Retry": [],
              "End": true
            }
          }
        }
        """;

    [Test]
    public void JsonPaths_ShouldMapToCorrectLineNumbers()
    {
        var jsonPathsToLocations = KeyPathPositions.CreateMappingFromPathsToLocations(TestJson, MockFile);

        jsonPathsToLocations
            .Select(x => (x.Key, x.Value.LineNumber))
            .Should()
            .ContainInConsecutiveOrder(
                ("", 1),
                ("a", 2),
                ("c", 3),
                ("c.d", 4),
                ("c.d.e", 5),
                ("c.d.f", 6)
            );
    }

    [Test]
    public void Warnings()
    {
        WarningGenerator.GenerateWarnings(TestJson, MockFile)
            .Should().Contain(x => x.WarningKind == WarningKind.InvalidStepFunction);
    }

    [Test]
    public void DynamoMissingErrorHandling_ShouldGenerateMissingRetryAndCatchWarning_WithAppropriateErrors()
    {
        WarningGenerator.GenerateWarnings(DynamoGetStepFunction, MockFile)
            .Should().Contain(x => x.WarningKind == WarningKind.MissingRetryAndCatch)
            .Which.ToGitHubAnnotation().Message.Should().Contain("States.ALL");
    }

    [Test]
    public void LambdaMissingErrorHandling_ShouldGenerateMissingRetryAndCatchWarning_WithAppropriateErrors()
    {
        WarningGenerator.GenerateWarnings(LambdaInvokeStepFunction, MockFile)
            .Should().Contain(x => x.WarningKind == WarningKind.MissingRetryAndCatch)
            .Which.ToGitHubAnnotation().Message.Should().ContainAll(
                "Lambda.ServiceException",
                "Lambda.AWSLambdaException",
                "Lambda.SdkClientException",
                "States.Timeout"
            );
    }

    [Test]
    public void MissingErrorEqualsList_ShouldBeHandledGracefully()
    {
        WarningGenerator.GenerateWarnings(RetryWithoutErrorEquals, MockFile)
            .Should().ContainSingle(warning => warning.WarningKind == WarningKind.InsufficientErrorHandling);
    }
}