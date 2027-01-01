using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using WebsiteMonitor.Modules.Monitoring.Models;
using WebsiteMonitor.Modules.Monitoring.Repositories;

namespace WebsiteMonitor.Modules.Monitoring.Controllers;

[ApiController]
[Route("api/sites")]
public sealed class SitesController(IMonitorRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Ok(await repository.GetAllAsync(cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Create(CreateSiteRequest request, CancellationToken cancellationToken)
    {
        if (!Uri.TryCreate(request.Url, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            ModelState.AddModelError(nameof(request.Url), "Enter a full http or https URL.");
            return ValidationProblem(ModelState);
        }

        var site = new MonitoredSite { Url = uri.AbsoluteUri, IntervalSeconds = request.IntervalSeconds };
        await repository.AddAsync(site, cancellationToken);
        return Created($"/api/sites/{site.Id}", site);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken) =>
        ObjectId.TryParse(id, out _) && await repository.DeleteAsync(id, cancellationToken)
            ? NoContent()
            : NotFound();
}
