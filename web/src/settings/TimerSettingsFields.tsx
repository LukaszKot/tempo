import type { TimerSettings } from '../sync/records'
import ChoiceSelect from './ChoiceSelect'
import MinutesSetting from './MinutesSetting'
import SettingRow from './SettingRow'
import SwitchSetting from './SwitchSetting'

const sessionPresets = [15, 20, 25, 30, 45, 50, 60, 90]
const shortBreakPresets = [5, 10]
const longBreakPresets = [15, 20, 30]
const cycleLengths = Array.from({ length: 10 }, (_, index) => ({
  value: index + 1,
  label: String(index + 1),
}))

type Props = {
  value: TimerSettings
  disabled?: boolean
  onChange: (change: Partial<TimerSettings>) => void
}

export default function TimerSettingsFields({
  value,
  disabled,
  onChange,
}: Props) {
  return (
    <>
      <MinutesSetting
        label="Session"
        presets={sessionPresets}
        value={value.sessionMinutes}
        disabled={disabled}
        onChange={(sessionMinutes) => onChange({ sessionMinutes })}
      />
      <MinutesSetting
        label="Short Break"
        presets={shortBreakPresets}
        value={value.shortBreakMinutes}
        disabled={disabled}
        onChange={(shortBreakMinutes) => onChange({ shortBreakMinutes })}
      />
      <MinutesSetting
        label="Long Break"
        presets={longBreakPresets}
        value={value.longBreakMinutes}
        disabled={disabled}
        onChange={(longBreakMinutes) => onChange({ longBreakMinutes })}
      />
      <SettingRow label="Sessions per cycle">
        <ChoiceSelect
          label="Sessions per cycle"
          value={value.cycleLength}
          options={cycleLengths}
          disabled={disabled}
          onChange={(cycleLength) => onChange({ cycleLength })}
        />
      </SettingRow>
      <SwitchSetting
        label="Start Breaks automatically"
        checked={value.autoStartBreaks}
        disabled={disabled}
        onChange={(autoStartBreaks) => onChange({ autoStartBreaks })}
      />
      <SwitchSetting
        label="Start Sessions automatically"
        checked={value.autoStartSessions}
        disabled={disabled}
        onChange={(autoStartSessions) => onChange({ autoStartSessions })}
      />
    </>
  )
}
