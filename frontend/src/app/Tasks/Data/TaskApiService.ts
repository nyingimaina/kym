import IRunHistory from "@/app/RunHistories/Data/IRunHistory";
import ApiServiceBase from "@/musketeer/ApiService/ApiServiceBase";

export default class TaskApiService extends ApiServiceBase {
  protected route: string = "tasks";

  public async uploadToMFilesAsync() {
    await this.getOrThrowAsync({ endpoint: "upload-to-m-files" });
  }

  public async downloadFromTaillogAsync() {
    await this.getOrThrowAsync({ endpoint: "scrape" });
  }

  public async runAsync(): Promise<IRunHistory | undefined> {
    return await this.getOrThrowAsync<IRunHistory | undefined>({
      endpoint: "run-now",
    });
  }
}
