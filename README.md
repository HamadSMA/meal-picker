# Meal Picker

**Meal Picker** is an app designed to help you chose a meal for breakfast, lunch or dinner, if you're unable to think of something to eat!

## Install .NET
Before everything, make you sure you have .NET 8 installed on your device.

```
dotnet --version
```
If no version is displayed, install .NET 8 from the official download page. [.NET download page](https://dotnet.microsoft.com/en-us/download).

## How It Works
After navigating to the project folder, run the app with:
```
dotnet run -- <argument>
```
Available argumens:
- breakfast
- lunch
- dinner

## Create a Custom Command (CLI)
To create a custom command for running the app, do the following steps:

**1. Publish Your C# App**

Inside your project folder:
```
dotnet publish ./myApp.csproj -c Release -o ./out
```
This creates a compiled version of your app inside the out folder, including MyApp.dll.

**2. Create a shell script**
```
sudo nano /usr/local/bin/myapp
```
**3. Add the Command Logic**

Paste this into the file:
```
#!/usr/bin/env bash
# Replace the path below with the full path to your published MyApp.dll
exec dotnet /full/path/to/out/MyApp.dll "$@"
```
Save and exit.

**4. Make the script executable**
```
sudo chmod +x /usr/local/bin/myapp
```

## Using the Custom Command
```
myapp <argument>
```
**Example**
```
myapp dinner
```