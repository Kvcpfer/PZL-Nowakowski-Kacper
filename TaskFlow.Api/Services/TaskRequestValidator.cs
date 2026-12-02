using TaskFlow.Api.Domain;

namespace TaskFlow.Api.Services;

public static class TaskRequestValidator
{
    public static string? ValidateDetails(string? title, string? description, int projectId)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > TaskLimits.TitleMaxLength)
            return $"Tytuł musi mieć od 1 do {TaskLimits.TitleMaxLength} znaków.";
        if (description?.Length > TaskLimits.DescriptionMaxLength)
            return $"Opis może mieć najwyżej {TaskLimits.DescriptionMaxLength} znaków.";
        if (projectId <= 0)
            return "Identyfikator projektu musi być dodatni.";
        return null;
    }
}
