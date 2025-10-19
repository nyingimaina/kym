import RepositoryBase from "@/State/RepositoryBase";
import ISchedule from "../Data/ISchedule";

export default class ScheduleListRepository extends RepositoryBase {
  schedules: ISchedule[] = [];
}
