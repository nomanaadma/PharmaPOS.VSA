# iac-bicep

Bicep version of the Terraform `iac` folder.

| Terraform file | Bicep file |
|---|---|
| setup.tf | *(not needed: no provider, no state backend)* |
| vars.tf | parameters in `main.bicep` + values in `main.bicepparam` |
| resource-group.tf | `main.bicep` (subscription scope) |
| acr.tf | `modules/acr.bicep` |
| azure-law.tf | `modules/log-analytics.bicep` |
| azure-container-app-env.tf | `modules/container-app-env.bicep` |
| azure-container-apps.tf | `modules/container-app.bicep` |
| azure-sql-db.tf | `modules/postgresql.bicep` |

## Validate

```bash
az bicep build --file main.bicep
```

## Preview changes, then deploy

```bash
export SQL_PASS='your-password'
# optional: export CONTAINER_IMAGE='pvsaregistrydev.azurecr.io/razor-app:1.2.3'

az deployment sub what-if \
  --subscription <subscription-id> \
  --location eastasia \
  --template-file main.bicep \
  --parameters main.bicepparam

az deployment sub create \
  --subscription <subscription-id> \
  --location eastasia \
  --template-file main.bicep \
  --parameters main.bicepparam
```

Other environments: copy `main.bicepparam` to `prod.bicepparam`, change `envId`, and deploy with that file.
