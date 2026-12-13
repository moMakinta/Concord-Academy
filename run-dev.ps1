# Starts the Concord Academy site locally using IIS Express.
# Run this from PowerShell: .\run-dev.ps1
# Then open http://localhost:8099 in your browser.

$iisExpress = "C:\Program Files\IIS Express\iisexpress.exe"
$sitePath = "C:\Users\ke_or\Documents\Programmes\C# Programmes\ConcordAcademy\ConcordAcademy"
$port = 8099

& $iisExpress /path:$sitePath /port:$port
