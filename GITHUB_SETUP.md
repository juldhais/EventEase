# GitHub Repository Setup Guide
## How to Upload EventEase to GitHub

---

## Option 1: Using Git Command Line

### Step 1: Install Git
- Download from: https://git-scm.com/downloads
- Install with default settings
- Verify installation: Open terminal and type `git --version`

### Step 2: Create GitHub Repository
1. Go to https://github.com
2. Log in to your account
3. Click the **+** icon in top right > **New repository**
4. Repository settings:
   - **Name**: `EventEase`
   - **Description**: "Blazor web application for corporate and social event management"
   - **Visibility**: Public or Private (your choice)
   - **DO NOT** initialize with README (we already have one)
5. Click **Create repository**

### Step 3: Initialize Local Repository
Open terminal in your EventEase solution directory and run:

```bash
# Navigate to your project directory
cd "D:\EventEase"

# Initialize git repository
git init

# Add all files to staging
git add .

# Create initial commit
git commit -m "Initial commit - EventEase application with all features"

# Add remote repository (replace YOUR-USERNAME with your GitHub username)
git remote add origin https://github.com/YOUR-USERNAME/EventEase.git

# Push to GitHub
git branch -M main
git push -u origin main
```

### Step 4: Verify Upload
1. Go to your GitHub repository URL
2. Refresh the page
3. You should see all your files uploaded

---

## Option 2: Using GitHub Desktop (Easier)

### Step 1: Install GitHub Desktop
- Download from: https://desktop.github.com
- Install and sign in with your GitHub account

### Step 2: Create Repository
1. In GitHub Desktop, click **File** > **New repository**
2. Fill in details:
   - **Name**: EventEase
   - **Description**: Blazor web application for event management
   - **Local Path**: D:\EventEase
   - **Git Ignore**: Visual Studio (should auto-select)
   - **License**: None
3. Click **Create repository**

### Step 3: Publish to GitHub
1. Click **Publish repository** button
2. Choose:
   - **Name**: EventEase
   - **Description**: Keep the same
   - **Keep this code private**: Your choice
3. Click **Publish repository**

### Step 4: Verify
1. Click **View on GitHub** button
2. Or go to https://github.com/YOUR-USERNAME/EventEase

---

## Option 3: Using Visual Studio

### Step 1: Add to Source Control
1. In Visual Studio, open EventEase solution
2. Click **Git** > **Create Git Repository**
3. In the dialog:
   - **Repository location**: Choose existing directory
   - **GitHub account**: Sign in if needed
   - **Repository name**: EventEase
   - **Description**: Event management application
   - **Visibility**: Public or Private
4. Click **Create and Push**

### Step 2: Verify
1. Go to your GitHub profile
2. Find EventEase repository
3. Verify all files are uploaded

---

## What to Include in Repository

### ? Files to Include:
- All `.cs` files (Models, Services, Program.cs)
- All `.razor` files (Components and Pages)
- All `.css` files
- `.csproj` files
- `.sln` file
- `README.md`
- `COPILOT_ASSISTANCE_SUMMARY.md`
- `PROJECT_CHECKLIST.md`
- `QUICK_START_GUIDE.md`
- `GITHUB_SETUP.md` (this file)
- `.gitignore`

### ? Files to Exclude (handled by .gitignore):
- `bin/` folders
- `obj/` folders
- `.vs/` folder
- `*.user` files
- Build artifacts

---

## Verifying Your Repository

After uploading, check that your repository has:

1. **Root Directory**
   - EventEase.sln
   - README.md
   - COPILOT_ASSISTANCE_SUMMARY.md
   - PROJECT_CHECKLIST.md
   - QUICK_START_GUIDE.md
   - GITHUB_SETUP.md
   - .gitignore

2. **EventEase Folder**
   - Program.cs
   - EventEase.csproj
   - Models/ folder
   - Services/ folder
   - Components/ folder

3. **EventEase.Client Folder**
   - EventEase.Client.csproj
   - Other client files

4. **Documentation**
   - README displays on repository home page
   - All markdown files are readable

---

## Adding Repository Description

1. Go to your repository on GitHub
2. Click **About** (settings gear icon) at top right
3. Add:
   - **Description**: "Blazor WebAssembly application for managing corporate and social events with registration, validation, and attendance tracking"
   - **Topics**: `blazor`, `dotnet`, `csharp`, `webassembly`, `event-management`, `aspnetcore`
   - **Website**: (leave empty or add if deployed)
4. Click **Save changes**

---

## Creating a Good README Preview

Your README.md already includes:
- ? Project overview
- ? Features list
- ? Project structure
- ? How Copilot assisted
- ? Technologies used
- ? Running instructions

GitHub will automatically display this on your repository home page.

---

## Adding Screenshots (Optional Enhancement)

If you want to add screenshots:

1. Run the application
2. Take screenshots of:
   - Home page
   - Events list
   - Event details
   - Registration form
   - Dashboard
   - Attendance tracker

3. Create a `Screenshots/` folder in your repository

4. Add screenshots with meaningful names:
   - `home-page.png`
   - `events-list.png`
   - `event-details.png`
   - `registration-form.png`
   - `dashboard.png`
   - `attendance-tracker.png`

5. Update README.md to include images:
   ```markdown
   ## Screenshots
   
   ### Home Page
   ![Home Page](Screenshots/home-page.png)
   
   ### Events List
   ![Events List](Screenshots/events-list.png)
   
   ### Registration Form
   ![Registration Form](Screenshots/registration-form.png)
   ```

---

## Submission Checklist

Before submitting your repository URL:

- [ ] Repository is created on GitHub
- [ ] All code files are uploaded
- [ ] README.md displays correctly
- [ ] COPILOT_ASSISTANCE_SUMMARY.md is accessible
- [ ] PROJECT_CHECKLIST.md is included
- [ ] Repository description is set
- [ ] Topics/tags are added
- [ ] Build badge added (optional)
- [ ] Screenshots added (optional)

---

## Repository URL Format

Your repository URL will be:
```
https://github.com/YOUR-USERNAME/EventEase
```

**Example submission text:**

```
EventEase Repository: https://github.com/YOUR-USERNAME/EventEase

This Blazor application demonstrates:
- Event Card component with data binding
- Complete routing implementation
- Form validation and error handling
- State management for user sessions
- Attendance tracking system

Copilot Assistance Summary:
https://github.com/YOUR-USERNAME/EventEase/blob/main/COPILOT_ASSISTANCE_SUMMARY.md

All assignment requirements (30/30 points) are met and documented in PROJECT_CHECKLIST.md.
```

---

## Common Issues and Solutions

### Issue: "Repository already exists"
**Solution**: Choose a different name or use the existing repository

### Issue: "Permission denied (publickey)"
**Solution**: 
- Use HTTPS instead of SSH
- Or set up SSH keys: https://docs.github.com/en/authentication/connecting-to-github-with-ssh

### Issue: "Large files not uploading"
**Solution**: 
- Check .gitignore is excluding bin/ and obj/ folders
- These build artifacts are regenerated and shouldn't be in repository

### Issue: "README not displaying"
**Solution**: 
- Ensure file is named exactly `README.md`
- Check markdown syntax is correct
- Refresh browser page

### Issue: "Some files missing"
**Solution**:
- Check .gitignore isn't excluding important files
- Run `git add .` again
- Commit and push changes

---

## Getting Help

- **Git Documentation**: https://git-scm.com/doc
- **GitHub Guides**: https://guides.github.com
- **GitHub Desktop Help**: https://docs.github.com/en/desktop
- **Visual Studio Git**: https://docs.microsoft.com/en-us/visualstudio/version-control/

---

## After Uploading

1. **Test Clone**
   - Try cloning your repository to a different folder
   - Open the solution and verify it builds
   - This ensures others can download and run your project

2. **Update Documentation**
   - If you find issues, fix them
   - Commit and push updates
   - GitHub automatically updates the display

3. **Share Repository**
   - Copy repository URL
   - Submit as required by your instructor
   - Include link to COPILOT_ASSISTANCE_SUMMARY.md

---

**Ready to submit!** ??

Your EventEase application is complete, documented, and ready for GitHub!
