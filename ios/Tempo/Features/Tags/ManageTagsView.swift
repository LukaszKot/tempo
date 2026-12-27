import SwiftUI
import TempoAPI

struct ManageTagsView: View {
    @Environment(SyncStore.self) private var store
    @State private var isAdding = false
    @State private var editing: SessionTag?
    @State private var deleting: SessionTag?

    var body: some View {
        List {
            ForEach(store.tags) { tag in
                Button {
                    editing = tag
                } label: {
                    TagRow(tag: tag)
                        .frame(maxWidth: .infinity, alignment: .leading)
                        .contentShape(.rect)
                }
                .buttonStyle(.plain)
                .swipeActions {
                    Button("Delete", systemImage: "trash") {
                        deleting = tag
                    }
                    .tint(.red)
                }
            }
            .onMove(perform: store.moveTags)
        }
        .overlay {
            if store.tags.isEmpty {
                ContentUnavailableView(
                    "No tags yet",
                    systemImage: "tag",
                    description: Text("Add one to group your Sessions.")
                )
            }
        }
        .navigationTitle("Tags")
        .toolbar {
            ToolbarItem {
                EditButton()
                    .disabled(store.tags.isEmpty)
            }
            ToolbarItem {
                Button("Add tag", systemImage: "plus") {
                    isAdding = true
                }
            }
        }
        .sheet(isPresented: $isAdding) {
            TagEditView(tag: nil)
        }
        .sheet(item: $editing, content: TagEditView.init)
        .alert("Delete “\(deleting?.title ?? "")”?", item: $deleting) { tag in
            Button("Delete", role: .destructive) {
                store.deleteTag(tag.id)
            }
            Button("Cancel", role: .cancel) {}
        } message: { _ in
            Text("Sessions with this tag are kept, without a tag.")
        }
    }
}

#Preview {
    NavigationStack {
        ManageTagsView()
    }
    .environment(SyncStore.preview())
}
