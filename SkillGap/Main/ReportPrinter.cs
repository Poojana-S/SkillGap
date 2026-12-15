using SkillGap.Entity;

namespace SkillGap.Main
{
    public static class ReportPrinter
    {
        #region Report Formatting Methods
        public static void PrintEmployeeSkillGapReport(List<EmployeeSkillGapReport> rows)
        {
            ConsoleColorHelper.WriteHeading("\n=== R1: Skill Gap Report Per Employee ===");

            if (rows == null || rows.Count == 0)
            {
                Console.WriteLine("No employee skill-gap records found.");
                return;
            }

            Console.WriteLine(
                $"{"ID",-4} {"Employee",-18} {"Department",-13} {"Target Role",-25} {"Req",-4} {"Gaps",-5} {"Total Gap",-9}");
            Console.WriteLine(new string('-', 84));

            foreach (EmployeeSkillGapReport row in rows)
            {
                Console.WriteLine(
                    $"{row.EmployeeId,-4} {row.FullName,-18} {row.Department,-13} {row.TargetRoleName,-25} {row.RequiredSkillsCount,-4} {row.SkillsWithGapCount,-5} {row.TotalGapScore,-9}");
            }
        }

        public static void PrintCourseCompletionReport(List<CourseCompletionReport> rows)
        {
            ConsoleColorHelper.WriteHeading("\n=== R2: Course Completion Rate Report ===");

            if (rows == null || rows.Count == 0)
            {
                Console.WriteLine("No course completion records found.");
                return;
            }

            Console.WriteLine(
                $"{"ID",-4} {"Course Title",-35} {"Seats",-6} {"Comp",-5} {"Enrl",-5} {"Wait",-5} {"Drop",-5} {"Rate %",-8}");
            Console.WriteLine(new string('-', 80));

            foreach (CourseCompletionReport row in rows)
            {
                Console.WriteLine(
                    $"{row.CourseId,-4} {row.CourseTitle,-35} {row.SeatLimit,-6} {row.CompletedCount,-5} {row.EnrolledCount,-5} {row.WaitlistedCount,-5} {row.DroppedCount,-5} {row.CompletionRatePercent,6:F2}%");
            }
        }

        public static void PrintMostRequiredSkillsReport(List<MostRequiredSkillReport> rows)
        {
            ConsoleColorHelper.WriteHeading("\n=== R3: Most Required Skills Across Roles ===");

            if (rows == null || rows.Count == 0)
            {
                Console.WriteLine("No role-skill requirement records found.");
                return;
            }

            Console.WriteLine(
                $"{"ID",-4} {"Skill Name",-25} {"Category",-15} {"Roles",-6} {"Avg Lvl",-8} {"Max Lvl",-7}");
            Console.WriteLine(new string('-', 70));

            foreach (MostRequiredSkillReport row in rows)
            {
                Console.WriteLine(
                    $"{row.SkillId,-4} {row.SkillName,-25} {row.Category,-15} {row.RolesRequiringSkill,-6} {row.AvgRequiredLevel,7:F2} {row.MaxRequiredLevel,7}");
            }
        }
        #endregion
    }
}
