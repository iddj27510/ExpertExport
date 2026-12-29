# Expert Export JSON Workflows — v1.0.0

Status: local workflow submission baseline; triggers and remote adapters are not implemented yet.
V1_RELEASE_READY=FALSE.

## Schema

```json
{
  "id": "sheet-metal-dxf",
  "wait": true,
  "verify": true,
  "timeoutSeconds": 600,
  "actions": [
    {
      "type": "export",
      "source": "D:\\Parts\\Bracket.ipt",
      "output": "D:\\DXF",
      "format": "DXF",
      "fileNameTemplate": "{doc:Name}",
      "collisionMode": "VERSION",
      "dxfVersion": "2018"
    },
    {
      "type": "export",
      "source": "D:\\Parts",
      "output": "D:\\STEP",
      "format": "STEP",
      "recursive": false
    }
  ]
}
```

## Rules

- `id` is required.
- `actions` must contain at least one `export` action.
- `source` may be one Inventor file or a folder.
- Folder actions expand `.ipt` and `.iam` files, up to 1000 jobs per action.
- `format` supports `DXF`, `STEP` and `STEP AP214`.
- `collisionMode` supports `VERSION` and `SKIP`.
- Idempotency keys are generated from workflow id, action index and source path.
- Re-submitting the same workflow returns the same job ids.

## PowerShell

```powershell
Import-Module "D:\www\ExpertExport-Automation\ExpertExport.Automation.psm1" -Force
Submit-ExpertExportWorkflow -Path "D:\Workflows\sheet-metal-dxf.json" -Wait -Verify
```

## CLI

```powershell
dotnet "D:\www\ExpertExport-Automation\cli\ExpertExport.Automation.Cli.dll" workflow --path "D:\Workflows\sheet-metal-dxf.json" --wait --verify
```

## Boundary

This version submits and optionally waits/verifies export jobs. It does not execute triggers, schedules, arbitrary scripts or network adapters.