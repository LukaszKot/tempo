import Foundation
import TempoAPI
import Testing

struct TempoClientSyncTests {
    private static let settingsJSON = """
        {"sessionMinutes":50,"shortBreakMinutes":10,"longBreakMinutes":20,"cycleLength":3,"autoStartBreaks":true,\
        "autoStartSessions":false,"sessionCompleteSound":"marimba","sessionCompleteVolume":10,\
        "breakCompleteSound":"none","breakCompleteVolume":20,"appearance":"dark","updatedAt":1798329600123}
        """
    private static let settings = AccountSettings(
        timer: timer,
        sessionCompleteSound: PhaseEndSound(sound: .marimba, volume: 10),
        breakCompleteSound: PhaseEndSound(sound: .none, volume: 20),
        appearance: .dark,
        updatedAt: 1_798_329_600_123
    )
    private static let timer = TimerSettings(
        sessionMinutes: 50,
        shortBreakMinutes: 10,
        longBreakMinutes: 20,
        cycleLength: 3,
        autoStartBreaks: true
    )
    private static let id = "0190a000-0000-7000-8000-0000000000a1"

    private func client(_ transport: StubTransport) throws -> TempoClient {
        TempoClient(baseURL: try #require(URL(string: "https://api.example.test")), transport: transport) { "token" }
    }

    private func body(_ transport: StubTransport) async throws -> NSDictionary {
        try #require(try JSONSerialization.jsonObject(with: await transport.body) as? NSDictionary)
    }

    @Test func `Reads the settings`() async throws {
        let transport = StubTransport(json: Self.settingsJSON)

        #expect(try await client(transport).settings() == Self.settings)
        #expect(await transport.request?.path == "/api/v1/settings")
    }

    @Test func `Sends the settings and returns the winning record`() async throws {
        let transport = StubTransport(json: Self.settingsJSON)

        #expect(try await client(transport).save(Self.settings) == Self.settings)

        #expect(await transport.request?.method == .put)
        let expected = try JSONSerialization.jsonObject(with: Data(Self.settingsJSON.utf8)) as? NSDictionary
        #expect(try await body(transport) == expected)
    }

    @Test func `Reads tag changes since a cursor`() async throws {
        let transport = StubTransport(
            json: """
                {"cursor":"7","tags":[{"id":"\(Self.id)","title":"Work","color":"#1E88E5","order":0,"preset":\
                {"sessionMinutes":50,"shortBreakMinutes":10,"longBreakMinutes":20,"cycleLength":3,"autoStartBreaks":true,\
                "autoStartSessions":false},"updatedAt":5,"deleted":true}]}
                """
        )

        let changes = try await client(transport).tagChanges(since: "5")

        let work = SessionTag(
            id: Self.id, title: "Work", color: "#1E88E5", order: 0, preset: Self.timer, updatedAt: 5, isDeleted: true
        )
        #expect(changes == TagChanges(cursor: "7", tags: [work]))
        #expect(await transport.request?.path == "/api/v1/tags/changes?since=5")
    }

    @Test func `Sends changed tags`() async throws {
        let transport = StubTransport(status: .noContent)
        let work = SessionTag(id: Self.id, title: "Work", color: "#1E88E5", order: 2, updatedAt: 5)

        try await client(transport).push([work])

        #expect(await transport.request?.method == .post)
        let tags = try #require(try await body(transport)["tags"] as? [NSDictionary])
        #expect(tags.first?["id"] as? String == Self.id)
        #expect(tags.first?["order"] as? Int == 2)
        #expect(tags.first?["deleted"] as? Bool == false)
    }

    @Test func `Reports a rejected token`() async throws {
        let client = try client(StubTransport(status: .unauthorized))

        await #expect(throws: TempoClientError.unauthorized) { try await client.settings() }
        await #expect(throws: TempoClientError.unauthorized) { try await client.push([]) }
    }

    @Test func `Reports any other status`() async throws {
        let client = try client(StubTransport(status: .conflict))

        await #expect(throws: TempoClientError.unexpectedStatus(409)) { try await client.push([]) }
    }
}
