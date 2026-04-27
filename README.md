# Password Manager Desktop

Full-featured desktop application in VB.NET (Windows Forms) for managing passwords and client records.

## Features
- Secure login system
- Password vault with categories and sub-categories
- Client management module
- Statistics dashboard
- Crystal Reports integration for generated reports
- Real-time status bar (date/time, user, DB connection)
- Configurable database connection (ODBC)

## Tech Stack
![VB.NET](https://img.shields.io/badge/VB.NET-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows_Forms-0078D6?style=flat-square&logo=windows&logoColor=white)
![ODBC](https://img.shields.io/badge/ODBC-003B57?style=flat-square&logo=databricks&logoColor=white)

## Architecture
| Form | Purpose |
|---|---|
| `frmLogin` | User authentication |
| `frmMain` | Main navigation shell |
| `frmGesPass` | Password vault |
| `frmClassificacoes` | Category management |
| `frmEstatisticas` | Statistics dashboard |
| `frmRelatorios` | Crystal Reports viewer |
| `frmConfigDB` | Database configuration |

## How to Run
1. Open `password-manager.sln` in Visual Studio
2. Configure your ODBC connection in Settings
3. Press F5

## Author
André Pereira · [github.com/ManoDre-27](https://github.com/ManoDre-27)
