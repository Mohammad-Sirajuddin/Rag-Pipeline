// Decompiled with JetBrains decompiler
// Type: Inventor.LanguageTools
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The LanguageTools object provides a means of determining the logical boolean value of iPart/iComponent table strings.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("0420658E-CCD1-4100-BFA1-AD78AA655551")]
[ComImport]
public interface LanguageTools
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent Application object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that returns the logical value of the input iComponent string. For instance, if the input string is 'Include', a value of True is returned. The input string can be in any of the supported localized languages.</summary>
  /// <param name="iComponentString">
  ///     <summary>Return the logical value of this string.</summary>
  /// </param>
  /// <returns />
  [DispId(50415873)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool GetiComponentStringValue([MarshalAs(UnmanagedType.BStr), In] string iComponentString);

  [DispId(50415874)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool _IsValidMasterModelState([MarshalAs(UnmanagedType.BStr), In] string MasterName);

  /// <summary>Method that returns whether the input primary model state string is valid or not. The input primary model state string can be in any language that Inventor supports.</summary>
  /// <param name="PrimaryName">
  ///                 <summary>Input String value that specifies the primary model state string. This string can be in any language that Inventor supports. Below are the valid localized string for primary model state string in different languages:
  /// 
  /// {"en-US", "[Primary]"},
  /// {"ja-JP", "[プライマリ]"},
  /// {"de-DE", "[Primär]"},
  /// {"cs-CZ", "[Primární]"},
  /// {"pl-PL", "[Główny]"},
  /// {"ru-RU", "[Oсновной]"},
  /// {"it-IT", "[Primario]"},
  /// {"fr-FR", "[Principale]"},
  /// {"es-ES", "[Principal]"},
  /// {"pt-BR", "[Principal]"},
  /// {"ko-KR", "[1차]"},
  /// {"zh-CN", "[主要]"},
  /// {"zh-TW", "[主要]"}.</summary>
  ///             </param>
  /// <returns />
  [DispId(50415876)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool IsValidPrimaryModelState([MarshalAs(UnmanagedType.BStr), In] string PrimaryName);

  [DispId(50415875)]
  string _CurrentMasterModelStateString { [DispId(50415875), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Read-only property that returns the primary ModelState string in current language.</summary>
  [DispId(50415877)]
  string CurrentPrimaryModelStateString { [DispId(50415877), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }
}
