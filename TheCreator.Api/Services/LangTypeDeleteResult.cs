namespace TheCreator.Api.Services;

// The possible outcomes of deleting a language type.
public enum LangTypeDeleteResult
{
    Success,
    NotFound,
    InUse
}   