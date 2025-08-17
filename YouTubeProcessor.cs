// YouTubeProcessor.cs
// Copyright (c) 2025 [Your Name/Organization]. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using YoutubeDLSharp;
using YoutubeDLSharp.Metadata;
using YoutubeDLSharp.Options;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Text;

namespace Galaxy.AudioEngine;

// Define the lyric provider interface
public interface ILyricProvider
{
    Task<string?> SearchLyrics(string title, string artist);
}

// Placeholder implementations for lyric providers
public class GeniusLyricProvider : ILyricProvider
{
    public async Task<string?> SearchLyrics(string title, string artist)
    {
        // TODO: Implement Genius API integration
        await Task.Delay(100); // Simulate API call
        return null; // Return null for now - implement actual API calls later
    }
}

public class MusixmatchProvider : ILyricProvider
{
    public async Task<string?> SearchLyrics(string title, string artist)
    {
        // TODO: Implement Musixmatch API integration
        await Task.Delay(100); // Simulate API call
        return null; // Return null for now - implement actual API calls later
    }
}

public class AZLyricsProvider : ILyricProvider
{
    public async Task<string?> SearchLyrics(string title, string artist)
    {
        // TODO: Implement AZLyrics scraping (be careful about terms of service)
        await Task.Delay(100); // Simulate API call
        return null; // Return null for now - implement actual scraping later
    }
}

public class YouTubeProcessor
{
    private readonly YoutubeDL _ytdl;

    public YouTubeProcessor()
    {
        _ytdl = new YoutubeDL();
        _ytdl.YoutubeDLPath = "yt-dlp.exe"; // You'll need to distribute this
        _ytdl.FFmpegPath = "ffmpeg.exe";   // And this
    }

    public async Task ProcessVideo(string url, string outputDir, bool fetchLyrics = true)
    {
        Console.WriteLine($"Processing: {url}");
        
        try
        {
            // Ensure output directory exists
            Directory.CreateDirectory(outputDir);
            
            // Get video info first
            var info = await GetVideoInfo(url);
            var sanitizedTitle = SanitizeFileName(info.Title);
            
            Console.WriteLine($"Title: {info.Title}");
            Console.WriteLine($"Duration: {info.Duration}");

            // Download audio
            var audioPath = await DownloadAudio(url, outputDir, sanitizedTitle);
            Console.WriteLine($"✓ Audio saved: {audioPath}");

            // Attempt to get lyrics
            if (fetchLyrics)
            {
                var lrcPath = Path.ChangeExtension(audioPath, ".lrc");
                var success = await TryGetLyrics(info, lrcPath);
                if (success)
                {
                    Console.WriteLine($"✓ Lyrics saved: {lrcPath}");
                }
                else
                {
                    await CreateTemplateLrc(info, lrcPath);
                    Console.WriteLine($"⚠ Created template lyrics: {lrcPath}");
                }
            }

            Console.WriteLine($"✅ Completed: {sanitizedTitle}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error processing {url}: {ex.Message}");
        }
    }

    private async Task<VideoData> GetVideoInfo(string url)
    {
        var res = await _ytdl.RunVideoDataFetch(url);
        if (!res.Success)
            throw new Exception($"Failed to get video info: {string.Join(", ", res.ErrorOutput)}");
        
        return res.Data;
    }

    private async Task<string> DownloadAudio(string url, string outputDir, string filename)
    {
        var outputPath = Path.Combine(outputDir, $"{filename}.%(ext)s");
        
        var options = new OptionSet()
        {
            ExtractAudio = true,
            AudioFormat = AudioConversionFormat.Mp3,
            AudioQuality = 0, // Best quality
            Output = outputPath,
            NoPlaylist = true
        };

        var res = await _ytdl.RunAudioDownload(url, overrideOptions: options);
        if (!res.Success)
            throw new Exception($"Download failed: {string.Join(", ", res.ErrorOutput)}");

        return Path.Combine(outputDir, $"{filename}.mp3");
    }

    private async Task<bool> TryGetLyrics(VideoData info, string lrcPath)
    {
        // Try multiple lyric sources
        var lyricProviders = new ILyricProvider[]
        {
            new GeniusLyricProvider(),
            new MusixmatchProvider(),
            new AZLyricsProvider()
        };

        foreach (var provider in lyricProviders)
        {
            try
            {
                var lyrics = await provider.SearchLyrics(info.Title, info.Uploader);
                if (!string.IsNullOrEmpty(lyrics))
                {
                    var lrcContent = ConvertToLrcFormat(lyrics, info.Duration ?? 0);
                    await File.WriteAllTextAsync(lrcPath, lrcContent);
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠ {provider.GetType().Name} failed: {ex.Message}");
            }
        }

        return false;
    }

    private string ConvertToLrcFormat(string lyrics, double durationSeconds)
    {
        // Simple conversion - split lyrics into lines and distribute over duration
        var lines = lyrics.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        var sb = new StringBuilder();
        
        // Add metadata
        sb.AppendLine("[offset:0]");
        sb.AppendLine();

        if (lines.Length == 0) return sb.ToString();

        var timePerLine = durationSeconds / lines.Length;
        
        for (int i = 0; i < lines.Length; i++)
        {
            var time = TimeSpan.FromSeconds(i * timePerLine);
            sb.AppendLine($"[{time.Minutes:D2}:{time.Seconds:D2}.{time.Milliseconds / 10:D2}]{lines[i].Trim()}");
        }

        return sb.ToString();
    }

    private async Task CreateTemplateLrc(VideoData info, string lrcPath)
    {
        var duration = info.Duration ?? 180; // Default 3 minutes if unknown
        var template = GenerateLrcTemplate(info.Title, info.Uploader, duration);
        await File.WriteAllTextAsync(lrcPath, template);
    }

    private string GenerateLrcTemplate(string title, string artist, double durationSeconds)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"[ar:{artist}]");
        sb.AppendLine($"[ti:{title}]");
        sb.AppendLine("[offset:0]");
        sb.AppendLine();

        // Generate time markers every 5 seconds for editing
        for (int seconds = 0; seconds < durationSeconds; seconds += 5)
        {
            var time = TimeSpan.FromSeconds(seconds);
            sb.AppendLine($"[{time.Minutes:D2}:{time.Seconds:D2}.00]Lyrics here...");
        }

        return sb.ToString();
    }

    public async Task ProcessBatch(string urlFile, string outputDir)
    {
        if (!File.Exists(urlFile))
        {
            Console.WriteLine($"❌ File not found: {urlFile}");
            return;
        }

        var urls = await File.ReadAllLinesAsync(urlFile);
        var processed = 0;
        var failed = 0;

        foreach (var url in urls)
        {
            if (string.IsNullOrWhiteSpace(url) || url.StartsWith("#"))
                continue;

            try
            {
                await ProcessVideo(url.Trim(), outputDir);
                processed++;
            }
            catch
            {
                failed++;
            }
        }

        Console.WriteLine($"\n✅ Batch complete: {processed} success, {failed} failed");
    }

    private static string SanitizeFileName(string fileName)
    {
        if (string.IsNullOrEmpty(fileName)) return "unknown";
        
        var invalid = Path.GetInvalidFileNameChars();
        var sanitized = string.Join("_", fileName.Split(invalid, StringSplitOptions.RemoveEmptyEntries));
        return sanitized.Length > 100 ? sanitized.Substring(0, 100) : sanitized;
    }
}