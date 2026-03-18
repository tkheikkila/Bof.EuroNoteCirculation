# Euro Banknote Issuance

## How to run

Requirements for running:

* .NET 10 SDK
* Docker
* Aspire CLI (optional)

1. Clone the git repo, and run `aspire run` at solution root.
2. Link to Dashboard will be printed out in the console.
3. Open the Dashboard URL in your browser or navigate directly to frontend running on `http://localhost:8080`

> Note: If you don't want to install Aspire CLI, run `dotnet run --project ./infra/Platform.AppHost/Platform.AppHost.csproj` at solution root to launch the host directly.

## How to deploy

Requirements:

* .NET 10 SDK
* Docker
* Aspire CLI
* Azure CLI
* Active Azure tenant and subscription

1. Login to the azure cli with `az login`
2. Run `aspire deploy`
3. Follow the prompts to select directory and subscription, as well as select or create resource group.
4. Wait for the deployment to complete
5. Navigate to `https://portal.azure.com`
6. Find the resource group you selected or created
6. Look for Container Apps Environment, name starts with `bofenv`
7. Under Overview, there should be field "Aspire Dashboard" with a link named "Open Dashboard". Open it
8. In the dashboard, navigate to frontend (not frontend--..., just frontend) and click the link

## How to develop

This section is for local development on Windows 11.

### What you need

Required:

* Git
* .NET 10 SDK
* Node.js LTS
* Docker Desktop

Optional:

* Aspire CLI
* Visual Studio 2022 or newer
* Visual Studio Code

### 1. Install Git for Windows

Git is included in new Visual Studio installs.
If you already have Git, skip this step.

1. Go to https://git-scm.com/download/win
2. Download the installer.
3. Run the installer.
4. Keep the default options.
5. Finish the installation.
6. Open a new terminal and run:

```powershell
git --version
```

You should see a version number.

### 2. Install .NET 10 SDK

This project targets .NET 10.
.NET may already be included with a new Visual Studio install.
If Visual Studio is already installed, check that .NET 10 SDK is present.

1. Go to https://dotnet.microsoft.com/download/dotnet/10.0
2. Download the .NET SDK for Windows x64.
3. Run the installer.
4. Keep the default options.
5. Finish the installation.
6. Open a new terminal and run:

```powershell
dotnet --version
```

You should see a version that starts with `10.`

### 3. Install Node.js LTS

You need Node.js to work on the frontend.
If you only want to run the app, you can skip this.

1. Go to https://nodejs.org
2. Download the LTS version for Windows.
3. Run the installer.
4. Keep the default options.
5. Finish the installation.
6. Open a new terminal and run:

```powershell
node --version
npm --version
```

You should see version numbers for both.

### 4. Install Docker Desktop

Aspire needs Docker.

1. Go to https://www.docker.com/products/docker-desktop/
2. Download Docker Desktop for Windows.
3. Run the installer.
4. Keep the default options.
5. Finish the installation.
6. Start Docker Desktop.
7. Wait until the tray icon shows that the engine is running.
8. Open a new terminal and run:

```powershell
docker --version
```

You should see a version number.

### 5. Install Aspire CLI

1. Open PowerShell.
2. Run:

```powershell
dotnet tool install --global aspire.cli
```

3. Verify:

```powershell
aspire --version
```

You should see a version number.

### 6. Install Visual Studio 2022

This is only needed if you want to run the app from Visual Studio.
If Visual Studio is already installed, you can skip this.

1. Go to https://visualstudio.microsoft.com/downloads/
2. Download Visual Studio 2022 Community, Professional, or Enterprise.
3. Run Visual Studio Installer.
4. Select the `ASP.NET and web development` workload.
5. Install.
6. Start Visual Studio once.

### 7. Get the code

If you already have the repository, skip this step.

1. Open PowerShell.
2. Go to your working folder.
3. Clone the repository:

```powershell
git clone https://github.com/tkheikkila/Bof.EuroNoteCirculation
cd Bof.EuroNoteCirculation
```

### 8. First-time setup

Run these commands in the repository root:

```powershell
dotnet restore
cd frontend
npm install
cd ..
```

Recommended:

```powershell
dotnet dev-certs https --trust
```

### 9. Start the app for development

You can start the app in three ways.

Option 1. Preferred.

Run from the repository root:

```powershell
aspire run
```

Option 2.

Run from the repository root:

```powershell
dotnet run --project ./infra/Platform.AppHost/Platform.AppHost.csproj
```

Option 3.

1. Open Visual Studio 2022.
2. Open solution `Bof.EuroNoteCirculation.slnx`.
3. Set startup project to `Platform.AppHost` if needed.
4. Press `F5` to run with debug.
5. Press `Ctrl+F5` to run without debug.

### 10. Open frontend

After startup:

1. Open the Aspire Dashboard.
2. Find the `frontend` resource.
3. Open its HTTP endpoint.

You can also go directly to `http://localhost:8080`.

Frontend source code is in `frontend/`.

If you need frontend commands, run:

```powershell
cd frontend
npm run dev
```

## Dashboard quick notes

The Aspire Dashboard shows:

1. Running services
2. Logs, traces, and metrics
3. Endpoints
4. Health status

You can always open frontend from the `frontend` row in the Dashboard.
You can always navigate to frontend directly (`http://localhost:8080`) when the application is running.

When you are done, press `Ctrl+C` in the terminal that is running the app.