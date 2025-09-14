# 🔍 Watchman

A cross-platform .NET MAUI Blazor application demonstrating modern mobile development with device integration capabilities, including NFC scanning and web API consumption.

## 📱 Overview

Watchman is a hybrid mobile application built with .NET MAUI and Blazor that showcases:
- **Cross-platform compatibility** (Android, iOS, macOS, Windows)
- **NFC tag scanning** capabilities
- **Web API integration** with sample data services
- **Shared codebase** between mobile and web platforms
- **Modern UI/UX** with responsive design

## 🏗️ Architecture

### Project Structure
```
src/
├── Watchman/                    # Main solution folder
│   ├── Watchman/               # MAUI Blazor Hybrid App
│   │   ├── Platforms/          # Platform-specific code
│   │   │   ├── Android/        # Android implementations
│   │   │   ├── iOS/           # iOS implementations
│   │   │   ├── MacCatalyst/   # macOS implementations
│   │   │   └── Windows/       # Windows implementations
│   │   └── Services/          # Platform-specific services
│   ├── Watchman.Shared/       # Shared Blazor components
│   │   ├── Pages/            # Razor pages/components
│   │   ├── Layout/           # Layout components
│   │   └── Services/         # Shared interfaces
│   └── Watchman.Web/         # Blazor Server Web App
│       └── Services/         # Web-specific services
```

## ✨ Features

### 🏠 **Core Pages**
- **Home** - Welcome page with platform detection
- **Counter** - Interactive counter demo
- **Weather** - Sample weather data display

### 👥 **Data Integration**
- **Users Page** - Fetches and displays user data from JSONPlaceholder API
- HTTP client integration with modern async patterns
- Error handling and loading states

### 📡 **NFC Integration**
- **NFC Scanner** - Real-time NFC tag detection and reading
- Support for NDEF formatted tags
- Displays tag ID, type, content, and technical information
- Cross-platform NFC implementation using Plugin.NFC
- Debug simulation mode for testing without physical tags

## 🚀 Technologies Used

- **.NET 9.0** - Latest .NET framework
- **.NET MAUI** - Cross-platform native application framework
- **Blazor Hybrid** - Web UI in native apps
- **Plugin.NFC** - Cross-platform NFC functionality
- **Bootstrap Icons** - Modern iconography
- **Dependency Injection** - Service-oriented architecture

## 📋 Prerequisites

### Development Environment
- **Visual Studio 2022** (17.8 or later)
- **.NET 9.0 SDK**
- **MAUI Workload** installed

### Platform Requirements
- **Android**: API level 24+ (Android 7.0)
- **iOS**: iOS 15.0+
- **macOS**: macOS 12.0+ (Monterey)
- **Windows**: Windows 10 version 1809+

### NFC Requirements
- **Android**: NFC-enabled device with Android 7.0+
- **iOS**: iPhone 7+ with iOS 15.0+
- **Permissions**: NFC permissions configured in manifests

## 🛠️ Setup & Installation

### 1. Clone the Repository
```bash
git clone https://github.com/amirhrahimi/watch-man.git
cd watch-man
```

### 2. Restore Dependencies
```bash
cd src
dotnet restore Watchman.sln
```

### 3. Build the Solution
```bash
dotnet build Watchman.sln
```

### 4. Run the Application

#### For Web Development:
```bash
cd Watchman/Watchman.Web
dotnet run
```

#### For Mobile Development:
- Open `Watchman.sln` in Visual Studio 2022
- Select target platform (Android/iOS/Windows)
- Press F5 to build and deploy

## 📱 Device Setup for NFC Testing

### Android Setup
1. **Enable Developer Options**:
   - Settings → About Phone → Tap "Build Number" 7 times

2. **Enable USB Debugging**:
   - Settings → Developer Options → USB Debugging

3. **NFC Requirements**:
   - Ensure NFC is enabled in device settings
   - Grant NFC permissions when prompted

### iOS Setup
1. **Developer Account**: Requires Apple Developer account for device deployment
2. **NFC Capability**: Automatically configured in Info.plist
3. **Device**: iPhone 7+ required for NFC functionality

## 🧪 Testing NFC Functionality

### Using Physical NFC Tags
1. Deploy app to NFC-enabled device
2. Navigate to "NFC Scanner" page
3. Tap "Start Scanning"
4. Bring NFC tag close to device

### Using NFC Simulation (Debug)
1. On the NFC Scanner page, tap "Simulate Tag (Debug)"
2. View simulated tag data in the results section

### Using Two Phones
1. Install "NFC Tools" on second phone
2. Create a test NFC tag with custom content
3. Use first phone with Watchman app to scan

## 🔧 Configuration

### NFC Permissions

#### Android (AndroidManifest.xml)
```xml
<uses-permission android:name="android.permission.NFC" />
<uses-feature android:name="android.hardware.nfc" android:required="false" />
```

#### iOS (Info.plist)
```xml
<key>com.apple.developer.nfc.readersession.formats</key>
<array>
    <string>NDEF</string>
    <string>TAG</string>
</array>
```

### API Configuration
The app uses JSONPlaceholder API for demo data:
- Base URL: `https://jsonplaceholder.typicode.com`
- No authentication required
- Rate limiting may apply

## 🐛 Troubleshooting

### Common NFC Issues

**"Failed to start NFC listening: The current activity cannot be detected"**
- Ensure NFC is initialized in MainActivity.cs
- Verify NFC permissions are granted
- Check device NFC settings

**NFC not detected**
- Confirm device has NFC capability
- Ensure NFC is enabled in device settings
- Try different tag positions/distances

### Build Issues

**MAUI Workload Missing**
```bash
dotnet workload install maui
```

**Android SDK Issues**
- Update Android SDK through Visual Studio
- Verify Android platform tools are installed

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- [.NET MAUI Team](https://github.com/dotnet/maui) for the excellent framework
- [Plugin.NFC](https://github.com/franckbour/Plugin.NFC) for cross-platform NFC support
- [JSONPlaceholder](https://jsonplaceholder.typicode.com/) for the free testing API
- [Bootstrap Icons](https://icons.getbootstrap.com/) for beautiful iconography

## 📞 Support

For questions and support:
- Create an [issue](https://github.com/amirhrahimi/watch-man/issues)
- Check the [documentation](https://docs.microsoft.com/en-us/dotnet/maui/)
- Join the [.NET MAUI community](https://discord.gg/dotnet)

---

**Built with ❤️ using .NET MAUI and Blazor**