namespace AIRagEnterpriseDecisionAssistant.Application.Prompts;

public static class RecommendationPrompt
{
    public const string Content = """
        Analyze the supplied historical business evidence and
        calculated metrics.

        Provide practical management recommendations.

        Every recommendation must be supported by the supplied
        evidence or calculated metrics.

        Do not invent missing information.

        Structure the response as:

        Executive Summary
        Key Evidence
        Calculated Insights
        Recommendations
        Risks / Limitations
        """;
}