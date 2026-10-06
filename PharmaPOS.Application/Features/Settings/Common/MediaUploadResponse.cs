namespace PharmaPOS.Application.Features.Settings.Common;

public record MediaUploadResponse(
    int Id,
    string Filename,
    int Width, 
    int Height
);


