export const minMinutes = 1
export const maxMinutes = 90

export const durationPresets = {
  session: [15, 20, 25, 30, 45, 50, 60, 90],
  shortBreak: [5, 10],
  longBreak: [15, 20, 30],
}

export function isDuration(minutes: number): boolean {
  return (
    Number.isInteger(minutes) && minutes >= minMinutes && minutes <= maxMinutes
  )
}
