using System.Runtime.InteropServices;

namespace FamilyERP.Desktop.Services;

public static class FinanceEngine
{
    [DllImport("FamilyFinanceNative.dll", CallingConvention = CallingConvention.Cdecl,
        EntryPoint = "SavingsRate")]
    private static extern double NativeSavingsRate(long incomeCents, long expenseCents);

    [DllImport("FamilyFinanceNative.dll", CallingConvention = CallingConvention.Cdecl,
        EntryPoint = "BudgetUsage")]
    private static extern double NativeBudgetUsage(long spentCents, long limitCents);

    public static double SavingsRate(long incomeCents, long expenseCents)
    {
        if (incomeCents <= 0) return 0;
        try { return NativeSavingsRate(incomeCents, expenseCents); }
        catch (DllNotFoundException) { }
        catch (EntryPointNotFoundException) { }
        catch (BadImageFormatException) { }
        return 100d * (incomeCents - expenseCents) / incomeCents;
    }

    public static double BudgetUsage(long spentCents, long limitCents)
    {
        if (limitCents <= 0) return 0;
        try { return NativeBudgetUsage(spentCents, limitCents); }
        catch (DllNotFoundException) { }
        catch (EntryPointNotFoundException) { }
        catch (BadImageFormatException) { }
        return 100d * spentCents / limitCents;
    }
}
