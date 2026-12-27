import Foundation
import SwiftData

@Model
final class StoredRecord {
    @Attribute(.unique) var key: String
    var value: Data
    var isPending: Bool

    init(key: String, value: Data, isPending: Bool) {
        self.key = key
        self.value = value
        self.isPending = isPending
    }
}
