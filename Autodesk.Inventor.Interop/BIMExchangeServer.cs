// Decompiled with JetBrains decompiler
// Type: Inventor.BIMExchangeServer
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>BIMExchangeServer object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("6B73769B-1859-4202-87D4-2E508FC9434C")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface BIMExchangeServer
{
  /// <summary>Method that returns the BIMComponent associated with the provided Inventor part or assembly component definition.</summary>
  /// <param name="ComponentDefinition">
  ///     <summary>Input PartComponentDefinition or AssemblyComponentDefinition object that specifies which Inventor part or assembly you want to get the associated BIMComponent for.</summary>
  /// </param>
  /// <returns />
  [DispId(50437121)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  BIMComponent GetBIMComponent([MarshalAs(UnmanagedType.Interface), In] ComponentDefinition ComponentDefinition);
}
