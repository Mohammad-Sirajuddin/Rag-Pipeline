// Decompiled with JetBrains decompiler
// Type: Inventor.ClientNodeResources
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.CustomMarshalers;

#nullable disable
namespace Inventor;

/// <summary>This object is accessible through the . But it is in fact, just the one associated with the Document. In other words, all of the ClientNodeResource objects that are used inside the various BrowserPanes of this Document are to be found here.</summary>
[Guid("9C8B2909-8C33-481E-8CF5-9C269B4E54DC")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface ClientNodeResources : IEnumerable
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  ClientNodeResource this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the specified NodeResource object from the collection.</summary>
  /// <param name="ClientId">
  ///     <summary>String that was specified by the client or AddIn when the resource was created.</summary>
  /// </param>
  /// <param name="Id">
  ///     <summary>Input value that specifies the integer identifier that the client or AddIn had supplied while creating the resource.</summary>
  /// </param>
  /// <returns />
  [DispId(50385922)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ClientNodeResource ItemById([MarshalAs(UnmanagedType.BStr), In] string ClientId, [In] int Id);

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [DispId(50385921)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ClientNodeResource Add([MarshalAs(UnmanagedType.BStr), In] string ClientId, [In] int Id, [ComAliasName("stdole.IPictureDisp"), MarshalAs(UnmanagedType.Interface), In] stdole.IPictureDisp Icon);

  /// <summary>Method which creates new client resource object.</summary>
  /// <param name="ClientId">
  ///     <summary>Input string that uniquely identifies the client. Suggestions are the ‘ProgID’ of the Add-In creating the resource or the its CLSID in a string form, e.g. "{C9A6C580-3817-11D0-BE4E-080036E87B02}", although any unique string is valid.</summary>
  /// </param>
  /// <param name="Id">
  ///     <summary>Input integer identifier that uniquely identifies the resource to the client. This identifier better be unique within the context of this owning document, and within this AddIn. The ClientId and the Id taken together uniquely identify this object.</summary>
  /// </param>
  /// <param name="IconName">
  ///     <summary>Input String value that specifies name of a client icon from ClientResourceMap. If use default node icon an empty string can be provided.</summary>
  /// </param>
  /// <returns />
  [DispId(50385923)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ClientNodeResource AddNodeResource([MarshalAs(UnmanagedType.BStr), In] string ClientId, [In] int Id, [MarshalAs(UnmanagedType.BStr), In] string IconName);
}
