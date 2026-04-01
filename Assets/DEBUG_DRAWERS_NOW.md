# 🔍 DEBUG MODE - Let's Find Out Why Drawers Don't Work

## ✅ I Just Added Debug Tools!

I added **DrawerDebugger** script to help us figure out the problem.

---

## 🎯 DO THIS NOW (2 Minutes):

### Step 1: Open Console (CRITICAL!)
```
Menu → Window → General → Console
OR press Ctrl+Shift+C
```

### Step 2: Press Play ▶️

### Step 3: Walk to a Drawer
```
Use WASD to walk to any table with drawers
```

### Step 4: Look at the Drawer
```
Point your crosshair at the drawer
```

### Step 5: Press G Key (Debug)
```
Press G to see detailed debug info
```

**The Console will show:**
- What objects you're looking at
- If it found a Drawer component
- If the Drawer has errors
- Exactly what's wrong!

### Step 6: Try F Key
```
Press F to test drawer interaction
```

**Console will show:**
- If it found a drawer
- Why it might not work
- Automatic fixes applied!

---

## 🎮 Debug Controls:

```
G Key    = Show what you're looking at (detailed debug)
F Key    = Try to open drawer + auto-fix if possible
T Key    = Test drawer animation directly
```

---

## 📖 What to Look For in Console:

### When You Press G:
```
=== DEBUG RAYCAST (G key) ===
Ray origin: (x, y, z) | Direction: (x, y, z)
Found X objects in raycast
  - Hit: ObjectName at distance: 2.5
    Has Drawer component: True/False
    Has Drawer in parent: True/False
```

**If it says "Has Drawer: True":**
- Great! Drawer exists
- Look for error messages about VRTK

**If it says "Has Drawer: False":**
- The object you're looking at isn't a drawer
- Try looking at different parts of the drawer

### When You Press F:
```
=== F KEY PRESSED ===
Testing drawer interaction...
Found X objects
FOUND DRAWER: DrawerName
NO SimpleDrawerTest component - adding it now!
```

**The script will automatically:**
1. Find the drawer
2. Add SimpleDrawerTest component
3. Toggle it open/close

---

## 🐛 Possible Problems We'll Find:

### Problem 1: VRTK Missing
```
Console: "Error checking IsGrabbable: NullReferenceException"
```
**This means:** Drawer script needs VRTK but you don't have it
**Solution:** We'll use SimpleDrawerTest instead (auto-added with F key!)

### Problem 2: No Drawer Found
```
Console: "NO DRAWER FOUND in raycast"
```
**This means:** You're not looking at a drawer object
**Solution:** Press G to see what you ARE looking at

### Problem 3: Wrong Object
```
Console: "Hit: SomethingElse"
```
**This means:** Raycast hit something else first
**Solution:** Get closer or look at different angle

---

## ✅ Quick Test Sequence:

### Full Debug Test:

1. **Open Console** ✅
2. **Press Play** ✅  
3. **Walk to table**
4. **Look at drawer**
5. **Press G** ← See what you're aiming at
6. **Read Console** ← What does it say?
7. **Press F** ← Try to open + auto-fix
8. **Check if drawer opens**
9. **Press F again** ← Close it

### Alternative - T Key Test:
If F doesn't work, try:
1. Walk right up to drawer (very close)
2. Press **T** key
3. This tests drawer animation directly

---

## 📋 Report Back:

After doing the test above, tell me:

**What happened when you pressed G?**
- Did it find a Drawer?
- Any error messages?

**What happened when you pressed F?**
- Did drawer open?
- What did Console say?

**What happened when you pressed T?**
- Did drawer move?
- Any errors?

---

## 🎯 Common Scenarios:

### Scenario A: G finds drawer, but F doesn't work
**Console shows:**
```
Has Drawer: True
Error checking IsGrabbable: NullReferenceException
```
**Fix:** Press F - it will add SimpleDrawerTest and work!

### Scenario B: G doesn't find drawer
**Console shows:**
```
Found 0 objects in raycast
```
**Fix:** Get closer, try different angle, or the object isn't a drawer

### Scenario C: G finds wrong object
**Console shows:**
```
Hit: TableTop
Has Drawer: False
```
**Fix:** Look at the drawer handle/front, not the table surface

---

## 💡 Tips:

**For Best Results:**
- Stand 1-2 units from drawer
- Look at drawer handle or front face
- Make sure crosshair is on the drawer
- Console window must be open to see messages

**If Nothing Works:**
- Try different drawers (work tables vs cabinets)
- Some might not have Drawer component
- Try clicking directly on drawer (OnMouseDown)

---

## 🎊 What Happens Next:

Based on what Console shows when you press G and F:

**If VRTK error:**
- F key will add SimpleDrawerTest
- Drawer will work immediately
- No VRTK needed!

**If no Drawer found:**
- We'll find actual drawer objects
- Add Drawer component if missing
- Make it work!

**If something else:**
- Debug info will tell us exactly what
- We'll fix it!

---

## 📖 Files Created:

1. **DrawerDebugger.cs** - Debug script (on DesktopPlayer now!)
2. **SimpleDrawerTest.cs** - Backup drawer system (auto-added by F key)
3. **DEBUG_DRAWERS_NOW.md** - This file!

---

**Press Play, open Console, walk to a drawer, press G, then F, and tell me what you see!** 🔍

This will show us EXACTLY why drawers aren't working!
