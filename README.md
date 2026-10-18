# DnD Companion

> The project currently supports the essential minimum I needed for my own sessions. There's still a lot of room for growth and many features to be added (when I have time for that).

A browser-based companion for tabletop D&D sessions designed to help both the Dungeon Master and players manage combat, characters, resources, and session flow from a single place.

## Table of Contents
* [Why another D&D tool?](#why-another-dd-tool)
* [Features](#features)
* [Getting started](#getting-started)
* [Tech Stack](#tech-stack)
* [Architecture](#architecture)
* [Project structure](#project-structure)
* [Roadmap](#roadmap)
* [License](#license)

## Why another D&D tool?

Let's be honest: there are dozens of D&D managers out there. So why build another one?

1. **Practice while job hunting** - I'm currently looking for a job, and this project is a way to keep my C# and Blazor skills sharp while building something I actually use.
2. **The "No-Hole" Policy** - We played with paper sheets, and constant erasing of HP and spell slots eventually created actual holes in the paper. I needed a digital way to track these volatile stats without the overhead of heavy virtual tabletops.
3. **Keeping the Vibe** - I don't want automated maps or complex rulesets that kill the tabletop atmosphere. This tool is meant to be a companion, not a replacement for the physical game.
4. **Flexibility First** - The app is designed to be as flexible as possible. It doesn't lock you into standard D&D rules or mechanics, allowing you to easily use homebrew content and play the way you want.

## Features

### Session management

This is where the magic starts. You don't need a complex server to play with your friends-just one laptop and a local network.

* **LAN-ready** - Run the app on one PC, and everyone in your house or at your table can join from their phones or tablets. You can even host multiple different sessions on the same network simultaneously.
* **Jump right in (Guest access)** - No one likes filling out forms before a game. Players and DMs can start playing immediately as guests.
* **Persistence & Accounts** - Progress is saved automatically. For guests, we use cookies to remember who you are for a while. If you want to make sure your character never disappears, you can register an account.
* **Simple Sync** - Everything stays updated across all devices, so when the DM changes a monster's health, everyone sees it instantly.

### For the Dungeon Master

Everything you need to keep the game moving without drowning in numbers.

**Combat & Party Tracking**

<img src="assets/master_main.png" width="700" alt="Master Dashboard">

*   **Player Vitals** - Keep an eye on everyone’s HP and death saves in real-time. No more asking "How are you feeling?" every five minutes.
*   **Battle Planner** - Pre-plan encounters, quickly spawn monsters, and manage their health. You can move creatures in and out of active combat with one click.
*   **Item Giver** - Send items directly to your players' inventory. Perfect for when they run out of space on paper or when you're handing out a ton of consumables.

**Damage & Healing Tool**

<img src="assets/damage_tool.png" width="400" alt="Damage Tool">

*   **No more mental math** - A dedicated tool for applying damage or healing. No need to manually count those 2x(8d6+5)+resistance=3+6+2+1+5+2.....

**Personal Bestiary**

<img src="assets/bestiary.png" width="700" alt="Bestiary">

*   **Custom Library** - Save your favorite homebrew or standard monsters to your own bestiary. Once saved, they are ready to be dropped into any battle in seconds.

### For the Player

Keep your character in your pocket. The interface is fully responsive, so it looks great (or maybe not that great sometimes) on your phone during a session.

**Live Character Sheet**

<img src="assets/player_main.png" width="200" alt="Player Dashboard">

*   **Real-time Vitals** - Track and change your HP, hit dice, and death saves on the fly. Everything is instantly synced with the DM's screen.
*   **Ability & Spell Tracking** - Manage spell slots, class features, or even custom homebrew stats. You're not limited by rigid rules-add whatever you need to track.
*   **One-click Long Rest** - After a rough fight, restore everything with a single button. No more erasing and rewriting the same numbers until the paper tears.

**Character Profile**

<img src="assets/player_chars.png" width="200" alt="Character Stats">

*   **Core Stats** - Store your less frequently changed data (Strength, Dexterity, Race, Level, etc.) just in case you lose your physical sheet or want a digital backup.

**Inventory Management**

<img src="assets/player_inventory.png" width="200" alt="Inventory">

*   **Infinite Backpack** - If you've run out of space on your paper sheet or it’s turned gray from constant erasing, move your gear here.
*   **Smart Reminders** - Set quantities, write descriptions, and even add links to external websites (like dnd.su) so you never forget what that mysterious artifact actually does.

## Getting started

### Prerequisites

* .NET 8 SDK
* SQLite (usually comes bundled with EF Core)
* Windows (if you want to use the `start-lan.ps1` script)

### Run locally

This method is best for testing purposes or if you only need the DM functionality without sharing the session with other devices.

```bash
git clone https://github.com/CoolLikeGoose/DndCompanion.git
cd DndCompanion
dotnet build
dotnet run --project .\DndCompanion.Web\DndCompanion.Web.csproj
```

The database will be created automatically at `DndCompanion.Web/DnDCompanion.db`.

### Run on LAN

If you want players to connect from their phones/tablets on the same network, use the script. 

> [!IMPORTANT]  
> You must run `dotnet build` at least once before running the script.

The script configures firewall rules and starts the app:

```powershell
.\start-lan.ps1
```

## Tech stack

* **Backend:** .NET 8 (ASP.NET Core Minimal API)
* **Frontend:** Blazor Server + Bootstrap 5
* **DB:** Entity Framework Core + SQLite
* **Real-time:** SignalR (via Blazor Server)
* **Testing:** xUnit + Moq

## Architecture

The project follows **Clean Architecture** principles with logic organized into **Feature-based slices**.

Key points:
* **Feature-driven Application Layer** - instead of bloated services, each action has its own command and handler.
* **Separation of Concerns** - clear boundaries between Domain (entities), Application (use cases), Infrastructure (DB/Repositories), and Web (UI).
* **Repository Pattern** - abstracts data access to keep the business logic clean.
* **Command/Result Pattern** - a simplified CQRS-like approach for handling user actions and their outcomes.
## Project structure

* [DndCompanion.Domain](./DndCompanion.Domain) - entities and business rules.
* [DndCompanion.Application](./DndCompanion.Application) - features and use cases.
* [DndCompanion.Infrastructure](./DndCompanion.Infrastructure) - DB, repositories, and migrations.
* [DndCompanion.Web](./DndCompanion.Web) - Blazor UI and app startup.
* [Tests](./) - `.Tests` folders for each layer.

## Roadmap

* [ ] UI/UX improvements.
* [ ] Improved worklist for bestiary and monsters.
* [ ] Session and character data export.
* [ ] Fast onboarding for new players.
* [ ] Parsing items and monsters from [dnd.su](https://dnd.su), [5e.tools](https://5e.tools/), etc.

> if you have ideas for development or found a bug - open an **Issue**, let's discuss!

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
