// Program.cs
// Copyright (c) 2025 [Your Name/Organization]. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.CommandLine;
using Galaxy.AudioEngine;

var rootCommand = new RootCommand("Galaxy Karaoke Content Processor");

var urlArgument = new Argument<string>("url", "YouTube URL");
var outputOption = new Option<string>("--output", () => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyMusic), "Karaoke"), "Output directory");
var lyricsOption = new Option<bool>("--lyrics", () => true, "Attempt to fetch lyrics");

var downloadCommand = new Command("download", "Download and process YouTube content");
downloadCommand.AddArgument(urlArgument);
downloadCommand.AddOption(outputOption);
downloadCommand.AddOption(lyricsOption);

downloadCommand.SetHandler(async (string url, string output, bool lyrics) =>
{
    var processor = new YouTubeProcessor();
    await processor.ProcessVideo(url, output, lyrics);
}, urlArgument, outputOption, lyricsOption);

var fileArgument = new Argument<string>("file", "File containing YouTube URLs");
var batchOutputOption = new Option<string>("--output", () => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyMusic), "Karaoke"), "Output directory");

var batchCommand = new Command("batch", "Process multiple URLs from file");
batchCommand.AddArgument(fileArgument);
batchCommand.AddOption(batchOutputOption);

batchCommand.SetHandler(async (string file, string output) =>
{
    var processor = new YouTubeProcessor();
    await processor.ProcessBatch(file, output);
}, fileArgument, batchOutputOption);

rootCommand.AddCommand(downloadCommand);
rootCommand.AddCommand(batchCommand);

return await rootCommand.InvokeAsync(args);