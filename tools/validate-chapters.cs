#!/usr/bin/env -S dotnet --
// validate-chapters.cs: checks every chapter follows the course template.
// .NET 10 file-based app. Used by the course's own Kiro hook (.kiro/hooks/validate-chapters.json).
//
//   dotnet run --file tools/validate-chapters.cs                 # all chapters
//   dotnet run --file tools/validate-chapters.cs -- chapters/04-agent-skills.md
//
// Exit codes: 0 = all good, 1 = problems found, 2 = invalid arguments.

using System.Text.RegularExpressions;

string[] requiredSections =
[
    "## 🎯 What you will learn",
    "## 💡 Why it's important",
    "## 📖 Content",
    "## 🛠️ Try it yourself",
    "## 🧠 Quiz",
    "## ✅ What you've learned",
    "## 🔗 References",
    "## 🌟 The takeaway",
];

var files = args.Length > 0
    ? args.Where(a => a.EndsWith(".md")).ToArray()
    : Directory.GetFiles("chapters", "*.md").Where(f => !Path.GetFileName(f).StartsWith('_')).Order().ToArray();

if (files.Length == 0) { Console.Error.WriteLine("error: no chapter files given or found in ./chapters"); return 2; }

var failures = 0;
foreach (var file in files)
{
    if (Path.GetFileName(file).StartsWith('_')) continue; // templates
    if (!File.Exists(file)) { Console.Error.WriteLine($"error: file not found: {file}"); return 2; }

    var text = File.ReadAllText(file).ReplaceLineEndings("\n");
    var lines = text.Split('\n');
    var problems = new List<string>();

    // 1. Title and metadata (NN = 00–99, or F1/F2/… Foundations)
    if (!Regex.IsMatch(lines[0], @"^# Chapter (?:\d{2}|F\d+): .+"))
        problems.Add("first line must be '# Chapter NN: Title' or '# Chapter FN: Title'");
    if (!text.Contains("> **Level:**") || !text.Contains("**Time:**") || !text.Contains("**Applies to:**"))
        problems.Add("missing metadata line: > **Level:** ... · **Time:** ... · **Applies to:** ...");

    // 2. Required sections, present once and in order
    var positions = requiredSections.Select(s => Array.FindIndex(lines, l => l.TrimEnd() == s)).ToArray();
    for (var i = 0; i < requiredSections.Length; i++)
    {
        if (positions[i] < 0) problems.Add($"missing section '{requiredSections[i]}'");
        else if (lines.Count(l => l.TrimEnd() == requiredSections[i]) > 1) problems.Add($"duplicate section '{requiredSections[i]}'");
    }
    var found = positions.Where(p => p >= 0).ToArray();
    if (!found.SequenceEqual(found.Order())) problems.Add("sections are out of order (see chapters/_TEMPLATE.md)");

    // 3. Section contents
    string Section(int index)
    {
        if (positions[index] < 0) return "";
        var end = index + 1 < positions.Length && positions[index + 1] > positions[index] ? positions[index + 1] : lines.Length;
        return string.Join('\n', lines[(positions[index] + 1)..end]);
    }
    if (Regex.Matches(Section(4), "<details>").Count < 3) problems.Add("quiz needs at least 3 questions with <details> answers");
    if (!Regex.IsMatch(Section(6), @"\]\(https?://")) problems.Add("references must contain at least one web link");
    if (!Section(7).Contains('>')) problems.Add("the takeaway should be a '>' quote");

    // 4. Relative links must point at files that exist
    var dir = Path.GetDirectoryName(Path.GetFullPath(file))!;
    var inCode = false;
    foreach (var line in lines)
    {
        if (line.TrimStart().StartsWith("```")) { inCode = !inCode; continue; }
        if (inCode) continue;
        foreach (Match m in Regex.Matches(line, @"\]\((?!https?://|mailto:|#)([^)\s]+)\)"))
        {
            var target = m.Groups[1].Value.Split('#')[0];
            if (target.Length > 0 && !File.Exists(Path.Combine(dir, target)) && !Directory.Exists(Path.Combine(dir, target)))
                problems.Add($"broken link: {target}");
        }
    }

    if (problems.Count == 0) { Console.WriteLine($"✅ {file}"); continue; }
    failures++;
    Console.WriteLine($"❌ {file}");
    foreach (var p in problems.Distinct()) Console.WriteLine($"   - {p}");
}

Console.WriteLine(failures == 0 ? $"\nAll {files.Length} chapter(s) follow the template." : $"\n{failures} chapter(s) need fixing.");
return failures == 0 ? 0 : 1;
