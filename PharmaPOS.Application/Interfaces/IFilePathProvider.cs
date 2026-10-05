namespace PharmaPOS.Application.Interfaces;

public interface IFilePathProvider
{
	string GetUploadsFilePath(string fileName);
}

