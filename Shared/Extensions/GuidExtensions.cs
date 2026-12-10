namespace Shared.Extensions
{
    public static class GuidExtensions
    {
        public static bool IsNullOrEmpty(this Guid? value)
        {
            return value is null || value.GetValueOrDefault() == Guid.Empty;
        }

        public static bool IsEmpty(this Guid value)
        {
            return value == Guid.Empty;
        }
    }
}
