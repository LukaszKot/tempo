import SwiftUI

struct TagMenu: View {
    @Environment(SyncStore.self) private var store

    var body: some View {
        @Bindable var store = store

        Menu {
            Picker("Tag", selection: $store.selectedTagChoice) {
                Text("No tag").tag(String?.none)
                ForEach(store.tags) { tag in
                    Text(tag.title).tag(String?.some(tag.id))
                }
            }
        } label: {
            if let tag = store.selectedTag {
                Label {
                    Text(tag.title)
                } icon: {
                    TagSwatch(color: tag.color)
                }
            } else {
                Label("No tag", systemImage: "tag")
            }
        }
        .buttonStyle(.bordered)
        .controlSize(.large)
        .accessibilityLabel("Tag")
        .accessibilityValue(store.selectedTag?.title ?? "No tag")
    }
}
