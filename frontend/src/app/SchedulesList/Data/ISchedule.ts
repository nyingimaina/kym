export default interface ISchedule {
  id: string;
  cronExpressionString: string;
  nextRun?: Date;
  displayLabel: string;
  timezoneId: string;
  deleted: boolean;
}
