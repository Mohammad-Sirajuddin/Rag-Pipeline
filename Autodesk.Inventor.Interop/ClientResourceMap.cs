// Decompiled with JetBrains decompiler
// Type: Inventor.ClientResourceMap
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Object that stores client resource ids with theme related icons.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("6F657B01-244D-4CB7-B171-D4B381749E6B")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ClientResourceMap
{
  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Represents a ClientResourceMaps collection Object.</summary>
  /// <param name="IconData">
  ///     <summary>Input NameValueMap that specifies the icon data. The data includes a batch of icon info as below: Name = A unique string in this NameValueMap to indicate the name of an icon. This name is also used for browser node definition to specify a client icon. Value = IPictureDisp object that indicate an icon of 16 pixels wide and 16 pixels high.</summary>
  /// </param>
  /// <param name="Theme">
  ///     <summary>Input String value that indicates a Theme name.</summary>
  /// </param>
  /// <param name="AsDefault">
  ///     <summary>Optional  input Boolean value that specifies whether this icon data will be used as default icons for other Theme if no icon data is set for that Theme.</summary>
  /// </param>
  /// <returns />
  [DispId(50467585)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetBrowserIconData([MarshalAs(UnmanagedType.Interface), In] NameValueMap IconData, [MarshalAs(UnmanagedType.BStr), In] string Theme, [MarshalAs(UnmanagedType.Struct), In, Optional] object AsDefault);

  /// <summary>Represents a ClientResourceMaps collection Object.</summary>
  [DispId(50467587)]
  string ClientId { [DispId(50467587), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Represents a ClientResourceMaps collection Object.</summary>
  /// <returns />
  [DispId(50467589)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Represents a ClientResourceMaps collection Object.</summary>
  [DispId(50467588)]
  int Id { [DispId(50467588), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Represents a ClientResourceMaps collection Object.</summary>
  [DispId(50467590)]
  string Description { [DispId(50467590), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50467590), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  Inventor.Application Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
