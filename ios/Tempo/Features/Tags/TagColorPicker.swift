import SwiftUI

struct TagColorPicker: View {
    @Binding var color: String

    var body: some View {
        LazyVGrid(columns: [GridItem(.adaptive(minimum: 44))]) {
            ForEach(TagColor.allCases) { option in
                Button {
                    color = option.rawValue
                } label: {
                    Circle()
                        .fill(Color(hex: option.rawValue))
                        .frame(width: 32, height: 32)
                        .padding(4)
                        .overlay {
                            if option.rawValue == color {
                                Circle().strokeBorder(.primary, lineWidth: 2)
                            }
                        }
                        .frame(width: 44, height: 44)
                        .contentShape(.rect)
                }
                .accessibilityLabel(Text(option.title))
                .accessibilityAddTraits(option.rawValue == color ? .isSelected : [])
            }
        }
        .buttonStyle(.plain)
    }
}

#Preview {
    @Previewable @State var color = TagColor.orange.rawValue

    Form {
        TagColorPicker(color: $color)
    }
}
