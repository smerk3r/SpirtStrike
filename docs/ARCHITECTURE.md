# SpirtStrike architecture

- **Core** — app paths and shared infrastructure.
- **Models** — settings, player profile, training modes and results.
- **Services** — persistence, localization, logging, audio and training catalog.
- **ViewModels** — presentation state and binding logic.
- **Views / Controls** — windows and reusable WPF components.
- **Themes / Assets** — visual system and brand resources.
- **Localization** — language dictionaries.
- **installer** — Inno Setup configuration.
- **.github/workflows** — Windows CI build and release automation.

The application currently ships a reaction test and visual scan prototype. The extra service and model layers establish a maintainable foundation for expanding training modes without putting all code into MainWindow.xaml.cs.