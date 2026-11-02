namespace TheCreator.Api.Services;

// The possible outcomes of updating a project.
// The service reports what happened; the endpoint turns it into an HTTP status code.
public enum ProjectUpdateResult
{
    Success,
    NotFound,
    InvalidLangType
}