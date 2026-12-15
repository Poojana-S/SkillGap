namespace SkillGap.Main
{
    public static class ConsoleColorHelper
    {
        #region Color Output Methods
        public static void WriteHeading(string message)
        {
            WriteColoredLine(message, ConsoleColor.Blue);
        }

        public static void WriteSuccess(string message)
        {
            WriteColoredLine(message, ConsoleColor.Green);
        }

        public static void WriteError(string message)
        {
            WriteColoredLine(message, ConsoleColor.Red);
        }

        private static void WriteColoredLine(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            try
            {
                Console.WriteLine(message);
            }
            finally
            {
                Console.ResetColor();
            }
        }
        #endregion
    }
}
