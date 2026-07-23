# VP Command Center Design Bible v1.4

**Product:** VP Command Center  
**Brand line:** Powered by VisualPinball.net  
**Product state:** CONNECTED  
**Internal product principle:** The operating center for virtual pinball cabinets.

## 1. Mission

VP Command Center makes owning, maintaining, understanding, and improving a virtual pinball cabinet easier. It combines cabinet diagnostics, performance telemetry, game management, media, music, reporting, and guided troubleshooting in one consistent product.

Every proposed feature must answer: **Does this make cabinet ownership easier, faster, clearer, or more enjoyable?**

## 2. Product identity

Every module uses the same identity block:

- VP Command Center
- Powered by VisualPinball.net
- CONNECTED / ATTENTION / ACTION REQUIRED
- Current semantic version

The identity must be visible without competing with the module's primary information.

## 3. Product values

1. **Purpose-built for virtual pinball.** Generic monitoring is not enough.
2. **Beautiful by default.** Each module must look ready for a commercial demo.
3. **Understandable at a glance.** Apply the 3-Second Rule.
4. **Learn as you go.** Hover Help teaches without interrupting the workflow.
5. **Action over information.** Findings should include a useful next step.
6. **Consistent everywhere.** Every module shares the same brand and HUD language.
7. **Confidence over complexity.** The product should reduce uncertainty.

## 4. The 3-Second Rule

Every module must answer these questions within three seconds:

1. What am I looking at?
2. Is everything OK?
3. What should I do next?

If the user cannot answer all three, the module is too complex or the visual hierarchy is wrong.

## 5. Two-layer information model

### Layer 1 - Situation awareness

Mission Control shows large percentages, a short status, and one useful interpretation. Examples:

- GPU 63% - Operating normally
- CPU 24% - Operating normally
- RAM 18% - 11.4 GB used
- FPS 118 - Excellent
- Cabinet Health 98% - Excellent

### Layer 2 - Deep dive

Selecting a Layer 1 card opens the corresponding module with full readings, trends, history, findings, and actions.

## 6. Progressive disclosure

- **Default view:** only the information needed now.
- **Hover:** contextual description and current interpretation.
- **Click:** full module.
- **F1 / Help:** extended education and examples.
- **AI Advisor:** personalized explanation using the user's cabinet data.

## 7. Module architecture

The product is organized into modules rather than unrelated screens:

- Mission Control
- Cabinet Health
- Performance Center
- Game Manager
- Media Center
- Music Manager
- Downloads
- AI Advisor
- Cabinet Reports
- Settings

Each module provides a clear value:

| Module | User value |
|---|---|
| Cabinet Health | Confidence |
| Performance Center | Optimization |
| Game Manager | Organization |
| Media Center | Completeness |
| Music Manager | Entertainment |
| AI Advisor | Knowledge |
| Cabinet Reports | Supportability |

## 8. Standard module layout

Every module must preserve:

1. Shared product identity and CONNECTED state
2. Consistent left navigation
3. Module title and purpose statement
4. Layer 1 overview
5. Layer 2 detail panels
6. One clear primary action
7. Recommended next action
8. A module-specific Quick Actions panel
9. Bottom status messaging
10. Hover Help on every unfamiliar icon, gauge, and action

## 9. Visual language

### Core tokens

| Token | Purpose | Default |
|---|---|---|
| VPBackground | Primary background | #01060B |
| VPPanel | Panel surface | #020B13 |
| VPGlass | Raised translucent surface | #071927 |
| VPPrimary | Cyan interaction accent | #00D9FF |
| VPSecondary | Purple module accent | #C64FFF |
| VPSuccess | Healthy/connected | #48FF65 |
| VPWarning | Attention | #FF9D18 |
| VPCritical | Action required | #FF3C5A |
| VPText | Primary text | #F2FAFF |
| VPMuted | Secondary text | #7898AA |

### Color meaning

- Green: healthy or connected
- Cyan: navigation, information, or active monitoring
- Purple: intelligence, history, or secondary emphasis
- Orange: attention or high utilization
- Red: action required

Colors must retain the same meaning in every module.

## 10. Typography

- Product name and major module headings: condensed, bold, high contrast
- Panel titles: uppercase, medium weight
- Main telemetry: large numeric values
- Explanations: short, readable sentences
- Avoid tiny text and crowded labels
- Numbers must never collide with arcs, borders, or icons

## 11. Spacing and alignment

- Use an 8-pixel base spacing system
- Primary gaps: 16, 24, and 32 pixels
- Minimum internal panel padding: 16 pixels
- Keep numbers centered inside gauges with generous clear space
- Do not overlay live text on static artwork unless the entire panel has been rebuilt as a matching control
- Validate every module at the target 1536 x 1024 reference size and at reduced window sizes

## 12. Gauges and telemetry

Layer 1 gauges show:

- large current value
- percentage where applicable
- one-word or short status
- color-coded condition

Performance percentages:

- 0-69%: comfortable
- 70-89%: busy
- 90-97%: high
- 98-100%: maxed out

Temperature thresholds are hardware-dependent and must be explained by Hover Help rather than implied by utilization colors alone.

## 13. Hover Help standard

Hover Help is a HUD information card, not a plain Windows tooltip.

Each card may include:

- title
- short definition
- current value
- normal / attention / critical guidance
- current interpretation
- click instruction

Example:

**GPU Utilization**  
Current graphics processor workload.  
Current: 63%  
Status: Operating normally  
Click for detailed Performance Center readings.

Hover Help should appear quickly, remain readable, avoid covering the item being explained, and disappear without requiring a click.

## 14. Confidence indicators

Use user-facing confidence language:

- CONNECTED / HEALTHY: operating as expected
- ATTENTION: usable, but review recommended
- ACTION REQUIRED: a problem is preventing or risking functionality

Avoid unexplained technical error codes in primary UI. Technical details belong in Layer 2 or exported reports.

## 16. Primary actions and Quick Actions

### One Primary Action Per Module

Each module must have one visually dominant primary action. It appears once, in the module header or another predictable high-priority location.

Examples:

- Cabinet Health: Run Health Scan
- Performance Center: Start Performance Session or Benchmark
- Game Manager: Save Changes
- Media Center: Scan Missing Media
- Music Manager: Build or Start Playlist

Do not repeat the same primary action elsewhere on the same module.

### Quick Actions Panel

Every module should include a consistent Quick Actions panel containing useful secondary actions. Quick Actions must complement the primary action rather than duplicate it.

Cabinet Health example:

- Scanner & Tools
- Export Health Report
- Backup Database
- View Full History

Quick Actions should:

- use a consistent 2x2 or compact list layout
- include an icon and clear action label
- provide Hover Help
- remain secondary in visual weight
- adapt over time to cabinet state when useful
- avoid destructive actions unless confirmation is provided

## 16. Status bar behavior

The status bar makes the product feel alive and trustworthy. Examples:

- Database connected
- Running health scan
- Health scan complete
- Monitoring GPU
- Backup completed
- Cabinet operating normally

Messages must be factual, short, and time-sensitive.

## 17. Animation

- Animations support comprehension, not decoration
- Use subtle fade, slide, ring fill, and glow pulse
- Avoid constant motion that distracts during cabinet use
- Respect a future Reduce Motion preference
- Critical alerts may pulse briefly, then remain steady

## 18. Accessibility and learnability

- Never rely on color alone
- Pair icons with labels or Hover Help
- Maintain readable contrast
- Support keyboard navigation
- Make important actions large enough for cabinet touch displays
- Provide explanations suitable for first-time cabinet owners

## 19. Versioning and releases

Use semantic versioning:

- PATCH: fixes and visual corrections
- MINOR: new module capability
- MAJOR: commercial milestone or compatibility break

Every release includes:

- downloadable package
- version number
- release notes
- suggested Git commit
- build instructions
- rollback point
- changelog update

## 20. Git workflow

- `master`: stable baseline
- `development`: active integrated work
- `feature/<module>`: isolated module development
- version tags: approved milestones

Commit messages should describe user-visible value, not only file changes.

## 21. Module maturity

- **Prototype:** core concept works
- **Beta:** complete primary workflow and consistent visuals
- **Production:** tested, polished, documented, and commercial quality

Current maturity targets:

| Module | Maturity |
|---|---|
| Mission Control | Production visual baseline |
| Cabinet Health | Beta |
| Performance Center | Planned |
| Game Manager | Prototype |
| Media Center | Planned |
| Music Manager | Planned |
| AI Advisor | Vision |

## 22. Feature decision test

Before building a feature, answer:

1. Does it help manage or enjoy a cabinet?
2. Can the user understand it quickly?
3. Does it fit the design system?
4. Would we proudly demonstrate it?

## 23. North Star

**If someone just bought their first virtual pinball cabinet, could they manage almost everything they need from VP Command Center?**

Every module should make the user feel more confident about their cabinet.


## Revision history

### v1.1

- Added the One Primary Action Per Module rule
- Added the shared Quick Actions panel standard
- Defined that Quick Actions must not duplicate the primary action
- Established Cabinet Health's initial Quick Actions: Scanner & Tools, Export Health Report, Backup Database, and View Full History


## Module naming standard — v1.3

Official module names:

- Dashboard
- Game Manager
- Media Manager
- Music Manager
- Cabinet Health
- Performance
- Tools
- Settings

These names should match familiar PinUP Popper terminology whenever practical.

## Approved logo rule

Every full module must use the approved VisualPinball.net shield logo in its upper-left product identity area.

## Single-home rule

A management feature belongs in one primary module:

- Game and database editing belong in Game Manager.
- Media editing belongs in Media Manager.
- Music organization belongs in Music Manager.
- Performance may select and launch games, but it must not duplicate Game Manager controls.


## Preview Approval Rule

Every visible UI change must follow this sequence:

1. Generate a visual preview.
2. Present the preview to the product owner.
3. Wait for explicit approval.
4. Only then modify or generate production code.

Approved previews become locked visual references. Production implementation must preserve their layout, spacing, typography, navigation, branding, and visual hierarchy unless a later preview is explicitly approved.

## Current Readings Standard

The Current Readings panel displays live telemetry while a performance session is active. It may include CPU load, GPU load, GPU temperature, VRAM, FPS, frame time, VPX memory, system RAM, and elapsed session time. Empty values before monitoring begins are expected.
