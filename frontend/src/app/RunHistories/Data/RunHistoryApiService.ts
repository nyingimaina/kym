import ApiServiceBase from "@/musketeer/ApiService/ApiServiceBase";
import IRunHistory from "./IRunHistory";

export default class RunHistoryApiService extends ApiServiceBase {
  protected route: string = "run-histories";

  public async getPageAsync(args: { page: number; pageSize: number }) {
    return await this.getOrThrowAsync<IRunHistory[]>({
      endpoint: `get-page`,
      paging: { page: args.page, pageSize: args.pageSize },
    });
  }
}
