Local NuGet package folder for Module 13 (replaces the Global Assembly Cache).

Exercise 1 packs MortgageLib into this folder (Pack command, or: dotnet pack).
Exercise 2 (LoanClient) installs the package from here via the nuget.config
package source "AdvNET Local Feed".

Instructor demo of the provided solution: open Mod13\Solutions\Ex01 and run Pack
first, then open Mod13\Solutions\Ex02.
