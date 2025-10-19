import LogicBase from "@/State/LogicBase";
import SchedulesFormRepository from "./SchedulesFormRepository";
import UuidProvider from "@/musketeer/ApiService/UuidProvider";
import ISchedule from "@/app/SchedulesList/Data/ISchedule";
import ScheduleApiService from "@/app/SchedulesList/Data/ScheduleApiService";
import { fromCron } from "@/app/SchedulesList/CronAdapter";

export default class SchedulesFormLogic extends LogicBase<
  SchedulesFormRepository,
  ISchedule
> {
  repository = new SchedulesFormRepository();
  model = {
    displayLabel: "",
    id: UuidProvider.defaultGuidV4(),
  } as ISchedule;

  async saveAsync(): Promise<boolean> {
    await this.proxyRunner.runAsync(async () => {
      await new ScheduleApiService().upsertOrThrowAsync(this.model);
    });
    this.model = {} as ISchedule;
    return true;
  }

  public get canSave(): boolean {
    if (!this.model.cronExpressionString) {
      return false;
    }
    debugger;
    const daysOfWeek = fromCron(this.model.cronExpressionString).daysOfWeek;
    if (!daysOfWeek || daysOfWeek?.length === 0) {
      return false;
    }
    return this.model &&
      this.model.cronExpressionString &&
      this.model.displayLabel
      ? true
      : false;
  }
}
