# Changelog

All notable changes to Daily Tray are listed here, newest first.
Each section is one value of `Version` in [Directory.Build.props](Directory.Build.props).
Numbers in brackets are pull requests; `AB#` numbers are Azure Boards work items.

## 7.0.0

### Added
- Say how many lunches must be without sesame.
- Pilot schools can try the taste of the week.
- The last orders of a school stay on the page, also after a restart.

## 6.0.0

### Added
- A message from the kitchen can appear at the top of the page.

## 5.0.0

### Changed
- Nothing new on the page. Every version now has a number and a kept build.

## 4.0.0

### Changed
- Nothing new on the page. Every change to main is now read and checked first, and every commit is checked on the computer of the developer (#41, #44).

## 3.0.0

### Added
- Hide the dishes that contain an allergen.

## 2.0.0

### Added
- Receive events from GitHub and Azure DevOps ([#18](https://github.com/larkfield-kitchens/daily-tray/pull/18))
- Say what an agent may do alone, AB#629 ([#27](https://github.com/larkfield-kitchens/daily-tray/pull/27))
- Write down the rules for the assistant, AB#631 ([#28](https://github.com/larkfield-kitchens/daily-tray/pull/28))
- Add a menu checker agent and a skill for new dishes, AB#633 ([#29](https://github.com/larkfield-kitchens/daily-tray/pull/29))
- Let Copilot read issues and pull requests, AB#704 ([#34](https://github.com/larkfield-kitchens/daily-tray/pull/34))
- Let Copilot read Azure Boards, AB#708 ([#35](https://github.com/larkfield-kitchens/daily-tray/pull/35))

### Changed
- Stop the agent before it touches the allergen rules, AB#647 ([#30](https://github.com/larkfield-kitchens/daily-tray/pull/30))
- Print the menu on one page ([#36](https://github.com/larkfield-kitchens/daily-tray/pull/36))

## 1.0.0

### Added
- Daily Tray: menus, allergen labels and orders (`2b33241`)
- Add a check for the sesame warning (`634b102`)
- Show which dishes are vegetarian, AB#253 ([#14](https://github.com/larkfield-kitchens/daily-tray/pull/14))

### Changed
- Serve pears, the apples are sold out (`dab35cd`)
- Make the warnings easier to read (`57edfcd`)
- Name the school to open (`6ac772e`)
- Write down where our plan lives ([#10](https://github.com/larkfield-kitchens/daily-tray/pull/10))
- Ask who needs a change ([#6](https://github.com/larkfield-kitchens/daily-tray/pull/6))
- Build and test every change ([#2](https://github.com/larkfield-kitchens/daily-tray/pull/2))
