# XR Interaction Toolkit Setup Guide - Quick Start

## Step 1: Import XR Interaction Toolkit Starter Assets (2 minutes)

1. **Open Package Manager:**
   - Go to `Window → Package Manager`

2. **Find XR Interaction Toolkit:**
   - In the dropdown at top-left, select "Packages: In Project"
   - Find and click on "XR Interaction Toolkit" in the list

3. **Import Starter Assets:**
   - Click the "Samples" tab
   - Find "Starter Assets"
   - Click "Import" button

   This imports:
   - XRI Default Input Actions (essential!)
   - Complete XR Origin prefabs
   - Controller visuals
   - Example interactables

## Step 2: Use the Complete XR Origin Prefab (1 minute)

1. **Delete what I created** (optional - or keep for reference):
   - In Hierarchy, you can delete `/XR Interaction Manager` and `/XR Origin` I created
   - They're incomplete without Input Actions

2. **Use the pre-made XR Origin:**
   - Navigate to: `Assets/Samples/XR Interaction Toolkit/[version]/Starter Assets/Prefabs/`
   - Find `Complete XR Origin Set Up` or `XR Origin (VR)` prefab
   - Drag it into your scene at position (0, 0, 0)

   **This prefab includes:**
   - XR Interaction Manager
   - XR Origin with Camera
   - Left & Right Controllers with all interactors
   - Input Actions pre-configured
   - Controller models

## Step 3: Configure for Your Headset (30 seconds)

1. **Go to Project Settings:**
   - `Edit → Project Settings → XR Plug-in Management`

2. **Enable OpenXR:**
   - Check ✅ **OpenXR** (if not already enabled)
   - Click on **OpenXR** to expand settings

3. **Add Interaction Profiles:**
   - Click "+ Add Interaction Profile"
   - Add your controller profile:
     - **Oculus Touch Controller Profile** (for Quest/Rift)
     - **HTC Vive Controller Profile** (for Vive)
     - **Valve Index Controller Profile** (for Index)
     - **Microsoft Motion Controller Profile** (for WMR)

## Step 4: Make One Object Grabbable - Test It Works! (2 minutes)

Let's make a medicine bottle grabbable:

1. **Open a prefab:**
   - Go to `/Assets/SkillsLab/Prefabs/`
   - Double-click `paracetamol.prefab` to edit it

2. **Remove VRTK component:**
   - In the root object, find `VRTK_InteractableObject` component
   - Click the ⋮ menu → Remove Component

3. **Add XR Grab Interactable:**
   - Click "Add Component"
   - Search for "XR Grab Interactable"
   - Add it

4. **Configure (defaults are usually fine):**
   - Movement Type: `Velocity Tracking`
   - Throw On Detach: ✅ Enabled
   - Track Position: ✅ Enabled
   - Track Rotation: ✅ Enabled

5. **Save the prefab**

## Step 5: Test in VR! (30 seconds)

1. **Make sure:**
   - VRTK objects are disabled (I already did this: `/[VRTK_SDKManager]` and `/[VRTK_Scripts]`)
   - Your VR headset is connected
   - SteamVR/Oculus app is running

2. **Press Play ▶️**

3. **Put on your headset and:**
   - You should see your hands (controller models)
   - Find the paracetamol bottle in the scene
   - **Grab it with grip button!**

## Step 6: Batch Convert More Objects (5 minutes)

Once ONE object works, convert more:

### Quick Convert Process:
For each prefab in `/Assets/SkillsLab/Prefabs/`:

1. Open prefab
2. Remove `VRTK_InteractableObject`
3. Add `XR Grab Interactable`
4. Save

### Priority List (convert these first):
- ✅ `paracetamol.prefab` (done)
- `Syringe1.5ml.prefab` through `Syringe50ml.prefab`
- `needleAndCap.prefab` and variants
- `MedicineCup.prefab`
- `ampoulePrimperan.prefab`, `ampouleLitican.prefab`, `ampouleDipidolor.prefab`
- `pillBottle.prefab`
- `Badge.prefab`
- `realTablet.prefab`

## Troubleshooting

### "Controllers don't show up"
- Check Input Actions are assigned in XR Origin prefab
- Verify OpenXR is enabled in Project Settings
- Make sure VR headset is detected

### "Can't grab anything"
- Check object has `XR Grab Interactable` component
- Ensure object has Rigidbody (not kinematic)
- Verify object has a Collider

### "No tracking/camera doesn't move"
- Check XR Origin Camera is tagged as "MainCamera"
- Disable old cameras in scene
- Verify OpenXR is active in Project Settings

## What's Next?

After basic grabbing works, we need to:

1. **Convert complex scripts:**
   - `Item.cs` - Switch from VRTK events to XRI events
   - `PullSyringe.cs` - Migrate syringe pull/push to Input System
   - `Inventory.cs` - Remap inventory button to XRI inputs
   - `Tablet.cs` - Update pointer switching logic

2. **Convert snap zones:**
   - Replace `VRTK_SnapDropZone` with `XR Socket Interactor`

3. **Migrate input:**
   - Button presses using new Input System
   - Haptic feedback using XR controller API

Let me know when you get basic grabbing working, and I'll help with the next steps!
