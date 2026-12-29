import Foundation
import SwiftData

extension ModelContext {
    func record(at key: String) throws -> StoredRecord? {
        try fetch(FetchDescriptor<StoredRecord>(predicate: #Predicate { $0.key == key })).first
    }

    func value<Value: Decodable>(_ type: Value.Type, at key: String) throws -> Value? {
        try record(at: key).map { try JSONDecoder().decode(type, from: $0.value) }
    }

    func write(_ value: some Encodable, to key: String, isPending: Bool) throws {
        let data = try JSONEncoder().encode(value)
        if let record = try record(at: key) {
            record.value = data
            record.isPending = isPending
        } else {
            insert(StoredRecord(key: key, value: data, isPending: isPending))
        }
    }
}
