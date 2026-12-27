import SwiftUI

struct TagSwatch: View {
    let color: String

    var body: some View {
        Image(systemName: "circle.fill")
            .foregroundStyle(Color(hex: color))
            .accessibilityHidden(true)
    }
}
