import SwiftUI

enum AppTab: String, CaseIterable, Identifiable {
    case timer
    case statistics
    case settings

    var id: Self { self }

    var title: LocalizedStringResource {
        switch self {
        case .timer: "Timer"
        case .statistics: "Statistics"
        case .settings: "Settings"
        }
    }

    var systemImage: String {
        switch self {
        case .timer: "timer"
        case .statistics: "chart.bar"
        case .settings: "gearshape"
        }
    }

    @ViewBuilder var content: some View {
        switch self {
        case .timer: TimerView()
        case .statistics: StatisticsView()
        case .settings: SettingsView()
        }
    }
}
