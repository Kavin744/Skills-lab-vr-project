# 🎮 START HERE - Desktop FPS Controls

## ✅ I've Already Done:

- ✅ Created **DesktopPlayer** in scene
- ✅ Created **PlayerCamera** with Camera component
- ✅ Created **PlayerUI** canvas
- ✅ Created all control scripts
- ✅ Disabled VR systems

## 🎯 YOU DO THIS (Takes 3 Minutes):

---

### ⏱️ STEP 1: Add Controller Script (60 seconds)

1. **In Hierarchy**, click **`DesktopPlayer`**

2. **In Inspector**, click **"Add Component"**

3. Type: **`FirstPersonController`**

4. Click it to add

5. **You'll see these fields:**
   ```
   Walk Speed: 3
   Run Speed: 6
   Jump Force: 5
   Gravity: -9.81
   Mouse Sensitivity: 2
   Max Look Angle: 80
   ❌ Ground Check: None        ← FIX THIS
   Ground Distance: 0.4
   Ground Mask: Nothing          ← FIX THIS
   ```

6. **Fix Ground Check:**
   - Click the ⊙ circle next to "Ground Check"
   - Select **`GroundCheck`** from list
   - OR drag `/DesktopPlayer/GroundCheck` from Hierarchy into field

7. **Fix Ground Mask:**
   - Click "Nothing" dropdown
   - Select **"Everything"** or **"Default"**

---

### ⏱️ STEP 2: Add Interaction Script (60 seconds)

1. **Still on `DesktopPlayer`**, click **"Add Component"** again

2. Type: **`PlayerInteraction`**

3. Click it to add

4. **You'll see these fields:**
   ```
   Interaction Distance: 2.5
   Interactable Layer: Everything
   ❌ Hand Position: None         ← Auto-created, ignore
   ❌ Interaction Text: None      ← FIX THIS
   ❌ Crosshair: None             ← FIX THIS
   ```

5. **Fix Interaction Text:**
   - In Hierarchy, expand **`PlayerUI`**
   - Click and **drag `InteractionText`** into the field
   - OR click ⊙ and select it

6. **Fix Crosshair:**
   - **Drag `/PlayerUI/Crosshair`** into this field
   - OR click ⊙ and select it

---

### ⏱️ STEP 3: Setup Crosshair (30 seconds)

1. **In Hierarchy**, click **`PlayerUI/Crosshair`**

2. **In Inspector**, click **"Add Component"**

3. Type: **`Image`** (under UI)

4. Click **UI → Image**

5. **Configure it:**
   - Color: **White** (255, 255, 255, 255)
   - In **Rect Transform**:
     - Anchor Preset: **Click middle-center** (center of screen)
     - Width: **20**
     - Height: **20**
     - Pos X: **0**
     - Pos Y: **0**

---

### ⏱️ STEP 4: Setup Interaction Text (30 seconds)

1. **In Hierarchy**, click **`PlayerUI/InteractionText`**

2. **In Inspector**, click **"Add Component"**

3. Type: **`Text`** (or TextMeshPro if you prefer)

4. Click **UI → Text - TextMeshPro** (or Legacy Text)

5. **If TextMeshPro Importer appears**, click **"Import TMP Essentials"**

6. **Configure text:**
   - Font Size: **24**
   - Color: **White**
   - Alignment: **Center** (horizontally and vertically)
   - In **Rect Transform**:
     - Anchor Preset: **Click bottom-center**
     - Width: **400**
     - Height: **100**
     - Pos X: **0**
     - Pos Y: **100** (above bottom)

---

### ⏱️ STEP 5: Final Check (10 seconds)

**Make sure these are DISABLED (unchecked):**

In Hierarchy, find and uncheck:
- [ ] `/[VRTK_SDKManager]` ✅ (already done)
- [ ] `/[VRTK_Scripts]` ✅ (already done)
- [ ] `/XR Origin` (if exists)
- [ ] `/Directional Light` ✅ (already done)

Only **ONE camera should be active**: `/DesktopPlayer/PlayerCamera`

---

## 🎮 PRESS PLAY! ▶️

### What Should Happen:

1. **Click the Game view** to lock mouse
2. **Move mouse** - camera should look around
3. **Press W** - you should walk forward
4. **Walk to a table with objects**
5. **Look at paracetamol bottle**
6. **Crosshair turns GREEN**
7. **Text appears: "[E] Pick up paracetamol"**
8. **Press E** - bottle jumps to your hand
9. **Press E again** - bottle drops

### 🎉 SUCCESS!

If you can do the above, **IT WORKS!**

---

## 🐛 If Something Doesn't Work:

### "I can't move"
→ Check FirstPersonController is on DesktopPlayer
→ Check Ground Check is assigned
→ Check Ground Mask is set

### "Mouse won't work"
→ Click inside the Game view window
→ Check FirstPersonController is added

### "No crosshair"
→ Check Image component is on Crosshair
→ Check crosshair color is White (not black)
→ Check Canvas is enabled

### "No text appears when looking at objects"
→ Check InteractionText has Text/TextMeshPro component
→ Check it's linked in PlayerInteraction
→ Try picking up object anyway with E

### "E doesn't pick up anything"
→ Check objects have Rigidbody component
→ Check Rigidbody is NOT kinematic
→ Check PlayerInteraction script is on DesktopPlayer

---

## 🎯 CONTROLS REMINDER:

```
W/A/S/D        Move
Mouse          Look
Shift          Run
Space          Jump
E              Pick Up / Drop
Left Click     Use / Inject
ESC            Unlock Mouse
```

---

## 📋 WHAT'S NEXT:

Once basic movement and picking up works:

1. **Test with syringes** - Add DesktopSyringeController script to syringe prefabs
2. **Test injection** - Walk to patient, click to inject
3. **Add more interactables** - Tag objects as you need them
4. **Improve UI** - Add inventory, health bars, task lists

---

## 📁 Reference Files:

- **Full Guide:** `/Assets/DESKTOP_CONTROLS_SETUP.md`
- **Quick Reference:** `/Assets/CONTROLS_QUICK_REFERENCE.md`
- **Scripts:** `/Assets/SkillsLab/Scripts/` folder

---

## ✅ CHECKLIST:

- [ ] FirstPersonController added to DesktopPlayer
- [ ] Ground Check assigned
- [ ] Ground Mask set to Everything/Default
- [ ] PlayerInteraction added to DesktopPlayer
- [ ] InteractionText linked
- [ ] Crosshair linked
- [ ] Crosshair has Image component
- [ ] InteractionText has Text component
- [ ] VR systems disabled
- [ ] Press Play
- [ ] Can move and look
- [ ] Can pick up objects
- [ ] **🎉 IT WORKS!**

---

**GO TO STEP 1 ABOVE AND START! Takes only 3 minutes!**
