cmake_minimum_required(VERSION 3.15.0)

set(CMAKE_BUILD_TYPE Debug CACHE STRING "")
project(RealmDotNet)

set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)
set(CMAKE_CXX_EXTENSIONS OFF)
set(CMAKE_CXX_VISIBILITY_PRESET hidden)

if(ANDROID)
  # Optimize for size, and in Release use ThinLTO on top: arm64 went from 3,585,568 to 3,153,816 bytes (.text alone
  # -353 KB). LTO used to make the library larger because it came with -O2; with -Oz it no longer does. CMake's own
  # IPO switch stays off so these flags are the only LTO setting.
  set(CMAKE_INTERPROCEDURAL_OPTIMIZATION OFF)
  STRING(REGEX REPLACE "-O[0-9z]" "-Oz" CMAKE_CXX_FLAGS_RELEASE ${CMAKE_CXX_FLAGS_RELEASE})
  set(CMAKE_C_FLAGS_RELEASE "${CMAKE_C_FLAGS_RELEASE} -flto=thin")
  set(CMAKE_CXX_FLAGS_RELEASE "${CMAKE_CXX_FLAGS_RELEASE} -flto=thin")
  set(CMAKE_SHARED_LINKER_FLAGS_RELEASE "${CMAKE_SHARED_LINKER_FLAGS_RELEASE} -flto=thin")

  set(CMAKE_SHARED_LINKER_FLAGS "${CMAKE_SHARED_LINKER_FLAGS} -Wl,-z,max-page-size=16384")

  # The statically linked libraries (notably the prebuilt OpenSSL, built with default visibility) would otherwise
  # export every symbol they define. Exported symbols are GC roots, so --gc-sections cannot drop the unused OpenSSL
  # code. Only the wrapper's own REALM_EXPORT functions come from object files and stay exported. --icf=all folds
  # identical functions.
  set(CMAKE_SHARED_LINKER_FLAGS "${CMAKE_SHARED_LINKER_FLAGS} -Wl,--exclude-libs,ALL -Wl,--icf=all")

  # Pack the dynamic relocations in Android's compact format (APS2): .rela.dyn goes from about 450 KB to about 64 KB
  # on arm64. The loader understands it from API 23 (Android 6.0), which makes that the library's Android minimum;
  # build/Plugin.Maui.Realm.targets warns (PMREALM002) when an app targets less. RELR would be smaller still but
  # needs API 28.
  set(CMAKE_SHARED_LINKER_FLAGS "${CMAKE_SHARED_LINKER_FLAGS} -Wl,--pack-dyn-relocs=android")
endif()

# Newer Clang (Xcode, Android NDK r29+) rejects the std::is_pod specializations in realm-core's bundled S2
# library (-Winvalid-specialization, an error by default). They are harmless, so that diagnostic is turned off.
include(CheckCXXCompilerFlag)
check_cxx_compiler_flag(-Winvalid-specialization REALM_DOTNET_HAVE_WINVALID_SPECIALIZATION)
if(REALM_DOTNET_HAVE_WINVALID_SPECIALIZATION)
  add_compile_options(-Wno-invalid-specialization)
endif()

option(REALM_DOTNET_BUILD_CORE_FROM_SOURCE "Build Realm Core from source, as opposed to downloading prebuilt binaries" ON)

if(REALM_DOTNET_BUILD_CORE_FROM_SOURCE)
  set(REALM_BUILD_LIB_ONLY ON)
  set(REALM_ENABLE_ASSERTIONS ON CACHE BOOL "Enable release assertions")

  add_subdirectory(realm-core EXCLUDE_FROM_ALL)
endif()

# Build as a .framework instead of .dylib
set(BUILD_APPLE_FRAMEWORK OFF)

if(APPLE)
  set(CMAKE_VISIBILITY_INLINES_HIDDEN TRUE)

  if(CMAKE_SYSTEM_NAME STREQUAL "iOS")
    set(BUILD_APPLE_FRAMEWORK TRUE)
  elseif(CMAKE_SYSTEM_NAME STREQUAL "Darwin")
    set(CMAKE_XCODE_ATTRIBUTE_SDKROOT macosx)
  endif()
elseif(CMAKE_SYSTEM_NAME MATCHES "^Windows")
  add_definitions(/DWIN32_LEAN_AND_MEAN)
  add_compile_options(
    /MP # Enable multi-processor compilation
  )

  # always produce a PDB
  set(CMAKE_CXX_FLAGS_RELEASE "${CMAKE_CXX_FLAGS_RELEASE} /Zi")
  set(CMAKE_SHARED_LINKER_FLAGS_RELEASE "${CMAKE_SHARED_LINKER_FLAGS_RELEASE} /DEBUG /OPT:REF /OPT:ICF")

  if(NOT WINDOWS_STORE)
    set(CMAKE_MSVC_RUNTIME_LIBRARY "MultiThreaded$<$<CONFIG:Debug>:Debug>")
  endif()
endif()

add_subdirectory(src)
