
# Title
HeatPro



#Samenvatting
HeatPro is een professionele facturatie- en bedrijfsbeheer applicatie ontwikkeld voor een verwarmings- of installatiebedrijf. De applicatie is gebouwd als een Windows desktop applicatie met C# en WPF (Windows Presentation Foundation) en maakt gebruik van een SQL Server database met Entity Framework voor databeheer.
De solution bestaat uit twee projecten: HeatPro_Models bevat alle datamodellen en business logic, waaronder klassen voor aanvragen, facturen, gebruikers, interventietypes en onderhoudsherinneringen. Dit project beheert ook de database migraties via Entity Framework. HeatPro_WPF vormt de gebruikersinterface met verschillende pagina's en schermen.

#taal
C#

#projecten
-HeatPro_Models
-HeatPro_WPF

#Functionaliteiten
-facturatie beheert
-gebruikersbeheer
-Aanvrag en aanvrag beheer

#Packages
HeatPro_WPF

Package	Versie	Beschrijving
-Microsoft.AspNetCore.Identity.EntityFrameworkCore	9.0.10	ASP.NET Core Identity implementatie voor Entity Framework Core
-Microsoft.EntityFrameworkCore.Design	9.0.10	Hulpmiddelen voor EF Core migraties en scaffolding
-Microsoft.EntityFrameworkCore.SqlServer	9.0.10	SQL Server provider voor EF Core
-Microsoft.Extensions.DependencyInjection	9.0.10	Dependency Injection framework voor .NET
-Microsoft.Extensions.Identity.Core	9.0.10	Core componenten van ASP.NET Core Identity

HeatPro_Models

Package	Versie	Beschrijving
-Microsoft.AspNetCore.Identity.EntityFrameworkCore	9.0.10	ASP.NET Core Identity implementatie voor Entity Framework Core
-Microsoft.EntityFrameworkCore	9.0.10	Entity Framework Core ORM
-Microsoft.EntityFrameworkCore.Design	9.0.10	Hulpmiddelen voor EF Core migraties
-Microsoft.EntityFrameworkCore.SqlServer	9.0.10	SQL Server provider voor EF Core
-Microsoft.EntityFrameworkCore.Tools	9.0.10	EF Core CLI tools voor migraties
-Microsoft.Extensions.Configuration.UserSecrets	6.0.1	Beheer van gebruikersgeheimen tijdens ontwikkeling

#Bronnen
- [Agenda-project op GitHub](https://github.com/WaldoHeudens/Agenda)
- [C# Documentatie – Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/csharp/)
- [WPF Documentatie – Microsoft Learn](https://learn.microsoft.com/dotnet/desktop/wpf)
- ChatGPT (OpenAI)
- GitHub Copilot