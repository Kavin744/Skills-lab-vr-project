# 🚪 Door & Drawer Controls Guide

## ✅ SETUP COMPLETE!

I just created **DesktopClickInteract.cs** script for you!

---

## 🎯 NOW ADD IT TO YOUR PLAYER:

### Quick Setup (30 seconds):

1. **In Hierarchy**, click **`DesktopPlayer`**

2. **In Inspector**, click **"Add Component"**

3. Type: `DesktopClickInteract`

4. Press **Enter** to add it

5. **You'll see:**
   ```
   Desktop Click Interact (Script)
   └─ Interaction Range: 3
   ```

6. ✅ Done!

---

## 🎮 HOW TO USE:

### Opening/Closing Drawers:

```
1. Walk up to a drawer (WASD)
2. Point crosshair at drawer
3. Press F key
4. Drawer opens!
5. Press F again - drawer closes!
```

### If Drawer is Locked:

```
Console shows: "Drawer is locked! You need to scan your badge..."

To unlock:
1. Find the Badge (usually on a table)
2. Pick it up (E key)
3. Walk to cabinet with card scanner
4. Get close to scanner
5. Drawers unlock!
6. Now press F to open drawers
```

### Opening Doors:

```
1. Walk to door
2. Point at door
3. Press F key
4. Door interaction (depends on door type)
```

---

## 🎯 Complete Controls:

```
┌─────────────────────────────────────┐
│  MOVEMENT                           │
├─────────────────────────────────────┤
│  W/A/S/D      Move                  │
│  Mouse        Look Around           │
│  Shift        Run                   │
│  Space        Jump                  │
│  ESC          Unlock Mouse          │
└─────────────────────────────────────┘

┌─────────────────────────────────────┐
│  INTERACTION                        │
├─────────────────────────────────────┤
│  E            Pick Up / Drop Items  │
│  F            Open/Close Drawers    │ ← NEW!
│  F            Open Doors            │ ← NEW!
│  Left Click   Use Tool / Inject     │
└─────────────────────────────────────┘

┌─────────────────────────────────────┐
│  SYRINGE (when holding)             │
├─────────────────────────────────────┤
│  R (hold)     Fill from medicine    │
│  F (hold)     Empty syringe         │
│  Q            Check volume          │
└─────────────────────────────────────┘
```

---

## 📍 Where to Find Drawers:

### In Your Scene:

**WorkTable Areas:**
- Small drawers on work tables
- Usually unlocked

**Blue Vanas Cabinets:**
- Large drawers in Vanas room
- Require badge to unlock

**Gray Vanas Cabinets:**
- Medicine storage
- Need badge scan first

**Night Desk:**
- Drawers in hallway area

---

## 🔓 Unlocking Cabinets:

### Finding the Badge:

1. Look on tables in rooms
2. Badge object should be visible
3. Walk to it
4. Press **E** to pick up

### Using the Badge:

1. Hold badge (picked up)
2. Walk to Vanas cabinet
3. Look for **card scanner** (usually on front)
4. Get close to scanner
5. Drawers unlock automatically!
6. Now you can press **F** to open drawers

---

## 🎯 Testing Steps:

1. **Press Play ▶️**

2. **Test with WorkTable drawer:**
   - Walk to work table
   - Find small drawer
   - Press **F** while looking at it
   - Should open/close!

3. **Test with Vanas cabinet:**
   - Walk to Vanas room
   - Try pressing **F** on drawer
   - Should say "locked!"
   - Find badge first
   - Unlock cabinet
   - Try **F** again - opens!

---

## 🐛 Troubleshooting:

### "F key doesn't work"
→ Make sure DesktopClickInteract script is on DesktopPlayer
→ Check Interaction Range is set (default: 3)
→ Console should show messages when pressing F

### "Drawer says locked"
→ Normal! You need to scan badge first
→ Find Badge object in scene
→ Take it to cabinet scanner

### "Nothing happens when pressing F"
→ Make sure crosshair is pointing at drawer
→ Try getting closer (within 3 units)
→ Check Console for error messages

### "Can't tell if looking at drawer"
→ Look for drawer handle/front
→ Try different angles
→ Get closer

---

## 💡 Pro Tips:

**For Drawers:**
- Point at the **drawer front** or **handle**
- Don't stand too far away (max 3 units)
- Some drawers slide out, others might open differently

**For Locked Cabinets:**
- Badge is reusable - keep it!
- Once cabinet is unlocked, all its drawers open
- You might need to unlock each cabinet separately

**For Doors:**
- Some doors auto-open (trigger-based)
- Some need F key press
- Some might be locked (need key/badge)

---

## ✅ Setup Checklist:

- [ ] DesktopClickInteract.cs script created (done!)
- [ ] Script added to DesktopPlayer
- [ ] Interaction Range set to 3
- [ ] Tested F key on a drawer
- [ ] Found badge object
- [ ] Unlocked a cabinet
- [ ] Opened locked drawers
- [ ] **Everything works!** 🎉

---

## 🎊 You Now Have:

✅ Desktop FPS movement (WASD + Mouse)
✅ Visible animated hands
✅ Pick up items (E)
✅ Open/close drawers (F)
✅ Open doors (F)
✅ Use syringes (R/F/Q)
✅ Inject patients (Left Click)
✅ Complete medical training game!

---

**Add the script to DesktopPlayer and you're all set!**

Press **F** at drawers to test! 🚀
