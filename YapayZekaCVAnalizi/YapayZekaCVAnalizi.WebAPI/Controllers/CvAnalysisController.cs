using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YapayZekaCVAnalizi.Application.Features.CvAnalysis;
using YapayZekaCVAnalizi.Application.Models;
using YapayZekaCVAnalizi.WebAPI.Abstractions;

namespace YapayZekaCVAnalizi.WebAPI.Controllers;


[AllowAnonymous]
public sealed class CvAnalysisController : ApiController        
{
    public CvAnalysisController(IMediator mediator) : base(mediator)
    {
    }

    [HttpPost]
    public async Task<IActionResult> Analyze([FromForm(Name = "files")] IFormFileCollection? files, CancellationToken cancellationToken)
    {
        if (files is null || files.Count == 0)
        {
            return BadRequest(new { message = "Lütfen en az bir PDF dosyası yükleyin." });
        }

        var inputs = new List<CvAnalysisInputFile>();
        foreach (var file in files)
        {
            if (file.Length == 0 || !string.Equals(Path.GetExtension(file.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            await using var stream = file.OpenReadStream();
            using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream, cancellationToken);
            inputs.Add(new CvAnalysisInputFile(file.FileName, memoryStream.ToArray()));
        }

        if (inputs.Count == 0)
        {
            return BadRequest(new { message = "Yüklü dosyaların hiçbiri geçerli PDF dosyası değil." });
        }

        var command = new AnalyzeCvCommand(inputs);


        var response = await _mediator.Send(command, cancellationToken);
        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> Mock([FromQuery(Name = "count")] int count = 10, CancellationToken cancellationToken = default)
    {
        var validCount = Math.Max(1, Math.Min(100, count));
        var command = new AnalyzeMockCvCommand(validCount);
        var response = await _mediator.Send(command, cancellationToken);
        return Ok(response);
    }
}
