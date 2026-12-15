using Microsoft.Data.SqlClient;
using SkillGap.Entity;
using SkillGap.Util;

namespace SkillGap.Dao
{
    public class ReportDao : IReportDao
    {
        #region Report Queries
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

        public List<CourseCompletionReport> GetCourseCompletionReport()
        {
            const string query = @"
                SELECT
                    CourseId,
                    CourseTitle,
                    SeatLimit,
                    CompletedCount,
                    EnrolledCount,
                    WaitlistedCount,
                    DroppedCount,
                    CASE
                        WHEN (CompletedCount + EnrolledCount + WaitlistedCount) = 0 THEN CAST(0.00 AS DECIMAL(5,2))
                        ELSE CAST(
                            (CompletedCount * 100.0) / (CompletedCount + EnrolledCount + WaitlistedCount)
                            AS DECIMAL(5,2)
                        )
                    END AS CompletionRatePercent
                FROM vw_CourseCompletionSummary
                ORDER BY CompletionRatePercent DESC, CourseTitle;";

            List<CourseCompletionReport> reportRows = new List<CourseCompletionReport>();

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                reportRows.Add(new CourseCompletionReport(
                    reader.GetInt32(reader.GetOrdinal("CourseId")),
                    reader.GetString(reader.GetOrdinal("CourseTitle")),
                    reader.GetInt32(reader.GetOrdinal("SeatLimit")),
                    reader.GetInt32(reader.GetOrdinal("CompletedCount")),
                    reader.GetInt32(reader.GetOrdinal("EnrolledCount")),
                    reader.GetInt32(reader.GetOrdinal("WaitlistedCount")),
                    reader.GetInt32(reader.GetOrdinal("DroppedCount")),
                    reader.GetDecimal(reader.GetOrdinal("CompletionRatePercent"))
                ));
            }

            return reportRows;
        }

        public List<MostRequiredSkillReport> GetMostRequiredSkillsReport()
        {
            const string query = @"
                SELECT
                    s.SkillId,
                    s.SkillName,
                    s.Category,
                    COUNT(DISTINCT rs.RoleId) AS RolesRequiringSkill,
                    CAST(AVG(CAST(rs.RequiredLevel AS DECIMAL(4,2))) AS DECIMAL(4,2)) AS AvgRequiredLevel,
                    MAX(rs.RequiredLevel) AS MaxRequiredLevel
                FROM Skills s
                INNER JOIN RoleSkills rs ON s.SkillId = rs.SkillId
                GROUP BY s.SkillId, s.SkillName, s.Category
                ORDER BY RolesRequiringSkill DESC, AvgRequiredLevel DESC, s.SkillName;";

            List<MostRequiredSkillReport> reportRows = new List<MostRequiredSkillReport>();

            using SqlConnection conn = DBConnection.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(query, conn);
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                reportRows.Add(new MostRequiredSkillReport(
                    reader.GetInt32(reader.GetOrdinal("SkillId")),
                    reader.GetString(reader.GetOrdinal("SkillName")),
                    reader.GetString(reader.GetOrdinal("Category")),
                    reader.GetInt32(reader.GetOrdinal("RolesRequiringSkill")),
                    reader.GetDecimal(reader.GetOrdinal("AvgRequiredLevel")),
                    reader.GetInt32(reader.GetOrdinal("MaxRequiredLevel"))
                ));
            }

            return reportRows;
        }
        #endregion
    }
}
