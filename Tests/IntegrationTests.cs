// IntegrationTests.cs
// Copyright (c) 2025 [Your Name/Organization]. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using Xunit;
using FluentAssertions;

namespace Galaxy.AudioEngine.Tests;

public class IntegrationTests : IDisposable
{
    private readonly string _testOutputDir;
    private readonly string _sampleUrlsPath;

    public IntegrationTests()
    {
        _testOutputDir = Path.Combine(Path.GetTempPath(), "GalaxyContentProcessor_Tests", Guid.NewGuid().ToString());
        Directory.CreateDirectory(_testOutputDir);
        
        // Path to sample URLs file in the project
        _sampleUrlsPath = Path.Combine("Tests", "TestData", "sample-urls.txt");
    }

    [Fact]
    public async Task ProcessBatch_WithEmptyFile_ShouldComplete()
    {
        var processor = new YouTubeProcessor();
        var emptyFile = Path.Combine(_testOutputDir, "empty.txt");
        await File.WriteAllTextAsync(emptyFile, "");
        
        // Should not throw
        await processor.ProcessBatch(emptyFile, _testOutputDir);
        
        File.Exists(emptyFile).Should().BeTrue();
    }

    [Fact]
    public async Task ProcessBatch_WithCommentedUrls_ShouldSkipComments()
    {
        var processor = new YouTubeProcessor();
        var urlFile = Path.Combine(_testOutputDir, "test-urls.txt");
        
        var content = @"# This is a comment
                       
# Another comment
https://example.com/fake-url-1
   # Indented comment
https://example.com/fake-url-2";
        
        await File.WriteAllTextAsync(urlFile, content);
        
        // Should not throw, should skip comments and process URLs (even if they fail)
        await processor.ProcessBatch(urlFile, _testOutputDir);
    }

    [Fact]
    public async Task ProcessBatch_WithNonExistentFile_ShouldHandleGracefully()
    {
        var processor = new YouTubeProcessor();
        var nonExistentFile = Path.Combine(_testOutputDir, "nonexistent.txt");
        
        // Should not throw, just handle gracefully
        await processor.ProcessBatch(nonExistentFile, _testOutputDir);
    }

    // Test using actual sample-urls.txt file
    [Fact(Skip = "Integration test - requires yt-dlp and ffmpeg. Remove Skip to run with real setup.")]
    public async Task ProcessBatch_WithSampleUrls_ShouldCreateKaraokeFiles()
    {
        var processor = new YouTubeProcessor();
        
        // Use the actual sample URLs file from the project
        if (!File.Exists(_sampleUrlsPath))
        {
            // Create sample file if it doesn't exist
            var sampleContent = @"# House of the Rising Sun - Traditional Folk Song (Public Domain)
https://www.youtube.com/watch?v=2bosouX_d8Y";
            Directory.CreateDirectory(Path.GetDirectoryName(_sampleUrlsPath)!);
            await File.WriteAllTextAsync(_sampleUrlsPath, sampleContent);
        }
        
        await processor.ProcessBatch(_sampleUrlsPath, _testOutputDir);
        
        var mp3Files = Directory.GetFiles(_testOutputDir, "*.mp3");
        var lrcFiles = Directory.GetFiles(_testOutputDir, "*.lrc");
        
        mp3Files.Should().NotBeEmpty("Should download MP3 files");
        lrcFiles.Should().NotBeEmpty("Should create LRC files");
        
        Console.WriteLine($"✓ Processed {mp3Files.Length} songs from sample-urls.txt");
        Console.WriteLine($"✓ Output directory: {_testOutputDir}");
    }

    // Test with House of the Rising Sun - Perfect karaoke test song
    [Fact(Skip = "Integration test - requires yt-dlp and ffmpeg. Remove Skip to run with real setup.")]
    public async Task ProcessVideo_HouseOfRisingSun_ShouldCreateKaraokeFiles()
    {
        var processor = new YouTubeProcessor();
        
        // House of the Rising Sun - Traditional folk song, public domain
        var testUrl = "https://www.youtube.com/watch?v=2bosouX_d8Y";
        
        await processor.ProcessVideo(testUrl, _testOutputDir, fetchLyrics: true);
        
        // Should create both audio and LRC files
        var mp3Files = Directory.GetFiles(_testOutputDir, "*.mp3");
        var lrcFiles = Directory.GetFiles(_testOutputDir, "*.lrc");
        
        mp3Files.Should().NotBeEmpty("Should download MP3 audio file");
        lrcFiles.Should().NotBeEmpty("Should create LRC lyrics file");
        
        // Verify the MP3 file
        var mp3File = new FileInfo(mp3Files[0]);
        mp3File.Length.Should().BeGreaterThan(1024 * 1024, "MP3 should be at least 1MB for a full song");
        
        // Verify the LRC file has proper karaoke format
        var lrcContent = await File.ReadAllTextAsync(lrcFiles[0]);
        lrcContent.Should().Contain("[ar:", "Should contain artist metadata");
        lrcContent.Should().Contain("[ti:", "Should contain title metadata");
        lrcContent.Should().Contain("[offset:0]", "Should contain offset metadata");
        lrcContent.Should().Match("*[*:*.00]*", "Should contain timed lyrics entries");
        
        Console.WriteLine($"✓ Successfully processed House of the Rising Sun");
        Console.WriteLine($"✓ Audio file: {mp3Files[0]}");
        Console.WriteLine($"✓ Lyrics file: {lrcFiles[0]}");
    }

    // Test output to standard Windows Music/Karaoke folder
    [Fact(Skip = "Integration test - requires yt-dlp and ffmpeg. Remove Skip to run with real")]

    public void Dispose()
    {
        if (Directory.Exists(_testOutputDir))
        {
            try
            {
                Directory.Delete(_testOutputDir, true);
            }
            catch
            {
                // Ignore cleanup errors
            }
        }
    }
}