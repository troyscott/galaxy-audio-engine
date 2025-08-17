// YouTubeProcessorTests.cs
// Copyright (c) 2025 [Your Name/Organization]. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
using Xunit;
using FluentAssertions;
using System.Reflection;

namespace Galaxy.AudioEngine.Tests;

public class YouTubeProcessorTests
{
    [Fact]
    public void SanitizeFileName_ShouldRemoveInvalidCharacters()
    {
        // Test the private SanitizeFileName method using reflection
        var method = typeof(YouTubeProcessor).GetMethod("SanitizeFileName", 
            BindingFlags.NonPublic | BindingFlags.Static);
        
        var result = (string)method!.Invoke(null, new object[] { "Test<>:\"/\\|?*File" });
        
        result.Should().Be("Test_File");
    }

    [Fact]
    public void SanitizeFileName_WithLongName_ShouldTruncate()
    {
        var method = typeof(YouTubeProcessor).GetMethod("SanitizeFileName", 
            BindingFlags.NonPublic | BindingFlags.Static);
        
        var longName = new string('A', 150);
        var result = (string)method!.Invoke(null, new object[] { longName });
        
        result.Length.Should().BeLessOrEqualTo(100);
    }

    [Fact]
    public void SanitizeFileName_WithNullOrEmpty_ShouldReturnUnknown()
    {
        var method = typeof(YouTubeProcessor).GetMethod("SanitizeFileName", 
            BindingFlags.NonPublic | BindingFlags.Static);
        
        var result1 = (string)method!.Invoke(null, new object[] { "" });
        var result2 = (string)method!.Invoke(null, new object?[] { null });
        
        result1.Should().Be("unknown");
        result2.Should().Be("unknown");
    }

    [Fact]
    public void GenerateLrcTemplate_ShouldCreateProperFormat()
    {
        var processor = new YouTubeProcessor();
        var method = typeof(YouTubeProcessor).GetMethod("GenerateLrcTemplate", 
            BindingFlags.NonPublic | BindingFlags.Instance);
        
        var result = (string)method!.Invoke(processor, new object[] { "Test Song", "Test Artist", 30.0 });
        
        result.Should().Contain("[ar:Test Artist]");
        result.Should().Contain("[ti:Test Song]");
        result.Should().Contain("[offset:0]");
        result.Should().Contain("[00:00.00]Lyrics here...");
        result.Should().Contain("[00:05.00]Lyrics here...");
    }

    [Fact]
    public void ConvertToLrcFormat_WithMultipleLines_ShouldDistributeTime()
    {
        var processor = new YouTubeProcessor();
        var method = typeof(YouTubeProcessor).GetMethod("ConvertToLrcFormat", 
            BindingFlags.NonPublic | BindingFlags.Instance);
        
        var lyrics = "Line 1\nLine 2\nLine 3";
        var result = (string)method!.Invoke(processor, new object[] { lyrics, 60.0 });
        
        result.Should().Contain("[00:00.00]Line 1");
        result.Should().Contain("[00:20.00]Line 2");
        result.Should().Contain("[00:40.00]Line 3");
    }
}