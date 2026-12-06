using AestheticCenter.Core.Entities;
using AestheticCenter.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AestheticCenter.Web.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly TestimonialRepository _testimonialRepository;

    private readonly ServiceRepository _serviceRepository;

    public IndexModel(ILogger<IndexModel> logger, TestimonialRepository testimonialRepository,
        ServiceRepository serviceRepository)
    {
        _serviceRepository = serviceRepository;
        _logger = logger;
        _testimonialRepository = testimonialRepository;
    }

    /// <summary>Reseñas reales aprobadas por Patricia, para mostrar en la home.</summary>
    public List<Testimonial> Testimonios { get; set; } = new();

    public List<Service> Servicios { get; set; } = new();

    public async Task OnGetAsync()
    {
        Servicios = await _serviceRepository.GetAllAsync();
        Testimonios = await _testimonialRepository.GetApprovedAsync(3);
    }
}
