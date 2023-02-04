using Microsoft.AspNetCore.Mvc;
using TaskTracker.Business;
using TaskTracker.Business.Model.AutoCapture;

namespace TaskTracker.API.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class AutoCaptureController : Controller
{
    private readonly AutoCaptureService _service;

    public AutoCaptureController(AutoCaptureService service)
    {
        _service = service;
    }

    [HttpGet]
    public List<AutoCaptureListModel> GetAutoCaptureList()
    {
        var list = _service.GetAutoCaptureList();
        return list;
    }

    [HttpPost]
    public void UpdateAutoCaptureItem([FromBody] AutoCaptureEditModel model)
    {
        _service.UpdateAutoCaptureItem(model);
    }

    [HttpDelete]
    public void DeleteAutoCaptureItem(int id)
    {
        _service.DeleteAutoCaptureItem(id);
    }
}
