import Slider from '@mui/material/Slider'
import { useState } from 'react'
import { sounds, type Sound } from '../sync/records'
import ChoiceSelect from './ChoiceSelect'
import SettingRow from './SettingRow'

const options = sounds.map((sound) => ({
  value: sound,
  label: sound[0].toUpperCase() + sound.slice(1),
}))

type Props = {
  label: string
  sound: Sound
  volume: number
  onSoundChange: (sound: Sound) => void
  onVolumeChange: (volume: number) => void
}

export default function SoundSetting({
  label,
  sound,
  volume,
  onSoundChange,
  onVolumeChange,
}: Props) {
  return (
    <SettingRow label={label}>
      <Volume
        key={volume}
        label={`${label} volume`}
        volume={volume}
        disabled={sound === 'none'}
        onChange={onVolumeChange}
      />
      <ChoiceSelect
        label={label}
        value={sound}
        options={options}
        onChange={onSoundChange}
      />
    </SettingRow>
  )
}

type VolumeProps = {
  label: string
  volume: number
  disabled: boolean
  onChange: (volume: number) => void
}

function Volume({ label, volume, disabled, onChange }: VolumeProps) {
  const [draft, setDraft] = useState(volume)

  return (
    <Slider
      size="small"
      aria-label={label}
      value={draft}
      disabled={disabled}
      valueLabelDisplay="auto"
      valueLabelFormat={(value) => `${value}%`}
      getAriaValueText={(value) => `${value}%`}
      onChange={(_, value) => setDraft(value as number)}
      onChangeCommitted={(_, value) => onChange(value as number)}
      sx={{ width: 120 }}
    />
  )
}
