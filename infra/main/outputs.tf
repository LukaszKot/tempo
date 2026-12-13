output "resource_group_location" {
  value = data.azurerm_resource_group.app.location
}

output "api_fqdn" {
  description = "The API's public ingress FQDN."
  value       = azurerm_container_app.api.ingress[0].fqdn
}

# Identifiers, so sensitive: apply logs are public. PA-278 reads the client
# IDs to create the database users; see infra/README.md.
output "api_identity_client_id" {
  value     = azurerm_user_assigned_identity.api.client_id
  sensitive = true
}

output "api_identity_principal_id" {
  value     = azurerm_user_assigned_identity.api.principal_id
  sensitive = true
}

output "migrations_identity_client_id" {
  value     = azurerm_user_assigned_identity.migrations.client_id
  sensitive = true
}

output "migrations_identity_principal_id" {
  value     = azurerm_user_assigned_identity.migrations.principal_id
  sensitive = true
}

output "web_default_host_name" {
  description = "The web app's default hostname on Azure Static Web Apps."
  value       = azurerm_static_web_app.web.default_host_name
}
