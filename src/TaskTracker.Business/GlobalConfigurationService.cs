using TaskTracker.Business.Model.GlobalConfiguration;
using TaskTracker.Database;

namespace TaskTracker.Business;

public class GlobalConfigurationService
{
    private readonly TrackerDBContext _dbContext;

    public GlobalConfigurationService(TrackerDBContext dbContext)
    {
        _dbContext = dbContext;
    }

    public GlobalConfigurationEditModel GetGlobalConfigurationSettings()
    {
        var model = new GlobalConfigurationEditModel()
        {
            ScreenPollIntervalInMinutes =
                GlobalConfigurationSettings.ScreenPollIntervalInSeconds / 60,
            NoActivityThresholdInMinutes =
                GlobalConfigurationSettings.NoActivityThresholdInSeconds / 60,
            IdleTimeThresholdMinutes = GlobalConfigurationSettings.IdleTimeThresholdSeconds / 60
        };

        return model;
    }

    public void UpdateGlobalConfigurationSettings(GlobalConfigurationEditModel model)
    {
        GlobalConfigurationSettings.ScreenPollIntervalInSeconds =
            model.ScreenPollIntervalInMinutes * 60;
        GlobalConfigurationSettings.NoActivityThresholdInSeconds =
            model.NoActivityThresholdInMinutes * 60;
        GlobalConfigurationSettings.IdleTimeThresholdSeconds = model.IdleTimeThresholdMinutes * 60;
        GlobalConfigurationSettings.SaveSettings(_dbContext);
    }
}
