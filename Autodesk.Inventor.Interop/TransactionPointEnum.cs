// Decompiled with JetBrains decompiler
// Type: Inventor.TransactionPointEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Symbolic indicators to specific points in the transaction sequence.</summary>
[Guid("C0AC2608-3BB8-11D3-B78F-0060B0F159EF")]
public enum TransactionPointEnum
{
  /// <summary>Unknown point in the transaction sequence.</summary>
  kUnknownTransaction = 3585, // 0x00000E01
  /// <summary>Next transaction from the current one.</summary>
  kNextTransaction = 3586, // 0x00000E02
  /// <summary>Previous transaction from the current one.</summary>
  kPreviousTransaction = 3587, // 0x00000E03
  /// <summary>Current transaction.</summary>
  kCurrentTransaction = 3588, // 0x00000E04
  /// <summary>Point in the transaction sequence specified by another transaction.</summary>
  kUptoSpecifiedTransaction = 3589, // 0x00000E05
}
