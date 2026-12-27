import Foundation
import TempoAPI

extension PhaseEndSound.Sound {
    var title: LocalizedStringResource {
        switch self {
        case .none: "None"
        case .bell: "Bell"
        case .chime: "Chime"
        case .digital: "Digital"
        case .marimba: "Marimba"
        }
    }
}
