import LogicBase from "@/State/LogicBase";
import Repository from "./TasksRepository";
import TaskApiService from "../Data/TaskApiService";

export default class TasksLogic extends LogicBase<Repository, object> {
  repository = new Repository();
  model = {};

  public async uploadToMFilesAsync() {
    await this.proxyRunner.runAsync(async () => {
      await new TaskApiService().uploadToMFilesAsync();
    });
  }

  public async downloadFromTaillogAsync() {
    await this.proxyRunner.runAsync(async () => {
      await new TaskApiService().downloadFromTaillogAsync();
    });
  }
}
