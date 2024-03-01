using TaskTracker.Business.Model.Exclusion;
using TaskTracker.Database;
using TaskTracker.Database.Model;

namespace TaskTracker.Business;

public class ExclusionService
{
    private readonly TrackerDBContext _dbContext;

    public ExclusionService(TrackerDBContext dbContext)
    {
        _dbContext = dbContext;
    }

    public List<ExclusionListModel> GetExclusionList()
    {
        var list = _dbContext.Exclusion
            .Select(
                e =>
                    new ExclusionListModel()
                    {
                        ExclusionID = e.ExclusionID,
                        ApplicationNameLike = e.ApplicationNameLike,
                        WindowNameLike = e.WindowNameLike,
                        IsHideApplicationName = e.IsHideApplicationName,
                        IsHideWindowName = e.IsHideWindowName,
                        IsHideScreenshot = e.IsHideScreenshot
                    }
            )
            .OrderBy(a => a.WindowNameLike)
            .ThenBy(a => a.ApplicationNameLike)
            .ToList();
        return list;
    }

    public void UpdateExclusion(ExclusionEditModel model)
    {
        model.ApplicationNameLike ??= "";
        model.WindowNameLike ??= "";
        model.ApplicationNameLike = model.ApplicationNameLike.Trim();
        model.WindowNameLike = model.WindowNameLike.Trim();

        var dbExclusion = _dbContext.Exclusion.Find(model.ExclusionID);
        if (dbExclusion == null)
        {
            dbExclusion = new ExclusionDatabaseModel();
            _dbContext.Exclusion.Add(dbExclusion);
        }

        dbExclusion.ExclusionID = model.ExclusionID;
        dbExclusion.ApplicationNameLike = model.ApplicationNameLike;
        dbExclusion.WindowNameLike = model.WindowNameLike;
        dbExclusion.IsHideApplicationName = model.IsHideApplicationName;
        dbExclusion.IsHideWindowName = model.IsHideWindowName;
        dbExclusion.IsHideScreenshot = model.IsHideScreenshot;

        _dbContext.SaveChanges();
    }

    public void DeleteExclusion(int exclusionId)
    {
        var dbExclusion = _dbContext.Exclusion.Find(exclusionId);
        if (dbExclusion == null)
            return;
        _dbContext.Exclusion.Remove(dbExclusion);
        _dbContext.SaveChanges();
    }
}
