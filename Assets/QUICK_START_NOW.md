# ⚡ QUICK START - Make Scene Playable NOW (5 Minutes)

I've already done this for you:
- ✅ Disabled VRTK objects (`[VRTK_SDKManager]` and `[VRTK_Scripts]`)
- ✅ Created basic XR Origin structure  
- ✅ Disabled old Directional Light

## 🎯 DO THESE 3 THINGS TO PLAY NOW:

### 1. Import Starter Assets Sample (60 seconds)

**Window → Package Manager**
1. Select "Packages: In Project"  
2. Click "XR Interaction Toolkit"
3. Click "Samples" tab
4. Find "Starter Assets" → Click **"Import"**

Wait for import to complete (you'll see a folder appear in Project)

### 2. Add Complete XR Rig to Scene (30 seconds)

Delete my incomplete setup:
- Delete `/XR Interaction Manager` GameObject
- Delete `/XR Origin` GameObject

Add the complete one:
1. Navigate to: `Assets/Samples/XR Interaction Toolkit/3.4.0/Starter Assets/Prefabs/`
2. Find prefab: **`XR Origin (XR Rig)`** or **`Complete XR Origin Set Up`**
3. **Drag it into Hierarchy** at root level
4. **Position it at (0, 0, 0)** in Inspector

### 3. Press Play! (10 seconds)

1. Put on your VR headset
2. Make sure SteamVR/Oculus app is running  
3. Press **Play ▶️**

**You should now:**
- See the hospital scene in VR
- See your controller models/hands
- Be able to teleport (if ray interactors are enabled)
- Look around with head tracking

---

## 🎮 To Actually GRAB Objects (Next 2 Minutes)

The XR rig works, but objects still use VRTK. Let's fix ONE object to test:

### Convert Paracetamol Bottle:

1. **Open prefab:** `Assets/SkillsLab/Prefabs/paracetamol.prefab`

2. **In Inspector, find and remove these components:**
   - `VRTK_InteractableObject` (click ⋮ → Remove Component)
   - `Item` script (it depends on VRTK)
   - `MedicineData` (keep this - it's fine)

3. **Add Component:** `XR Grab Interactable`

4. **Configure XR Grab Interactable:**
   - Movement Type: **Velocity Tracking**
   - Throw On Detach: ✅ **Enabled**
   - Throw Smoothing Duration: **0.1**
   - Force Gravity On Detach: ✅ **Enabled**

5. **Verify these exist** (should already be there):
   - ✅ Rigidbody (Mass: 1, Use Gravity: ON, Is Kinematic: OFF)
   - ✅ Box Collider

6. **Save prefab** (Ctrl+S)

### Test Grabbing:

1. **Find the paracetamol bottle** in the scene (should be on WorkTable)
2. **Press Play**
3. **In VR, use grip/grab button on your controller**
4. **Grab the bottle!**

**Grab buttons:**
- Quest: **Grip button** (middle finger trigger)
- Vive: **Grip buttons** (side buttons)
- Index: **Grip button** (squeeze)

---

## ✅ Success Checklist

After following above, you should have:

- [ ] XR Origin (XR Rig) in scene
- [ ] VR headset tracking working (can look around)
- [ ] Controllers visible in VR
- [ ] Can grab the paracetamol bottle with grip button
- [ ] Can throw the bottle

---

## 🚨 Troubleshooting

### "I don't see controllers"
→ Check that Input Actions are assigned in XR Origin prefab
→ Go to each controller → ActionBasedController component → should reference "XRI Default Input Actions"

### "Controllers appear but won't grab anything"
→ Make sure you converted the paracetamol prefab (see above)
→ Check the bottle has `XR Grab Interactable` component
→ Press the **GRIP** button, not trigger

### "Scene is black/no tracking"
→ Edit → Project Settings → XR Plug-in Management
→ Enable ✅ OpenXR
→ Click OpenXR → Add your controller's Interaction Profile

### "Input Actions missing error"
→ You need to import Starter Assets sample (see Step 1 above)

---

## 📋 Next Steps (After Basic Grabbing Works)

Once you can grab ONE object, we'll systematically convert the rest:

1. **Batch convert all medicine prefabs** (I can automate this for you)
2. **Update scripts** that depend on VRTK:
   - `Item.cs` → Use XRI events
   - `PullSyringe.cs` → Use new Input System
   - `Inventory.cs` → Map to new input buttons
   - `Drawer.cs` → Use XRI events
   - `Tablet.cs` → Update pointer logic

3. **Convert snap zones:**
   - `VRTK_SnapDropZone` → `XR Socket Interactor`

4. **Test complex interactions:**
   - Syringe pull/push mechanics
   - Drawer opening system
   - Injection system
   - Tablet UI interaction

---

**Let me know when you get to this point and I'll help with the next phase!**

The key is: Get ONE thing working first (grabbing), then we scale up. 🚀
