import ApiServiceBase from "@/musketeer/ApiService/ApiServiceBase";
import ISchedule from "./ISchedule";

export default class ScheduleApiService extends ApiServiceBase {
  protected route: string = "schedules";

  public async getByIdAsync(args: { id: string }): Promise<ISchedule> {
    return await this.getOrThrowAsync<ISchedule>({
      endpoint: `get-by-id`,
      queryParams: { id: args.id },
    });
  }

  public async upsertOrThrowAsync(schedule: ISchedule) {
    schedule.timezoneId =
      schedule.timezoneId ||
      Intl.DateTimeFormat().resolvedOptions().timeZone ||
      "UTC";
    return await this.postOrThrowAsync<ISchedule>({
      endpoint: `upsert`,
      body: schedule,
    });
  }

  public async deleteByIdAsync(args: { scheduleId: string }) {
    return await this.getOrThrowAsync<ISchedule>({
      endpoint: `delete-by-id`,
      queryParams: { scheduleId: args.scheduleId },
    });
  }

  public async getAllAsync() {
    return await this.getOrThrowAsync<ISchedule[]>({ endpoint: `get-all` });
  }
}
