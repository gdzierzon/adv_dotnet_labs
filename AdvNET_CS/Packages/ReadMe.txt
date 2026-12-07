AdvNET offline NuGet packages (.NET 10 labs)
=============================================

This folder is a local NuGet package source. It holds every package the labs need
(120 package versions, about 128 MB), so the labs build without internet access.

It is used through C:\AdvNET_CS\nuget.config, which applies to every project stored
under C:\AdvNET_CS (including the ModNN\MyWork folders). That file removes all other
package sources (nuget.org included) and adds:
  - "AdvNET Offline Packages" = this folder
  - "AdvNET Local Feed"       = C:\AdvNET_CS\LocalFeed (Module 13 MortgageLib)

Main packages (dependencies are included):
  Microsoft.Data.SqlClient 7.1.2                       Modules 6, 7, 15
  Microsoft.EntityFrameworkCore.SqlServer/Tools 10.0.15 Modules 7, 9
  CoreWCF.Primitives / CoreWCF.Http 1.9.1               Modules 11, 15
  System.ServiceModel.Http / Primitives 10.1.0          Modules 11, 15 (client)
  System.ServiceModel.NetTcp / Federation 10.1.0,
  System.ServiceModel.Duplex / Security 6.0.0           in case the WCF Web Service dialog adds them

Important: create lab projects under C:\AdvNET_CS (for example ModNN\MyWork). Projects
created elsewhere (e.g. the default source\repos folder) do not see this folder.

To use nuget.org again for the labs, delete C:\AdvNET_CS\nuget.config.
Built and tested offline on 2026-11-23 (all 47 solutions restored from an empty cache).
