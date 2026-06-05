// Decompiled with JetBrains decompiler
// Type: Inventor.RuledSurfaceEdgeFacePair
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Edge Collection Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("7E763E3B-84CB-4D77-B4F1-C18A1BEF0EA6")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface RuledSurfaceEdgeFacePair
{
  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that sets data for the edge face pair.</summary>
  /// <param name="Edge">
  ///     <summary>Input Edge object.</summary>
  /// </param>
  /// <param name="Face">
  ///     <summary>Input Face object.</summary>
  /// </param>
  /// <returns />
  [DispId(84059649)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetData([MarshalAs(UnmanagedType.Interface), In] Edge Edge, [MarshalAs(UnmanagedType.Interface), In] Face Face);

  /// <summary>Method that gets data from the edge face pair.</summary>
  /// <param name="Edge">
  ///     <summary>Output Edge object.</summary>
  /// </param>
  /// <param name="Face">
  ///     <summary>Output Face object.</summary>
  /// </param>
  /// <returns />
  [DispId(84059651)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetData([MarshalAs(UnmanagedType.Interface)] out Edge Edge, [MarshalAs(UnmanagedType.Interface)] out Face Face);

  /// <summary>Method that deletes this object.</summary>
  /// <returns />
  [DispId(84059652)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
