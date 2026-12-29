@{
    RootModule = 'ExpertExport.Automation.psm1'
    ModuleVersion = '1.0.0'
    GUID = 'b1f4c2c3-56ee-423c-9e95-b27d14c7ddcb'
    Author = 'Expert Export'
    Description = 'Local PowerShell automation for Expert Export jobs and workflows.'
    PowerShellVersion = '5.1'
    FunctionsToExport = @(
        'Start-ExpertExportJob'
        'Get-ExpertExportJob'
        'Get-ExpertExportJobList'
        'Stop-ExpertExportJob'
        'Test-ExpertExportJob'
        'Get-ExpertExportDoctor'
        'Reset-ExpertExportInterruptedJobs'
        'Start-ExpertExportWorkflow'
    )
    AliasesToExport = @('Submit-ExpertExportJob', 'Cancel-ExpertExportJob', 'Verify-ExpertExportJob', 'Submit-ExpertExportWorkflow')
    CmdletsToExport = @()
    VariablesToExport = @()
}
