import Button from '@mui/material/Button'
import Typography from '@mui/material/Typography'
import AccountSetting from '../components/AccountSetting'
import SegmentedControl from '../components/SegmentedControl'
import PresetNotice from '../settings/PresetNotice'
import SettingRow from '../settings/SettingRow'
import SettingsSection from '../settings/SettingsSection'
import SoundSetting from '../settings/SoundSetting'
import TimerSettingsFields from '../settings/TimerSettingsFields'
import { effectiveTimerSettings, type Appearance } from '../sync/records'
import { useSynced } from '../sync/syncContext'

const appearances: { value: Appearance; label: string }[] = [
  { value: 'system', label: 'System' },
  { value: 'light', label: 'Light' },
  { value: 'dark', label: 'Dark' },
]

export default function SettingsPage() {
  const { store, settings, tags, selectedTag } = useSynced()
  const presetTag = selectedTag?.preset ? selectedTag : null

  return (
    <>
      <Typography variant="h1" sx={{ mb: 4 }}>
        Settings
      </Typography>
      <SettingsSection title="Timer">
        {presetTag && <PresetNotice tag={presetTag} />}
        <TimerSettingsFields
          key={presetTag?.id}
          value={effectiveTimerSettings(settings, selectedTag)}
          disabled={presetTag !== null}
          onChange={(change) => void store.changeSettings(change)}
        />
      </SettingsSection>
      <SettingsSection title="Sounds">
        <SoundSetting
          label="Session Complete"
          sound={settings.sessionCompleteSound}
          volume={settings.sessionCompleteVolume}
          onSoundChange={(sessionCompleteSound) =>
            void store.changeSettings({ sessionCompleteSound })
          }
          onVolumeChange={(sessionCompleteVolume) =>
            void store.changeSettings({ sessionCompleteVolume })
          }
        />
        <SoundSetting
          label="Break Complete"
          sound={settings.breakCompleteSound}
          volume={settings.breakCompleteVolume}
          onSoundChange={(breakCompleteSound) =>
            void store.changeSettings({ breakCompleteSound })
          }
          onVolumeChange={(breakCompleteVolume) =>
            void store.changeSettings({ breakCompleteVolume })
          }
        />
      </SettingsSection>
      <SettingsSection title="General">
        <SettingRow label="Appearance" labelId="appearance-label">
          <SegmentedControl
            name="appearance"
            labelledBy="appearance-label"
            options={appearances}
            value={settings.appearance}
            onChange={(appearance) => void store.changeSettings({ appearance })}
          />
        </SettingRow>
        <SettingRow label={tags.length === 1 ? '1 tag' : `${tags.length} tags`}>
          <Button href="/settings/tags">Manage tags</Button>
        </SettingRow>
        <AccountSetting />
      </SettingsSection>
    </>
  )
}
