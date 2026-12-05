using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace CatalogoTurismo.API.Services;

public class CloudinaryService
{
    private readonly Cloudinary _cloudinary;
    private readonly string _cloudName;
    private static readonly string[] ExtensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
    private const long TamanhoMaximoBytes = 10 * 1024 * 1024;

    public CloudinaryService(IConfiguration config)
    {
        _cloudName = config["Cloudinary:CloudName"] ?? "";
        var account = new Account(_cloudName, config["Cloudinary:ApiKey"], config["Cloudinary:ApiSecret"]);
        _cloudinary = new Cloudinary(account);
    }

    public async Task<string> UploadImagemAsync(IFormFile arquivo, string pasta)
    {
        if (arquivo.Length > TamanhoMaximoBytes)
            throw new ArgumentException("A imagem excede o limite de 10 MB.");

        var extensao = Path.GetExtension(arquivo.FileName).ToLowerInvariant();
        if (!ExtensoesPermitidas.Contains(extensao))
            throw new ArgumentException("Formato inválido. Aceite apenas JPG, JPEG, PNG, WEBP ou GIF.");

        await using var stream = arquivo.OpenReadStream();
        var uploadParams = new ImageUploadParams
        {
            File = new FileDescription(arquivo.FileName, stream),
            Folder = $"catalogo_turismo/{pasta}"
        };

        var result = await _cloudinary.UploadAsync(uploadParams);
        if (result.Error != null)
            throw new Exception($"Erro no upload para o Cloudinary: {result.Error.Message}");

        return result.SecureUrl.ToString();
    }

    public async Task RemoverImagemSePertencerAsync(string? urlImagem)
    {
        if (string.IsNullOrWhiteSpace(urlImagem) || string.IsNullOrWhiteSpace(_cloudName))
            return;

        if (!urlImagem.Contains($"res.cloudinary.com/{_cloudName}/", StringComparison.OrdinalIgnoreCase))
            return;

        var uri = new Uri(urlImagem);
        var segmentos = uri.AbsolutePath.Split("/upload/");
        if (segmentos.Length < 2) return;

        var caminhoComVersao = segmentos[1];
        var semVersao = caminhoComVersao.StartsWith("v") && caminhoComVersao.Contains('/')
            ? caminhoComVersao[(caminhoComVersao.IndexOf('/') + 1)..]
            : caminhoComVersao;

        var publicId = Path.ChangeExtension(semVersao, null);
        await _cloudinary.DestroyAsync(new DeletionParams(publicId));
    }
}
