import TextField from '@mui/material/TextField'
import { useState } from 'react'
import ChoiceSelect from './ChoiceSelect'
import { isDuration, maxMinutes, minMinutes } from './durations'
import SettingRow from './SettingRow'

const custom = 'custom'

type Props = {
  label: string
  presets: number[]
  value: number
  disabled?: boolean
  onChange: (minutes: number) => void
}

export default function MinutesSetting({
  label,
  presets,
  value,
  disabled,
  onChange,
}: Props) {
  const [customChosen, setCustomChosen] = useState(false)
  const isCustom = customChosen || !presets.includes(value)

  return (
    <SettingRow label={label}>
      {isCustom && (
        <CustomMinutes
          key={value}
          label={`${label} minutes`}
          value={value}
          disabled={disabled}
          onChange={onChange}
        />
      )}
      <ChoiceSelect<number | typeof custom>
        label={label}
        value={isCustom ? custom : value}
        options={[
          ...presets.map((minutes) => ({
            value: minutes,
            label: `${minutes} min`,
          })),
          { value: custom, label: 'Custom' },
        ]}
        disabled={disabled}
        onChange={(choice) => {
          setCustomChosen(choice === custom)
          if (choice !== custom) {
            onChange(choice)
          }
        }}
      />
    </SettingRow>
  )
}

type CustomProps = Omit<Props, 'presets'>

function CustomMinutes({ label, value, disabled, onChange }: CustomProps) {
  const [draft, setDraft] = useState(String(value))
  const [invalid, setInvalid] = useState(false)

  function commit() {
    const minutes = Number(draft)
    const valid = isDuration(minutes)
    setInvalid(!valid)
    if (valid && minutes !== value) {
      onChange(minutes)
    }
  }

  return (
    <TextField
      type="number"
      size="small"
      required
      value={draft}
      disabled={disabled}
      error={invalid}
      helperText={invalid && `Enter ${minMinutes} to ${maxMinutes} minutes.`}
      onChange={(event) => setDraft(event.target.value)}
      onBlur={commit}
      onKeyDown={(event) => {
        if (event.key === 'Enter') {
          commit()
        }
      }}
      slotProps={{
        htmlInput: {
          'aria-label': label,
          min: minMinutes,
          max: maxMinutes,
          step: 1,
        },
      }}
      sx={{ width: 96, '& .MuiFormHelperText-root': { mx: 0 } }}
    />
  )
}
