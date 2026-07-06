using System.Reflection;

namespace WalletAccounting.Wallet.Application;

internal static class AssemblyReference
{
    internal static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}