
using FamilyERP.Desktop.Models;

namespace FamilyERP.Desktop.Services;

public static class ExpenseFilterService
{
    public static List<FinanceEntry> Filter(
        IEnumerable<FinanceEntry> entries,
        DateTime startDate,
        DateTime endDate,
        int? memberId = null,
        string? category = null,
        string? type = null,
        string? search = null)
    {
        if (startDate.Date > endDate.Date)
            throw new ArgumentException(
                "Start date must be before end date.");

        var result = entries.Where(x =>
            x.OccurredAt.Date >= startDate.Date &&
            x.OccurredAt.Date <= endDate.Date);

        if (memberId.HasValue)
            result = result.Where(
                x => x.UserId == memberId.Value);

        if (!string.IsNullOrWhiteSpace(category)
            && category != "All")
            result = result.Where(x =>
                x.Category.Equals(category,
                    StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(type)
            && type != "All")
            result = result.Where(x =>
                x.Type.Equals(type,
                    StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(search))
        {
            string keyword = search.Trim();

            result = result.Where(x =>
                x.Description.Contains(keyword,
                    StringComparison.OrdinalIgnoreCase) ||
                x.Category.Contains(keyword,
                    StringComparison.OrdinalIgnoreCase) ||
                x.MemberName.Contains(keyword,
                    StringComparison.OrdinalIgnoreCase));
        }

        return result
            .OrderByDescending(x => x.OccurredAt)
            .ToList();
    }
}
