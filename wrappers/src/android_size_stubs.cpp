// Android only: definitions that keep large, diagnostics-only parts of the statically linked C++ runtime out of
// librealm-wrappers.so. The linker pulls an archive member only for a symbol nothing else defines, so defining the
// symbol here leaves the member, and everything it drags in, out of the library.

#include <cstddef>

// libc++abi's demangler is about 111 KB of code on arm64. Its only users are diagnostics: the default terminate handler
// (the type of an uncaught exception, written to the log before abort) and realm::util::demangle (the type in "Caught
// std::exception of type X" errors). Status -2 means "not a valid mangled name", so both fall back to the mangled name,
// for example St12out_of_range instead of std::out_of_range.
extern "C" char* __cxa_demangle(const char*, char*, std::size_t*, int* status)
{
    if (status) {
        *status = -2;
    }
    return nullptr;
}
