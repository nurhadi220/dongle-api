using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.IO;
using System.Threading.Tasks;

[ApiController]
[Route("/receive-data")]
public class ScannerController : ControllerBase
{
    private static string _lastRawData = "Belum ada data";

    [HttpPost]
    public async Task<IActionResult> ReceiveData()
    {

        using var reader = new StreamReader(Request.Body, Encoding.UTF8);
        var body = await reader.ReadToEndAsync();

        if (string.IsNullOrWhiteSpace(body))
        {
            Console.WriteLine("[USR-W610][POST] Body kosong / tidak terbaca.");
            return BadRequest(new { message = "Body kosong" });
        }

        _lastRawData = body.Trim();
        Console.WriteLine($"[USR-W610][POST] Data diterima: {_lastRawData}");

        return Content(_lastRawData, "text/plain", Encoding.UTF8);
    }

    [HttpGet]
    public IActionResult GetLatestData()
    {
        Console.WriteLine($"[USR-W610][GET] Request data terakhir: {_lastRawData}");
        return Ok(new { raw = _lastRawData });
    }
}
