import Foundation

enum TagColor: String, CaseIterable, Identifiable {
    case blue = "#1E88E5"
    case green = "#43A047"
    case orange = "#FB8C00"
    case red = "#E53935"
    case pink = "#D81B60"
    case purple = "#8E24AA"
    case indigo = "#3949AB"
    case teal = "#00897B"
    case brown = "#8D6E63"
    case gray = "#757575"

    var id: Self { self }

    var title: LocalizedStringResource {
        switch self {
        case .blue: "Blue"
        case .green: "Green"
        case .orange: "Orange"
        case .red: "Red"
        case .pink: "Pink"
        case .purple: "Purple"
        case .indigo: "Indigo"
        case .teal: "Teal"
        case .brown: "Brown"
        case .gray: "Gray"
        }
    }
}
