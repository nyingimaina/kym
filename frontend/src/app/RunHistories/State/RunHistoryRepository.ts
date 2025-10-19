import RepositoryBase from "@/State/RepositoryBase";
import IRunHistory from "../Data/IRunHistory";

export default class RunHistoryRepository extends RepositoryBase {
  page: number = 1;
  pageSize: number = 40;
  data: IRunHistory[] = [];
}
