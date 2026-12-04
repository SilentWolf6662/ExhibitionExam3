namespace QuizService.FacadeLib.Queries.DTOs;

// IsPublished: gæsterne kan se quizzen. HasUnpublishedChanges: admin har rettet siden sidste udgivelse
public record DraftStatusDto(bool IsPublished, bool HasUnpublishedChanges);
