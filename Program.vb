Friend Module Program
    <STAThread>
    Friend Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.SetHighDpiMode(HighDpiMode.SystemAware)
        Application.SetColorMode(SystemColorMode.System)  ' slide 19
        Application.Run(New MainForm())
    End Sub
End Module
