# MyBrowser - Custom Web Browser

A modern, feature-rich web browser built with WPF and WebView2 for Windows.

## Features

- 🌐 Multi-tab browsing with WebView2
- 🔍 Custom search engine with web page indexing
- 📥 **Download Manager** with view, delete, and show in folder capabilities
- 📚 Bookmark management
- 🕒 Browsing history
- 🎨 Multiple theme options
- 🧩 Support for Chrome and Edge extensions
- 💾 Session restoration
- ⚙️ Customizable search engine settings

## Download Manager

The integrated download manager provides:
- **View Downloads**: See all your downloaded files with details
- **Open Files**: Directly open downloaded files
- **Show in Folder**: Locate files in Windows Explorer
- **Delete Downloads**: Remove files and clear download history
- **File Size Display**: Human-readable file sizes
- **Download History**: Persistent download tracking

## Requirements

- Windows 10 or later
- .NET 6.0 or later
- Microsoft Edge WebView2 Runtime

## Building the Application

### Prerequisites

1. Install [Visual Studio 2022](https://visualstudio.microsoft.com/) or later
2. Install .NET 6.0 SDK or later
3. WebView2 Runtime (usually pre-installed on Windows 10/11)

### Build Steps

```bash
# Restore NuGet packages
dotnet restore Browser.csproj

# Build the project
dotnet build Browser.csproj --configuration Release

# Run the application
dotnet run --project Browser.csproj
```

Or open `Browser.csproj` in Visual Studio and press F5 to build and run.

## Deployment Options

### Option 1: Self-Contained Deployment (Recommended)

Create a self-contained executable that includes all dependencies:

```bash
# Windows x64
dotnet publish Browser.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true

# Windows x86
dotnet publish Browser.csproj -c Release -r win-x86 --self-contained true -p:PublishSingleFile=true
```

The output will be in `bin/Release/net6.0-windows/win-x64/publish/` or similar.

### Option 2: ClickOnce Deployment

For automatic updates and easy installation:

1. Open the project in Visual Studio
2. Right-click the project > **Publish**
3. Select **Folder** or **Web Server**
4. Configure ClickOnce settings
5. Click **Publish**

### Option 3: Windows Installer (MSI)

Use tools like:
- [WiX Toolset](https://wixtoolset.org/)
- [Inno Setup](https://jrsoftware.org/isinfo.php)
- [Advanced Installer](https://www.advancedinstaller.com/)

### Option 4: Microsoft Store

Package and distribute through the Microsoft Store:

1. Create a Windows Application Packaging Project
2. Configure app manifest
3. Submit to Microsoft Store

## Note on Render Deployment

**Important**: This is a Windows desktop application (WPF) and cannot be deployed directly to Render or similar web hosting platforms. Render is designed for web applications, APIs, and services.

For web-based deployment, you would need to:
1. Convert the application to a web technology (ASP.NET Core, Blazor, etc.)
2. Use a different architecture (client-server model)

If you need a browser accessible via the web, consider:
- **Remote Desktop Services** (RDS) on Windows Server
- **Azure Virtual Desktop** for cloud-based Windows desktops
- **Citrix** or **VMware Horizon** for virtual desktop infrastructure
- Converting to a **Progressive Web App (PWA)** or **Electron** application

## Distribution

After building, distribute your application by:

1. **Direct Download**: Host the published files on a website
2. **File Sharing**: Use Google Drive, Dropbox, or similar
3. **GitHub Releases**: Upload to GitHub releases
4. **Microsoft Store**: Submit to the store for wider reach

## Project Structure

```
MyBrowser/
├── SimpleBrowser.xaml          # Main window UI
├── SimpleBrowser.xaml.cs       # Main window code-behind
├── DownloadManager.cs          # Download management
├── BookmarkManager.cs          # Bookmark management
├── HistoryManager.cs           # Browsing history
├── SearchEngine.cs             # Custom search engine
├── ThemeManager.cs             # Theme management
├── SessionManager.cs           # Session persistence
├── NewTabPage.html            # New tab page template
└── Browser.csproj             # Project file
```

## Usage

1. **Navigation**: Use the address bar to enter URLs or search terms
2. **Bookmarks**: Click the ★ button to bookmark the current page
3. **Downloads**: Click 📥 to view and manage downloads
4. **History**: Click 🕒 to view browsing history
5. **Settings**: Click ⚙ to configure the search engine
6. **Themes**: Access themes from the new tab page
7. **Extensions**: Install extensions from Chrome Web Store or Edge Add-ons

## Development

To modify and extend the browser:

1. Clone the repository
2. Open `Browser.csproj` in Visual Studio
3. Make your changes
4. Test thoroughly
5. Build and publish

## Troubleshooting

### WebView2 Runtime Missing
If you get errors about WebView2, install the runtime:
- Download from: https://developer.microsoft.com/microsoft-edge/webview2/

### .NET Runtime Missing
Install the .NET Desktop Runtime:
- Download from: https://dotnet.microsoft.com/download

## License

This project is provided as-is for educational and personal use.

## Contributing

Feel free to submit issues and enhancement requests!

## Support

For issues and questions, please create an issue in the repository.
