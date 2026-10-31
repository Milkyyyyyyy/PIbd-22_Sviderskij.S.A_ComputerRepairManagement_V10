namespace ComputerRepairManagement.Utils
{
    internal static class StringUtils
    {
        public static string? Normalize(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
