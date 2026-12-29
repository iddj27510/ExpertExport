# Expert Export PowerShell Automation Module — v1.0.0

Status: local automation baseline; Inventor runtime validation pending.
V1_RELEASE_READY=FALSE.

## Install location

The setup script publishes the CLI and module to:

```text
D:\www\ExpertExport-Automation\
```

Import the module:

```powershell
Import-Module "D:\www\ExpertExport-Automation\ExpertExport.Automation.psm1" -Force
```

If the CLI is elsewhere, set:

```powershell
$env:EXPERTEXPORT_AUTOMATION_CLI = "C:\Tools\ExpertExport\ExpertExport.Automation.Cli.dll"
```

## Submit a job

```powershell
$job = Submit-ExpertExportJob `
    -Source "D:\Parts\Bracket.ipt" `
    -Output "D:\DXF" `
    -Format DXF `
    -FileNameTemplate "{doc:Name}" `
    -IdempotencyKey "job-2026-001"
```

The add-in must be running, but the Expert Export main window does not need to be open. Submission remains local and persistent.

## Status and list

```powershell
Get-ExpertExportJob -Id $job.id
Get-ExpertExportJobList -Limit 50
```

## Cancel

```powershell
Cancel-ExpertExportJob -Id $job.id
```

Pending jobs are cancelled immediately. Running jobs receive a cooperative cancellation request.

## Verify

```powershell
Verify-ExpertExportJob -Id $job.id
```

Verification is geometric sanity only; it is not a full BRep or manufacturing validator.

## Direct CLI examples

```powershell
dotnet "D:\www\ExpertExport-Automation\cli\ExpertExport.Automation.Cli.dll" status --id $job.id
dotnet "D:\www\ExpertExport-Automation\cli\ExpertExport.Automation.Cli.dll" list --limit 50
```

## JSON workflows

Use Submit-ExpertExportWorkflow -Path "D:\Workflows\sheet-metal-dxf.json" -Wait -Verify.

Single-job submit, status, list, cancel and verify are Free. Existing Pro automation features remain Pro.

## Recover interrupted jobs

```powershell
Reset-ExpertExportInterruptedJobs
```

This marks interrupted `Processing` jobs as `Failed` and `CancelRequested` jobs as `Cancelled`.