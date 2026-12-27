import MenuItem from '@mui/material/MenuItem'
import Select from '@mui/material/Select'
import type { ReactNode } from 'react'

type Props<T extends string | number> = {
  label: string
  value: T
  options: { value: T; label: ReactNode }[]
  disabled?: boolean
  onChange: (value: T) => void
}

export default function ChoiceSelect<T extends string | number>({
  label,
  value,
  options,
  disabled,
  onChange,
}: Props<T>) {
  return (
    <Select
      size="small"
      displayEmpty
      value={value}
      disabled={disabled}
      onChange={(event) => onChange(event.target.value as T)}
      SelectDisplayProps={{ 'aria-label': label }}
      sx={{ minWidth: 120 }}
    >
      {options.map((option) => (
        <MenuItem key={option.value} value={option.value}>
          {option.label}
        </MenuItem>
      ))}
    </Select>
  )
}
