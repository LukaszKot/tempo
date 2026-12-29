import SwiftUI

struct IconAboveCaptionLabelStyle: LabelStyle {
    func makeBody(configuration: Configuration) -> some View {
        VStack(spacing: 4) {
            configuration.icon
                .font(.title3)
                .frame(minHeight: 24)
                .accessibilityHidden(true)
            configuration.title
                .font(.caption)
                .multilineTextAlignment(.center)
        }
        .frame(maxWidth: .infinity, minHeight: 44, alignment: .top)
        .contentShape(.rect)
    }
}
