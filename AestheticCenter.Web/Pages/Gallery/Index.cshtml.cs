using System.Text.Json;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AestheticCenter.Web.Pages.Gallery;

/// <summary>Una foto o un video de la galería.</summary>
/// <param name="Archivo">Ruta dentro de wwwroot, sin la barra inicial.</param>
/// <param name="Poster">
/// Un cuadro del video, en JPG. Evita el rectángulo negro en el celular mientras
/// el video no cargó, y Google lo exige para mostrar el video en sus resultados.
/// Nulo en las fotos.
/// </param>
/// <param name="Ancho">Medidas reales del archivo, o del poster en los videos.</param>
/// <param name="Publicado">Cuándo se subió, para el uploadDate que pide Google.</param>
public record ElementoGaleria(
    bool EsVideo,
    string Archivo,
    string? Poster,
    string Titulo,
    string Subtitulo,
    string Alt,
    int Ancho,
    int Alto,
    DateOnly Publicado);

public class IndexModel : PageModel
{
    /// <summary>
    /// La galería entera. La grilla, el visor en pantalla completa y los datos
    /// para Google salen de esta lista: para sumar una foto o un video alcanza
    /// con copiar el archivo a wwwroot y agregar una línea acá.
    /// </summary>
    public static readonly IReadOnlyList<ElementoGaleria> Elementos =
    [
        new(false, "images/gallery/work-1.jpg", null,
            "Limpieza Facial", "Resultados inmediatos",
            $"Limpieza facial profunda en el centro de estética de Pati C, {SiteInfo.Barrio}",
            720, 1640, new DateOnly(2026, 4, 21)),
        new(true, "videos/video-1.mp4", "images/gallery/video-1-poster.jpg",
            "Masaje Relajante", "Bienestar profundo",
            $"Masaje relajante en el centro de estética de Pati C, {SiteInfo.Barrio}",
            478, 850, new DateOnly(2026, 4, 21)),
        new(true, "videos/video-2.mp4", "images/gallery/video-2-poster.jpg",
            "Tratamiento Corporal", "Técnicas avanzadas",
            $"Tratamiento corporal con masaje en el centro de estética de Pati C, {SiteInfo.Barrio}",
            476, 848, new DateOnly(2026, 4, 21)),
        new(false, "images/gallery/consultorio.jpg", null,
            "Nuestro consultorio", "Un espacio pensado para tu bienestar",
            $"Consultorio de Pati C Estética en {SiteInfo.Barrio}, con camilla y lámpara de aumento",
            1536, 2040, new DateOnly(2026, 12, 4)),
        new(true, "videos/local.mp4", "images/gallery/local-poster.jpg",
            "Nuestro local", $"Conocé el espacio en {SiteInfo.Barrio}",
            $"Recorrido por el local de Pati C Estética en {SiteInfo.Barrio}, {SiteInfo.Ciudad}",
            478, 850, new DateOnly(2026, 12, 4)),
    ];

    /// <summary>
    /// Los datos estructurados de la galería, para que fotos y videos puedan
    /// aparecer en Google Imágenes y Videos. Se arman con JsonSerializer y no a
    /// mano: escapa comillas y también "&lt;", así que ningún texto puede
    /// romper el JSON ni cerrar el &lt;script&gt;.
    /// </summary>
    public static string JsonLd()
    {
        var url = SiteInfo.Url;
        var elementos = Elementos.Select(e => e.EsVideo
            ? (object)new Dictionary<string, object>
            {
                ["@type"] = "VideoObject",
                ["name"] = e.Titulo,
                ["description"] = e.Alt,
                ["thumbnailUrl"] = $"{url}/{e.Poster}",
                ["contentUrl"] = $"{url}/{e.Archivo}",
                ["uploadDate"] = e.Publicado.ToString("yyyy-MM-dd"),
            }
            : new Dictionary<string, object>
            {
                ["@type"] = "ImageObject",
                ["name"] = e.Titulo,
                ["description"] = e.Alt,
                ["contentUrl"] = $"{url}/{e.Archivo}",
                ["width"] = e.Ancho,
                ["height"] = e.Alto,
            });

        return JsonSerializer.Serialize(new Dictionary<string, object>
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "ImageGallery",
            ["name"] = "Galería de Pati C Estética & Cosmetología",
            ["url"] = $"{url}/Gallery",
            ["associatedMedia"] = elementos.ToList(),
        });
    }

    public void OnGet()
    {
    }
}
