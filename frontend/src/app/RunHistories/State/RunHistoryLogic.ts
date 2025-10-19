import RunHistoryRepository from "./RunHistoryRepository";
import IRunHistory from "../Data/IRunHistory";
import LogicBase from "@/State/LogicBase";
import RunHistoryApiService from "../Data/RunHistoryApiService";

export default class RunHistoryLogic extends LogicBase<
  RunHistoryRepository,
  IRunHistory
> {
  async initializeAsync() {
    await this.proxyRunner.runAsync(async () => {
      this.repository.data = await new RunHistoryApiService().getPageAsync({
        page: this.repository.page,
        pageSize: this.repository.pageSize,
      });
    });
  }
  repository = new RunHistoryRepository();
  model = {} as IRunHistory;

  set page(page: number) {
    this.updateRepository({ page });
  }
}
