# KeyQuilibrium

KeyQuilibrium is an ambicious C# project designed for owners of mechanical keyboards with swappable switches.
It *should* (eventually) allow anyone to track usage of individual switches (or also the keys) and not only provide cool statistics, but mainly help balance the wear of the
switches by suggesting which ones to swap from time to time.

## What will make this project amazing?

The main goal of this project is to track the ware of the physical switches on any keyboard. But each keyboard is (slightly) different, have different layouts, fewer or more keys
and so on. Also, simply assigning a switch to a key might not be the best idea, if somebody would use multiple layouts in the OS.
This app will take all of this and much more into account to acomodate as many special keyboard users as possible.

## Currently implemented features

- Terrible Keylogger that shows currently released keys (wow)

That is it for now. This is just a starting point, but I hope to make it a great project in the future.

## Planned features

- Track usage of individual switches
- Save usage in a database
- Create custom layout based exactly on your keyboard
- Possibility to "unpack" keystrokes that appear as a single key to the system, that are actually a key combination on smaller keyboards (e.g. Fn combos)
- Possibility to "pack" user-defined key combinations that acutually originate from a single or different key(s) (e.g. turn on/off touchpad button on laptops or the awful "copilot" key)
- Suggestion of which switches to swap
- Support for multiple keyboards
- Awesome UI to display statistics
- Layout editor
- Database export/import
- Support other OS than Windows
