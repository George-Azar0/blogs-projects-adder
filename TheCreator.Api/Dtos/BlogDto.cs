namespace TheCreator.Api.Dtos;

// Represents the data transfer object for a blog.
// The BlogDto record defines the properties of a blog that are exposed to clients of the API.
// It is used to transfer blog data between the server and the client, encapsulating the relevant information about a blog.
public record BlogDto(

    int Id,
    string Description,
    string Title,
    DateOnly Date
);