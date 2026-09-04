using System.Reflection;

namespace WalletAccounting.Wallet.Presentation;

public static class AssemblyReference
{
    public static Assembly Reference => typeof(AssemblyReference).Assembly;
}