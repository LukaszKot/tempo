# The API container app and the migration Job, in platform's shared Container
# Apps environment (ADR-0001, platform ADR-0004). Images come from public GHCR
# packages, so there's no registry block.
#
# Terraform only sets the first image. CI rolls out each new sha- tag
# (.github/workflows/api.yml, deploy job), so the image is ignored here.

locals {
  # Apps and jobs must be in the environment's region (West Europe).
  container_apps_location = "westeurope"
}

resource "azurerm_user_assigned_identity" "api" {
  name                = "id-tempo-api"
  resource_group_name = data.azurerm_resource_group.app.name
  location            = data.azurerm_resource_group.app.location
}

# Owns the schema (db_owner, PA-278), so the API identity can keep least
# privilege.
resource "azurerm_user_assigned_identity" "migrations" {
  name                = "id-tempo-migrations"
  resource_group_name = data.azurerm_resource_group.app.name
  location            = data.azurerm_resource_group.app.location
}

resource "azurerm_container_app" "api" {
  name                         = "ca-tempo-api"
  resource_group_name          = data.azurerm_resource_group.app.name
  container_app_environment_id = var.container_apps_environment_id
  revision_mode                = "Single"
  workload_profile_name        = "Consumption"

  identity {
    type         = "UserAssigned"
    identity_ids = [azurerm_user_assigned_identity.api.id]
  }

  # Container Apps ingress only serves TLS 1.2 and 1.3; there's no setting
  # for it on the app.
  ingress {
    external_enabled           = true
    target_port                = 8080
    allow_insecure_connections = false

    traffic_weight {
      latest_revision = true
      percentage      = 100
    }
  }

  template {
    min_replicas = 0
    max_replicas = 1

    container {
      name   = "api"
      image  = "ghcr.io/lukaszkot/tempo-api:latest"
      cpu    = 0.25
      memory = "0.5Gi"
    }
  }

  lifecycle {
    ignore_changes = [template[0].container[0].image]
  }
}

# Runs EF Core migrations. T6 (PA-172) makes CI start it before each API
# rollout.
resource "azurerm_container_app_job" "migrate" {
  name                         = "caj-tempo-migrate"
  resource_group_name          = data.azurerm_resource_group.app.name
  location                     = local.container_apps_location
  container_app_environment_id = var.container_apps_environment_id
  workload_profile_name        = "Consumption"
  replica_timeout_in_seconds   = 1800
  replica_retry_limit          = 0

  manual_trigger_config {}

  identity {
    type         = "UserAssigned"
    identity_ids = [azurerm_user_assigned_identity.migrations.id]
  }

  template {
    container {
      name   = "migrations"
      image  = "ghcr.io/lukaszkot/tempo-migrations:latest"
      cpu    = 0.25
      memory = "0.5Gi"
    }
  }

  lifecycle {
    ignore_changes = [template[0].container[0].image]
  }
}
