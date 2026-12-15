using SkillGap.Entity;

namespace SkillGap.Main
{
    public static class ReportPrinter
    {
        public static void PrintEmployeeSkillGapReport(List<EmployeeSkillGapReport> rows)
        {
            Console.WriteLine("\n=== R1: Skill Gap Report Per Employee ===");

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
    }
}
