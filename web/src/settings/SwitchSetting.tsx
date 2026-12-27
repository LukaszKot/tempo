import Switch from '@mui/material/Switch'
import { useId } from 'react'
import SettingRow from './SettingRow'

type Props = {
  label: string
  checked: boolean
  disabled?: boolean
  onChange: (checked: boolean) => void
}

export default function SwitchSetting({
  label,
  checked,
  disabled,
  onChange,
}: Props) {
  const labelId = useId()

  return (
    <SettingRow label={label} labelId={labelId}>
      <Switch
        checked={checked}
        disabled={disabled}
        onChange={(_, value) => onChange(value)}
        slotProps={{ input: { role: 'switch', 'aria-labelledby': labelId } }}
      />
    </SettingRow>
  )
}
