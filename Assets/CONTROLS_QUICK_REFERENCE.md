# 🎮 Desktop Controls - Quick Reference Card

## ⚡ 30-SECOND SETUP:

1. Select `/DesktopPlayer` → Add **FirstPersonController** script
2. Set Ground Check to `/DesktopPlayer/GroundCheck`
3. Add **PlayerInteraction** script
4. Link UI elements (Crosshair + Text) to PlayerInteraction
5. **Press Play!**

Full instructions: **DESKTOP_CONTROLS_SETUP.md**

---

## 🎯 CONTROLS AT A GLANCE:

```
┌─────────────────────────────────────┐
│         MOVEMENT                    │
├─────────────────────────────────────┤
│  W A S D     - Move                 │
│  Mouse       - Look Around          │
│  Shift       - Run                  │
│  Space       - Jump                 │
│  ESC         - Unlock Mouse         │
└─────────────────────────────────────┘

┌─────────────────────────────────────┐
│         INTERACTION                 │
├─────────────────────────────────────┤
│  E           - Pick Up / Drop       │
│  Left Click  - Use Tool / Inject    │
│  Middle MB   - Inspect Object       │
└─────────────────────────────────────┘

┌─────────────────────────────────────┐
│         SYRINGE (when holding)      │
├─────────────────────────────────────┤
│  R (hold)    - Fill from medicine   │
│  F (hold)    - Empty syringe        │
│  Q           - Check volume         │
│  Left Click  - Inject patient       │
└─────────────────────────────────────┘
```

---

## 📋 WORKFLOW EXAMPLE:

### Prepare Injection:

1. **Walk** to medicine cabinet (WASD)
2. **Look** at drawer (Mouse)
3. **Click** drawer to open
4. **Look** at syringe
5. **Press E** - Pick up syringe
6. **Look** at medicine bottle
7. **Press E** - Pick up bottle
8. **Hold R** - Fill syringe
9. **Press E** - Drop bottle

### Inject Patient:

10. **Walk** to patient bed
11. **Look** at injection zone (arm/leg)
12. **Left Click** - Inject
13. **Press E** - Drop syringe in disposal

---

## 🎓 TIPS:

- **Crosshair turns GREEN** when you can interact
- **Text shows what button to press**
- **Hold Shift** to run between rooms
- **ESC to unlock mouse** if stuck
- **Q on syringe** shows how much medicine

---

## 📁 SCRIPT FILES:

- `FirstPersonController.cs` - Movement & camera
- `PlayerInteraction.cs` - Pick up/drop/use
- `DesktopSyringeController.cs` - Syringe filling
- `DesktopDrawerController.cs` - Open drawers

All in `/Assets/SkillsLab/Scripts/`

---

## 🚨 QUICK FIXES:

**Can't move?**
→ Add FirstPersonController to DesktopPlayer

**Can't look?**
→ Click Game view to lock mouse

**Can't grab?**
→ Add PlayerInteraction to DesktopPlayer

**No UI?**
→ Link Crosshair & Text in PlayerInteraction

---

**FULL SETUP:** `DESKTOP_CONTROLS_SETUP.md`
