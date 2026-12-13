import { appearances, type Appearance } from '../appearance'

const labels: Record<Appearance, string> = {
  system: 'System',
  light: 'Light',
  dark: 'Dark',
}

type Props = {
  appearance: Appearance
  onAppearanceChange: (appearance: Appearance) => void
}

export default function SettingsPage({
  appearance,
  onAppearanceChange,
}: Props) {
  return (
    <>
      <h1>Settings</h1>
      <fieldset role="radiogroup" aria-labelledby="appearance-legend">
        <legend id="appearance-legend">Appearance</legend>
        {appearances.map((option) => (
          <label key={option}>
            <input
              type="radio"
              name="appearance"
              value={option}
              checked={appearance === option}
              onChange={() => onAppearanceChange(option)}
            />
            {labels[option]}
          </label>
        ))}
      </fieldset>
    </>
  )
}
