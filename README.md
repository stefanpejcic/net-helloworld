# net-helloworld
An example .NET (ASP.NET Core) application for [OpenPanel](https://github.com/stefanpejcic/OpenPanel)

### Usage

1. Add domain in OpenPanel
2. Navigate to **FileManager** and open the domain folder (docroot)
3. Create `HelloWorld.csproj` and `Program.cs` files with the content from this repository ([HelloWorld.csproj](https://raw.githubusercontent.com/stefanpejcic/net-helloworld/refs/heads/main/HelloWorld.csproj), [Program.cs](https://raw.githubusercontent.com/stefanpejcic/net-helloworld/refs/heads/main/Program.cs))
4. Open **AutoInstaller > .NET** and fill this information:
   - **Port**: `8080`
   - **Startup file**: `/var/www/html/<your-domain>/out/HelloWorld.dll`
   - **Version**: any (`8.0` or newer, the app rolls forward to newer .NET versions)
   - **Run dotnet publish before starting the app**: enabled
5. Click on 'Start Installation' and wait for process to finish.
6. Test by opening the domain in your browser.

Instead of creating the files by hand, you can also paste `https://github.com/stefanpejcic/net-helloworld.git` in the **Git repository URL** field, the startup file is then detected automatically.

---

See also [java-helloworld](https://github.com/stefanpejcic/java-helloworld), [python-helloworld](https://github.com/stefanpejcic/python-helloworld), [nodejs-helloworld](https://github.com/stefanpejcic/nodejs-helloworld) and [ruby-helloworld](https://github.com/stefanpejcic/ruby-helloworld)
