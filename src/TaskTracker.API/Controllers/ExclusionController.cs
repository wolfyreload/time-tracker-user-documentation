using Microsoft.AspNetCore.Mvc;
using TaskTracker.Business;
using TaskTracker.Business.Model.Exclusion;
using TaskTracker.Business.Model.TimeSummary;

namespace TaskTracker.API.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class ExclusionController : ControllerBase
{
    private readonly ExclusionService _service;

    public ExclusionController(ExclusionService service)
    {
        _service = service;
    }

    [HttpGet]
    public List<ExclusionListModel> GetExclusionList()
    {
        var list = _service.GetExclusionList();
        return list;
    }

    [HttpPost]
    public void UpdateExclusion(ExclusionEditModel model)
    {
        _service.UpdateExclusion(model);
    }

    [HttpDelete]
    public void DeleteExclusion(int exclusionID)
    {
        _service.DeleteExclusion(exclusionID);
    }
}
