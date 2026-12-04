using System.Reflection;

namespace WalletAccounting.Accounting.Infrastructure;

internal static class AssemblyReference
{
    internal static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}