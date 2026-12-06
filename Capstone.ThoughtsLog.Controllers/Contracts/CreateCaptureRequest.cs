using System.ComponentModel.DataAnnotations;

namespace Capstone.ThoughtsLog.Controllers.Contracts;

/// <summary>
/// Request body for creating a new attention capture.
/// Data annotations are validated automatically by minimal APIs in .NET 10+:
/// an invalid body gets a 400 response with ValidationProblemDetails.
/// Reference: https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/parameter-binding
/// </summary>
public record CreateCaptureRequest(
    [Required(ErrorMessage = "Text is required.")]
    [StringLength(2000, MinimumLength = 1, ErrorMessage = "Text must be between 1 and 2000 characters.")]
    string Text);
