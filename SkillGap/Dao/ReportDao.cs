using Microsoft.Data.SqlClient;
using SkillGap.Entity;
using SkillGap.Util;

namespace SkillGap.Dao
{
    public class ReportDao : IReportDao
    {
        public List<EmployeeSkillGapReport> GetEmployeeSkillGapReport()
        {
            const string query = @"
                SELECT
                    EmployeeId,
                    FullName,
                    Department,
                    TargetRoleName,
                    COUNT(SkillId) AS RequiredSkillsCount,
                    SUM(CASE WHEN SkillGap > 0 THEN 1 ELSE 0 END) AS SkillsWithGapCount,
                    SUM(SkillGap) AS TotalGapScore
                FROM vw_EmployeeSkillGap
                GROUP BY EmployeeId, FullName, Department, TargetRoleName
                ORDER BY TotalGapScore DESC, FullName;";

            List<EmployeeSkillGapReport> reportRows = new List<EmployeeSkillGapReport>();

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                reportRows.Add(new EmployeeSkillGapReport(
                    reader.GetInt32(reader.GetOrdinal("EmployeeId")),
                    reader.GetString(reader.GetOrdinal("FullName")),
                    reader.GetString(reader.GetOrdinal("Department")),
                    reader.GetString(reader.GetOrdinal("TargetRoleName")),
                    reader.GetInt32(reader.GetOrdinal("RequiredSkillsCount")),
                    reader.GetInt32(reader.GetOrdinal("SkillsWithGapCount")),
                    reader.GetInt32(reader.GetOrdinal("TotalGapScore"))
                ));
            }

            return reportRows;
        }
    }
}
