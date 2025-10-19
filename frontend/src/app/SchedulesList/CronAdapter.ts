type DaysOfTheWeekNames = "Mon" | "Tue" | "Wed" | "Thu" | "Fri" | "Sat" | "Sun";

export default DaysOfTheWeekNames;

export const daysOfTheWeekNames: DaysOfTheWeekNames[] = [
  "Mon",
  "Tue",
  "Wed",
  "Thu",
  "Fri",
  "Sat",
  "Sun",
];

type CronData = {
  daysOfWeek?: DaysOfTheWeekNames[]; // undefined = every day
  time?: string; // required: "HH:mm" or "HH:mm:ss"
};

type timeDescriber = {
  hour: number;
  minute: number;
  second: number;
};

const dayToCronMap = new Map<DaysOfTheWeekNames, string>([
  ["Sun", "SUN"],
  ["Mon", "MON"],
  ["Tue", "TUE"],
  ["Wed", "WED"],
  ["Thu", "THU"],
  ["Fri", "FRI"],
  ["Sat", "SAT"],
]);

const cronToDayMap = new Map<string, DaysOfTheWeekNames>(
  Array.from(dayToCronMap.entries()).map(([day, code]) => [code, day])
);

function validateTimeParts(hour: number, minute: number, second: number): void {
  if (
    hour < 0 ||
    hour > 23 ||
    minute < 0 ||
    minute > 59 ||
    second < 0 ||
    second > 59
  ) {
    throw new Error(`Invalid time value: ${hour}:${minute}:${second}`);
  }
}

function parseTime(time?: string): timeDescriber | undefined {
  if (!time) {
    return undefined;
  }

  const parts = time.split(":").map(Number);
  if (parts.length < 2 || parts.length > 3) {
    throw new Error(
      `Invalid time format: "${time}". Use "HH:mm" or "HH:mm:ss"`
    );
  }

  const [hour, minute, second = 0] = parts;
  if ([hour, minute, second].some(isNaN)) {
    throw new Error(`Non-numeric time in input: "${time}"`);
  }

  validateTimeParts(hour, minute, second);

  return { hour, minute, second };
}

/**
 * Normalize cron parts: accept 5-part (no seconds) or 6-part (with seconds).
 */
function splitCron(cron: string): string[] {
  const parts = cron.trim().split(/\s+/);
  if (parts.length === 5) {
    // prepend seconds
    return ["0", ...parts];
  }
  if (parts.length === 6) {
    return parts;
  }
  throw new Error(
    `Expected 5- or 6-part cron expression. Got ${parts.length} parts: "${cron}"`
  );
}

function formatTime(hour: number, minute: number, second: number): string {
  return `${hour.toString().padStart(2, "0")}:${minute
    .toString()
    .padStart(2, "0")}:${second.toString().padStart(2, "0")}`;
}

function formatDays(days: DaysOfTheWeekNames[]): string {
  if (days.length === 0) return "every day";
  if (days.length === 1) return days[0];
  if (days.length === 2) return `${days[0]} and ${days[1]}`;
  return days.slice(0, -1).join(", ") + " and " + days.slice(-1);
}

/**
 * Converts CronData to a cron expression with optional seconds.
 */
export function toCron({ daysOfWeek, time }: CronData): string | undefined {
  if (!time) {
    return undefined;
  }
  const { hour, minute, second } = parseTime(time)!;

  const dayField =
    daysOfWeek === undefined
      ? "*" // every day
      : daysOfWeek.length === 0
      ? (() => {
          return "";
        })()
      : daysOfWeek
          .map((day) => {
            const code = dayToCronMap.get(day);
            if (!code) throw new Error(`Invalid day name: "${day}"`);
            return code;
          })
          .join(",");

  return `${second} ${minute} ${hour} * * ${dayField}`;
}

/**
 * Converts a cron expression to English.
 */
export function toEnglish(args: { cronExpression: string }): string {
  if (!args.cronExpression) return "No schedule";

  const parts = splitCron(args.cronExpression);
  const [secStr, minStr, hourStr, , , dayField] = parts;

  const hour = parseInt(hourStr, 10);
  const minute = parseInt(minStr, 10);
  const second = parseInt(secStr, 10);

  if ([hour, minute, second].some((n) => isNaN(n))) {
    throw new Error(
      `Invalid time in cron expression: "${hourStr}:${minStr}:${secStr}"`
    );
  }

  const time = formatTime(hour, minute, second);

  const englishDays =
    dayField === "*" || dayField.trim() === ""
      ? "every day"
      : formatDays(
          dayField.split(",").map((code) => {
            const day = cronToDayMap.get(code.toUpperCase());
            if (!day) throw new Error(`Invalid day code: "${code}"`);
            return day;
          })
        );

  return `At ${time} on ${englishDays}`;
}

/**
 * Converts a cron expression to CronData.
 */
export function fromCron(cron?: string): CronData {
  if (!cron) return { daysOfWeek: undefined, time: undefined };

  const parts = splitCron(cron);
  const [secStr, minStr, hourStr, , , dayFieldRaw] = parts;

  const second = parseInt(secStr, 10);
  const minute = parseInt(minStr, 10);
  const hour = parseInt(hourStr, 10);

  if ([second, minute, hour].some(isNaN)) {
    throw new Error(
      `Non-numeric time in cron expression: "${hourStr}:${minStr}:${secStr}"`
    );
  }

  validateTimeParts(hour, minute, second);

  const dayField = dayFieldRaw.trim();
  const daysOfWeek =
    dayField === "*" || dayField === ""
      ? undefined // every day
      : dayField.split(",").map((code) => {
          const day = cronToDayMap.get(code.toUpperCase());
          if (!day) throw new Error(`Invalid day code: "${code}"`);
          return day;
        });

  const time =
    second === 0
      ? `${hour.toString().padStart(2, "0")}:${minute
          .toString()
          .padStart(2, "0")}`
      : `${hour.toString().padStart(2, "0")}:${minute
          .toString()
          .padStart(2, "0")}:${second.toString().padStart(2, "0")}`;

  return { daysOfWeek, time };
}
