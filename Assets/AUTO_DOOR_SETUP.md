# 🚪 Auto-Opening Doors Setup

## ✅ I Just Created AutoDoorOpener.cs!

This script makes doors **automatically open** when you walk near them!

---

## 🎯 HOW TO ADD TO DOORS (2 Methods):

### Method 1: Add to Each Door Manually (Recommended)

1. **Find a door** in your scene
   - In Hierarchy, search for "door" or look in the hospital area
   - Common names: `DoorMesh`, `Door`, `PatientRoom/Door`, etc.

2. **Select the door GameObject**

3. **In Inspector**, click **"Add Component"**

4. Type: `AutoDoorOpener`

5. Press **Enter**

6. **Configure settings:**
   - **Open Distance:** `2` (door opens when within 2 units)
   - **Open Speed:** `2` (how fast it opens)
   - **Open Direction:** 
     - For doors that swing on Y-axis: `(0, 90, 0)` or `(0, -90, 0)`
     - For sliding doors: Try `(2, 0, 0)` or `(0, 0, 2)`

7. **Test it:**
   - Press Play
   - Walk toward door
   - It should open automatically!

---

### Method 2: Find All Doors and Add Script

Let me help you find doors in your scene. Common locations:

**In Hierarchy, look for:**
- `/hospital/PatientRoom1/DoorMesh`
- `/hospital/PatientRoom2/DoorMesh`
- `/hospital/PatientRoom3/DoorMesh`
- `/hospital/PatientRoom4/DoorMesh`
- `/hospital/VanasRoom/DoorMesh`
- `/hospital/Hallway/Door`

**For each door:**
1. Click on it
2. Add Component → AutoDoorOpener
3. Set Open Distance: 2
4. Adjust Open Direction if needed

---

## 🎯 How It Works:

```
Player walks → Gets within 2 units → Door opens automatically!
Player walks away → Door closes automatically!
```

No button press needed! Just walk close!

---

## 🔧 Adjusting Door Settings:

### Open Distance:
- **1** = Very close (almost touching)
- **2** = Normal (recommended)
- **3** = Far (opens from distance)

### Open Speed:
- **1** = Slow opening
- **2** = Normal (recommended)
- **5** = Fast opening

### Open Direction:

**For Hinged Doors (swinging):**
- `(0, 90, 0)` = Opens right (90° clockwise)
- `(0, -90, 0)` = Opens left (90° counter-clockwise)
- `(0, 180, 0)` = Opens 180° (fully open)

**For Sliding Doors:**
- `(2, 0, 0)` = Slides right
- `(-2, 0, 0)` = Slides left
- `(0, 0, 2)` = Slides forward
- `(0, 0, -2)` = Slides backward

**For Up/Down Doors:**
- `(0, 2, 0)` = Slides up
- `(0, -2, 0)` = Slides down

---

## 🎮 Testing Each Door:

1. **Press Play**
2. **Walk to door**
3. **Stand 2 units away**
4. **Door should start opening!**
5. **Walk away** - door closes

**If door opens wrong direction:**
- Select door
- Change **Open Direction** values
- Try opposite signs (90 → -90)

---

## 📋 Quick Setup for Common Doors:

### Patient Room Doors:
```
1. Find: /hospital/PatientRoom1/DoorMesh
2. Add: AutoDoorOpener
3. Set: Open Distance = 2
4. Set: Open Direction = (0, 90, 0)
5. Test: Walk to door
```

### Hallway Doors:
```
Same as above, but try:
Open Direction = (0, -90, 0) if opens wrong way
```

### Vanas Room Door:
```
1. Find: /hospital/VanasRoom/DoorMesh
2. Add: AutoDoorOpener
3. Set: Open Distance = 2.5
4. Set: Open Direction = (0, 90, 0)
```

---

## 🐛 Troubleshooting:

### "Door doesn't open"
→ Check DesktopPlayer exists in scene
→ Verify Open Distance is set (try 3 for testing)
→ Make sure AutoDoorOpener is on the DOOR object, not wall

### "Door opens wrong direction"
→ Change Open Direction signs
→ Try: (0, 90, 0) vs (0, -90, 0)
→ For sliding: Try different axis (X vs Z)

### "Door opens too slow/fast"
→ Adjust Open Speed value
→ Higher = faster

### "Door opens too early/late"
→ Adjust Open Distance
→ Higher = opens from farther away

### "Door rotates weird"
→ Make sure door pivot point is at hinge
→ Might need to adjust in 3D model
→ Try different Open Direction values

---

## 💡 Pro Tips:

**Finding Door Objects:**
- Use Hierarchy search box: type "door"
- Look for objects with "door" in the name
- Check under room parent objects

**Testing Quickly:**
- Set Open Distance to 5 for testing
- Door opens from far away
- Easy to see if working
- Then set back to 2 for normal gameplay

**Multiple Doors:**
- You can copy/paste the component
- Select door with script
- Ctrl+C to copy component
- Select other door
- Ctrl+V to paste

---

## ✅ Complete Controls Now:

```
MOVEMENT:
  W/A/S/D       Walk
  Mouse         Look
  Shift         Run
  Space         Jump

INTERACTION:
  E             Pick up / Drop
  F             Open drawer (manual)
  Walk near     Open door (automatic!) ✨ NEW!
  Left Click    Use tool / Inject

SYRINGE:
  R (hold)      Fill
  F (hold)      Empty
  Q             Check volume
```

---

## 🎯 Quick Test:

1. **Add AutoDoorOpener to one door**
2. **Press Play**
3. **Walk to that door**
4. **Door opens when you get close!**
5. **Walk away - door closes!**
6. ✅ **Works!**

Then add to other doors!

---

## 🎊 Doors Now:

- ✅ Open automatically when you approach
- ✅ Close automatically when you leave
- ✅ No button press needed
- ✅ Smooth animation
- ✅ Adjustable distance and speed

**Add the script to your doors and test it!** 🚀
