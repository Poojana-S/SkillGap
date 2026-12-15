using Microsoft.Extensions.Configuration;

namespace SkillGap.Util
{
    public class PropertyUtil
    {
        #region Configuration Helpers
        public static string GetPropertyString()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            string? connectionString = configuration.GetConnectionString("SkillGapDB");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new Exception("Connection String is not found");
            }
            return connectionString;
        }
        #endregion
    }
}