import SwiftUI
import TempoAPI

struct TagEditView: View {
    let tag: SessionTag?

    @Environment(SyncStore.self) private var store
    @Environment(\.dismiss) private var dismiss
    @State private var draft: TagDraft
    @State private var usesPreset: Bool
    @State private var preset: TimerSettings?

    private var title: String {
        draft.title.trimmingCharacters(in: .whitespacesAndNewlines)
    }

    init(tag: SessionTag?) {
        self.tag = tag
        _draft = State(initialValue: tag.map(TagDraft.init) ?? TagDraft())
        _usesPreset = State(initialValue: tag?.preset != nil)
        _preset = State(initialValue: tag?.preset)
    }

    var body: some View {
        NavigationStack {
            Form {
                Section {
                    TextField("Title", text: $draft.title)
                    TagColorPicker(color: $draft.color)
                }
                Section {
                    Toggle("Use a preset", isOn: $usesPreset)
                    if usesPreset, let preset = Binding($preset) {
                        TimerSettingsRows(timer: preset)
                    }
                } footer: {
                    Text("A preset replaces your timer settings while this tag is selected.")
                }
            }
            .navigationTitle(tag == nil ? "Add tag" : "Edit tag")
            .navigationBarTitleDisplayMode(.inline)
            .onChange(of: usesPreset, startPreset)
            .toolbar {
                ToolbarItem(placement: .cancellationAction) {
                    Button("Cancel", role: .cancel) {
                        dismiss()
                    }
                }
                ToolbarItem(placement: .confirmationAction) {
                    Button(tag == nil ? "Add" : "Save", action: save)
                        .disabled(title.isEmpty)
                }
            }
        }
    }

    private func startPreset() {
        if preset == nil {
            preset = store.settings.timer
        }
    }

    private func save() {
        let saved = TagDraft(title: title, color: draft.color, preset: usesPreset ? preset : nil)
        if let tag {
            store.editTag(tag.id, saved)
        } else {
            store.addTag(saved)
        }
        dismiss()
    }
}

#Preview("Add") {
    TagEditView(tag: nil)
        .environment(SyncStore.preview())
}

#Preview("Edit") {
    let store = SyncStore.preview()
    TagEditView(tag: store.tags.last)
        .environment(store)
}
