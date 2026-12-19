using System;
using System.Collections.Generic;
namespace TodoListApp;
public sealed class CommandParser {
 private readonly Dictionary<string,Func<string,ICommand>> factories;
 public CommandParser(Dictionary<string,Func<string,ICommand>> f){factories=f;}
 public ICommand? Parse(string input){if(string.IsNullOrWhiteSpace(input))return null;string s=input.Trim();int i=s.IndexOfAny(new[]{' ','\t'});string name=i<0?s:s[..i];string args=i<0?"":s[(i+1)..].Trim();return factories.TryGetValue(name.ToLowerInvariant(),out var f)?f(args):null;}
 public static (string First,string Rest) SplitFirst(string s){int i=s.Trim().IndexOfAny(new[]{' ','\t'});s=s.Trim();return i<0?(s,""): (s[..i],s[(i+1)..].Trim());}
 public static string Unquote(string s){s=s.Trim();return s.Length>=2&&s[0]=='"'&&s[^1]=='"'?s[1..^1].Replace("\\\"","\""):s;}
}