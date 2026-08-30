using System.Reflection;

namespace WalletAccounting.Wallet.Infrastructure;

internal static class AssemblyReference
{
    internal static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}