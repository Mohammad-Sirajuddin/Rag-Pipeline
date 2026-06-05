// Decompiled with JetBrains decompiler
// Type: Inventor.ErrorManager
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The ErrorManager object contains methods and properties to get errors and warnings that occurred during an API call, add to Inventor's errors or to display them.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("7B550B22-4519-43D2-9A9E-5EC0D9FFCCD6")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ErrorManager
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent Application object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that adds a new message at the current level in the message tree.</summary>
  /// <param name="Message">
  ///     <summary>Input String that specifies the error or warning message.</summary>
  /// </param>
  /// <param name="Error">
  ///     <summary>Input Boolean that specifies whether this is an error or a warning. True indicates error.</summary>
  /// </param>
  /// <param name="Reserved">
  ///     <summary>Optional input Variant reserved for future use. Currently unused.</summary>
  /// </param>
  /// <returns />
  [DispId(50420737)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AddMessage([MarshalAs(UnmanagedType.BStr), In] string Message, [In] bool Error, [MarshalAs(UnmanagedType.Struct), In, Optional] object Reserved);

  /// <summary>Property that returns an XML string containing all messages (errors and warnings).</summary>
  [DispId(50420738)]
  string AllMessages { [DispId(50420738), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Method that clears all errors and warnings. This method returns a failure if there are any active message sections (indicated by the IsMessageSectionActive property).</summary>
  /// <returns />
  [DispId(50420739)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Clear();

  /// <summary>Property that returns whether there are any recorded errors.</summary>
  [DispId(50420743)]
  bool HasErrors { [DispId(50420743), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns whether there are any recorded warnings.</summary>
  [DispId(50420744)]
  bool HasWarnings { [DispId(50420744), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns whether there is any message section active.</summary>
  [DispId(50420745)]
  bool IsMessageSectionActive { [DispId(50420745), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the last recorded error/warning message. If there is a tree of errors/warnings, this property returns the most recent leaf error/warning.</summary>
  [DispId(50420740)]
  string LastMessage { [DispId(50420740), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Method that displays the current error/warning or the stack of errors/warnings to the user.</summary>
  /// <param name="Title">
  ///     <summary>Input string that specifies the title of the message dialog. The display name of the product (e.g. 'Autodesk Inventor 2010 ' ') is prefixed to the string automatically.</summary>
  /// </param>
  /// <param name="AllowAccept">
  ///     <summary>Input Boolean that indicates whether the 'Accept' button should be available. This user choice implies that the user would like to continue despite any errors/warnings.</summary>
  /// </param>
  /// <param name="AllowEdit">
  ///     <summary>Input Boolean that indicates whether the 'Edit' button should be available. This user choice implies that implies that the user would like to go back into the command to correct the situation.</summary>
  /// </param>
  /// <returns />
  [DispId(50420741)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  ButtonTypeEnum Show([MarshalAs(UnmanagedType.BStr), In] string Title, [In] bool AllowAccept, [In] bool AllowEdit);

  /// <summary>Method that starts a message section and returns a MessageSection object which can be used to clear, adopt or retain error/warning messages created during the section.</summary>
  /// <returns />
  [DispId(50420742)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  MessageSection StartMessageSection();
}
