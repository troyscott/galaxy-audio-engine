# 🎤 Galaxy Karaoke Audio Engine

A .NET desktop application for downloading YouTube videos as high-quality audio files and generating karaoke-compatible LRC (lyrics) files. Perfect for building your personal karaoke library!

## ✨ Features

- 🎵 Download high-quality MP3 audio from YouTube videos
- 🎤 Generate LRC (lyrics) files for karaoke applications
- 📁 Batch processing from URL lists
- 🎯 Automatic file organization in your Music/Karaoke folder
- 🔄 Multiple lyric provider support (planned)
- 🖥️ Cross-platform desktop application

## 🚀 Quick Start

### Prerequisites

1. **.NET 9.0** - Download from [dotnet.microsoft.com](https://dotnet.microsoft.com/download)
2. **yt-dlp.exe** - Download from [yt-dlp releases](https://github.com/yt-dlp/yt-dlp/releases)
3. **ffmpeg.exe** - Download from [ffmpeg.org](https://ffmpeg.org/download.html)

### Installation

1. Clone this repository:
   ```bash
   git clone https://github.com/yourusername/galaxy-audio-engine.git
   cd galaxy-audio-engine
   ```

2. Place `yt-dlp.exe` and `ffmpeg.exe` in the project root directory

3. Build the application:
   ```bash
   dotnet build
   ```

## 📖 Usage

### Download Single Song

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request. For major changes, please open an issue first to discuss what you would like to change.

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## ⚖️ Legal Disclaimer

This tool is intended for personal use and educational purposes. Users are responsible for:
- Respecting YouTube's Terms of Service
- Ensuring they have the right to download content
- Complying with copyright laws in their jurisdiction
- Using downloaded content in accordance with applicable licenses

## 🙏 Acknowledgments

- [yt-dlp](https://github.com/yt-dlp/yt-dlp) - The powerful YouTube downloader
- [FFmpeg](https://ffmpeg.org/) - Multimedia processing framework
- [YoutubeDLSharp](https://github.com/Bluegrams/YoutubeDLSharp) - .NET wrapper for yt-dlp