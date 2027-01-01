#include <windows.h>
#include <shlobj.h>
#include <urlmon.h>
#include <wincrypt.h>
#include <hostfxr.h>
#include <string>

using std::wstring;

// The SDK patches these two fields in CreateAppHost and GenerateBundle, respectively.
static volatile char assemblyName[1025] = "c3ab8ff13720e8ad9047dd39466b3c8974e592c2fa383d4a3960714caef0c4f2";
static volatile struct
{
    int64_t offset;
    BYTE signature[32];
} bundle = { 0, {
    0x8b, 0x12, 0x02, 0xb9, 0x6a, 0x61, 0x20, 0x38, 0x72, 0x7b, 0x93, 0x02, 0x14, 0xd7, 0xa0, 0x32,
    0x13, 0xf5, 0xb9, 0xe6, 0xef, 0xae, 0x33, 0x18, 0xee, 0x3b, 0x2d, 0xce, 0x24, 0xb3, 0x6a, 0xae
} };

static int latestPatch(const wstring& directory, const wchar_t* file)
{
    WIN32_FIND_DATAW entry;
    HANDLE search = FindFirstFileW((directory + L"6.0.*").c_str(), &entry);
    if (search == INVALID_HANDLE_VALUE)
        return -1;

    int latest = -1;
    do
    {
        wchar_t* end;
        const wchar_t* number = entry.cFileName + 4;
        int patch = wcstol(number, &end, 10);
        if (end != number && !*end && patch > latest &&
            GetFileAttributesW((directory + entry.cFileName + file).c_str()) != INVALID_FILE_ATTRIBUTES)
            latest = patch;
    } while (FindNextFileW(search, &entry));
    FindClose(search);
    return latest;
}

static hostfxr_main_bundle_startupinfo_fn findRuntime(wstring& root)
{
    wchar_t registered[MAX_PATH] = {};
    DWORD size = sizeof(registered);
    RegGetValueW(HKEY_LOCAL_MACHINE, L"SOFTWARE\\dotnet\\Setup\\InstalledVersions\\x64", L"InstallLocation",
                 RRF_SUBKEY_WOW6432KEY | RRF_RT_REG_SZ | RRF_ZEROONFAILURE, nullptr, registered, &size);

    wchar_t programFiles[MAX_PATH] = {};
    wstring standard;
    if (SUCCEEDED(SHGetFolderPathW(nullptr, CSIDL_PROGRAM_FILES, nullptr, SHGFP_TYPE_CURRENT, programFiles)))
        standard = wstring(programFiles) + L"\\dotnet";
    for (const wchar_t* path : { _wgetenv(L"DOTNET_ROOT_X64"), _wgetenv(L"DOTNET_ROOT"), registered, standard.data() })
    {
        if (!path || !*path)
            continue;

        root = path;
        int desktop = latestPatch(root + L"\\shared\\Microsoft.WindowsDesktop.App\\", L"\\PresentationFramework.dll");
        if (desktop < 0 || latestPatch(root + L"\\shared\\Microsoft.NETCore.App\\", L"\\coreclr.dll") < desktop)
            continue;

        wstring fxr = root + L"\\host\\fxr\\";
        int patch = latestPatch(fxr, L"\\hostfxr.dll");
        if (patch < 0)
            continue;

        fxr += L"6.0." + std::to_wstring(patch) + L"\\hostfxr.dll";
        HMODULE host = LoadLibraryExW(fxr.c_str(), nullptr, LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR | LOAD_LIBRARY_SEARCH_SYSTEM32);
        if (!host)
            continue;

        auto run = reinterpret_cast<hostfxr_main_bundle_startupinfo_fn>(GetProcAddress(host, "hostfxr_main_bundle_startupinfo"));
        if (run)
            return run;
        FreeLibrary(host);
    }
    return nullptr;
}

static bool verifyInstaller(HANDLE file)
{
    // SHA-512 from Microsoft's 6.0.36 release metadata for windowsdesktop-runtime-win-x64.exe.
    const BYTE expected[] = {
        0x86, 0xfa, 0x63, 0x99, 0x7e, 0x7e, 0x0d, 0xc6, 0xf3, 0xbf, 0x60, 0x9e, 0x00, 0x88, 0x03, 0x88,
        0xdc, 0xf8, 0xd9, 0x85, 0xc8, 0xf6, 0x41, 0x7d, 0x07, 0xeb, 0xbb, 0xb1, 0xec, 0xc9, 0x57, 0xbf,
        0x90, 0x21, 0x4c, 0x8f, 0xf9, 0x3f, 0x55, 0x9a, 0x0e, 0x76, 0x2b, 0x56, 0x26, 0xba, 0x8c, 0x56,
        0xc5, 0x81, 0xf4, 0xd5, 0x06, 0xaa, 0x4d, 0xe7, 0x55, 0x5f, 0x97, 0x92, 0xc2, 0xda, 0x25, 0x4d
    };
    LARGE_INTEGER size;
    if (!GetFileSizeEx(file, &size) || size.HighPart != 0)
        return false;

    HANDLE mapping = CreateFileMappingW(file, nullptr, PAGE_READONLY, 0, 0, nullptr);
    if (!mapping)
        return false;
    auto data = static_cast<const BYTE*>(MapViewOfFile(mapping, FILE_MAP_READ, 0, 0, 0));
    CloseHandle(mapping);
    if (!data)
        return false;

    BYTE hash[sizeof(expected)];
    DWORD length = sizeof(hash);
    bool valid = CryptHashCertificate2(L"SHA512", 0, nullptr, data, size.LowPart, hash, &length)
        && length == sizeof(expected) && !memcmp(hash, expected, length);
    UnmapViewOfFile(data);
    return valid;
}

static DWORD installRuntime(bool quiet)
{
    const wchar_t* url = L"https://builds.dotnet.microsoft.com/dotnet/WindowsDesktop/6.0.36/windowsdesktop-runtime-6.0.36-win-x64.exe";
    wchar_t temp[MAX_PATH], folder[MAX_PATH];
    DWORD length = GetTempPathW(MAX_PATH, temp);
    if (!length || length >= MAX_PATH || !GetTempFileNameW(temp, L"Fsh", 0, folder) ||
        !DeleteFileW(folder) || !CreateDirectoryW(folder, nullptr))
        return ERROR_CANNOT_MAKE;

    wstring installer = wstring(folder) + L"\\windowsdesktop-runtime-6.0.36-win-x64.exe";
    HRESULT initialized = CoInitializeEx(nullptr, COINIT_APARTMENTTHREADED);
    IProgressDialog* progress = nullptr;
    if (!quiet && SUCCEEDED(CoCreateInstance(CLSID_ProgressDialog, nullptr, CLSCTX_INPROC_SERVER,
                                             IID_IProgressDialog, reinterpret_cast<void**>(&progress))))
    {
        progress->SetTitle(L"Fishstrap");
        progress->SetLine(1, L"Đang tải .NET Desktop Runtime 6 từ Microsoft…", FALSE, nullptr);
        progress->StartProgressDialog(nullptr, nullptr, PROGDLG_MARQUEEPROGRESS | PROGDLG_NOTIME | PROGDLG_NOCANCEL, nullptr);
    }

    HRESULT download = URLDownloadToFileW(nullptr, url, installer.c_str(), 0, nullptr);
    if (progress)
    {
        progress->StopProgressDialog();
        progress->Release();
    }
    if (SUCCEEDED(initialized))
        CoUninitialize();

    // Keep the verified file locked against replacement until setup exits.
    DWORD result = ERROR_INVALID_DATA;
    HANDLE file = CreateFileW(installer.c_str(), GENERIC_READ, FILE_SHARE_READ, nullptr, OPEN_EXISTING, 0, nullptr);
    if (SUCCEEDED(download) && file != INVALID_HANDLE_VALUE && verifyInstaller(file))
    {
        wstring command = L"\"" + installer + L"\" /install /norestart " + (quiet ? L"/quiet" : L"/passive");
        STARTUPINFOW startup = { sizeof(startup) };
        PROCESS_INFORMATION process;
        if (CreateProcessW(installer.c_str(), command.data(), nullptr, nullptr, FALSE, 0, nullptr, folder, &startup, &process))
        {
            CloseHandle(process.hThread);
            WaitForSingleObject(process.hProcess, INFINITE);
            GetExitCodeProcess(process.hProcess, &result);
            CloseHandle(process.hProcess);
        }
        else
            result = GetLastError();
    }
    if (file != INVALID_HANDLE_VALUE)
        CloseHandle(file);
    DeleteFileW(installer.c_str());
    RemoveDirectoryW(folder);
    return result;
}

int wmain(int argc, wchar_t** argv)
{
    wstring root;
    auto run = findRuntime(root);
    if (!run)
    {
        bool quiet = false;
        for (int i = 1; i < argc; i++)
            quiet |= !wcscmp(argv[i], L"-quiet");

        HANDLE mutex = CreateMutexW(nullptr, FALSE, L"Local\\Fishstrap-DesktopRuntime");
        if (!mutex || WaitForSingleObject(mutex, INFINITE) == WAIT_FAILED)
            return ERROR_INSTALL_ALREADY_RUNNING;

        run = findRuntime(root);
        DWORD result = run ? ERROR_SUCCESS : installRuntime(quiet);
        if (!run && (result == ERROR_SUCCESS || result == ERROR_SUCCESS_REBOOT_REQUIRED))
            run = findRuntime(root);
        ReleaseMutex(mutex);
        CloseHandle(mutex);

        if (!run)
        {
            if (!quiet && result != ERROR_INSTALL_USEREXIT && result != ERROR_CANCELLED)
                MessageBoxW(nullptr, result == ERROR_SUCCESS_REBOOT_REQUIRED
                    ? L"Hãy khởi động lại máy để hoàn tất cài đặt .NET, sau đó mở lại Fishstrap."
                    : L"Không thể tải hoặc cài đặt .NET Desktop Runtime 6 (x64). Hãy kiểm tra kết nối mạng rồi thử lại hoặc cài đặt từ trang web của Microsoft.",
                    L"Fishstrap", MB_OK | MB_ICONERROR);
            return result ? result : ERROR_INSTALL_FAILURE;
        }
    }

    wchar_t executable[32768], assembly[1025];
    DWORD length = GetModuleFileNameW(nullptr, executable, ARRAYSIZE(executable));
    if (!length || length == ARRAYSIZE(executable) ||
        !MultiByteToWideChar(CP_UTF8, 0, const_cast<const char*>(assemblyName), -1, assembly, ARRAYSIZE(assembly)))
        return ERROR_BAD_PATHNAME;

    wstring app = wstring(executable, wcsrchr(executable, L'\\') + 1) + assembly;
    return run(argc, const_cast<const wchar_t**>(argv), executable, root.c_str(), app.c_str(), bundle.offset);
}
