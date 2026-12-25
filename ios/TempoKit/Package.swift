// swift-tools-version: 6.2
import PackageDescription

let package = Package(
    name: "TempoKit",
    platforms: [.iOS("27.0")],
    products: [
        .library(name: "TempoAPI", targets: ["TempoAPI"]),
        .library(name: "TempoAuth", targets: ["TempoAuth"]),
    ],
    dependencies: [
        .package(url: "https://github.com/apple/swift-openapi-generator", exact: "1.14.4"),
        .package(url: "https://github.com/apple/swift-openapi-runtime", exact: "1.13.4"),
        .package(url: "https://github.com/apple/swift-openapi-urlsession", exact: "1.4.0"),
        .package(url: "https://github.com/AzureAD/microsoft-authentication-library-for-objc", exact: "2.19.2"),
    ],
    targets: [
        .target(
            name: "TempoAPI",
            dependencies: [
                .product(name: "OpenAPIRuntime", package: "swift-openapi-runtime"),
                .product(name: "OpenAPIURLSession", package: "swift-openapi-urlsession"),
            ],
            plugins: [
                .plugin(name: "OpenAPIGenerator", package: "swift-openapi-generator"),
            ]
        ),
        .target(
            name: "TempoAuth",
            dependencies: [
                .product(name: "MSAL", package: "microsoft-authentication-library-for-objc"),
            ]
        ),
    ]
)
