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

output "api_client_id" {
  description = "Client ID of tempo-api in the External ID tenant, the API's token audience."
  value       = azuread_application.api.client_id
}

output "api_scope" {
  description = "The scope the clients request, api://<api client ID>/access_as_user."
  value       = "${azuread_application_identifier_uri.api.identifier_uri}/access_as_user"
}

output "web_client_id" {
  description = "Client ID of tempo-web."
  value       = azuread_application.web.client_id
}

output "ios_client_id" {
  description = "Client ID of tempo-ios, for PA-178."
  value       = azuread_application.ios.client_id
}

output "service_bus_namespace" {
  description = "The Service Bus namespace's name."
  value       = azurerm_servicebus_namespace.tempo.name
}

output "service_bus_queue_name" {
  description = "The queue for module integration events."
  value       = azurerm_servicebus_queue.integration_events.name
}
