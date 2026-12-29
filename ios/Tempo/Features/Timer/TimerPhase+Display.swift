import SwiftUI

extension TimerPhase {
    var title: LocalizedStringResource {
        switch self {
        case .session: "Session"
        case .shortBreak: "Short Break"
        case .longBreak: "Long Break"
        }
    }

    var color: Color {
        self == .session ? .accentColor : Color(.breakTint)
    }
}
