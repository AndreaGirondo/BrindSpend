import { formatMonth, shiftMonth } from '../format'

type Props = {
  month: string
  onChange: (month: string) => void
}

export function MonthPicker({ month, onChange }: Props) {
  return (
    <div className="month-picker" role="group" aria-label="Month">
      <button type="button" className="ghost" aria-label="Previous month" onClick={() => onChange(shiftMonth(month, -1))}>
        ←
      </button>
      <span className="month-label">{formatMonth(month)}</span>
      <button type="button" className="ghost" aria-label="Next month" onClick={() => onChange(shiftMonth(month, 1))}>
        →
      </button>
    </div>
  )
}
