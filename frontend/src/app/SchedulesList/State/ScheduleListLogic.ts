import LogicBase from "@/State/LogicBase";
import ScheduleListRepository from "./ScheduleListRepository";
import ScheduleApiService from "../Data/ScheduleApiService";
import TaskApiService from "@/app/Tasks/Data/TaskApiService";

export default class ScheduleListLogic extends LogicBase<ScheduleListRepository> {
  repository = new ScheduleListRepository();
  model = {};

  async initializeAsync() {
    await this.proxyRunner.runAsync(async () => {
      this.repository.schedules = await new ScheduleApiService().getAllAsync();
    });
  }

  public async runNowAsync() {
    await this.proxyRunner.runAsync(async () => {
      await new TaskApiService().runAsync();
    });
  }

  public async deleteAsync(args: { scheduleId: string }): Promise<boolean> {
    return await this.proxyRunner.runAsync(async () => {
      await new ScheduleApiService().deleteByIdAsync(args);
      this.repository.schedules = this.repository.schedules.filter(
        (schedule) => schedule.id !== args.scheduleId
      );
      return true;
    });
  }
}
