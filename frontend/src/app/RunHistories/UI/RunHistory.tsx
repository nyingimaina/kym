import { PureComponent } from "react";
import RunHistoryLogic from "../State/RunHistoryLogic";
import IRunHistory from "../Data/IRunHistory";
import ResponsiveTable from "jattac.libs.web.responsive-table";
import FrostedGlassOverlay from "@/musketeer/FrostedGlassOverlay/UI/FrostedGlassOverlay";
import DefaultLayout from "@/DefaultLayout/UI/DefaultLayout";

const logic = new RunHistoryLogic();
export default class RunHistory extends PureComponent {
  async componentDidMount() {
    logic.setRerender(this.forceUpdate.bind(this));
    await logic.initializeAsync();
  }
  #getTruncated(args: { maxLength: number; value: string }): string {
    if (args.value.length > args.maxLength) {
      return args.value.substring(0, args.maxLength) + "...";
    }
    return args.value;
  }

  #toDate = (value: Date | string) =>
    typeof value === "string" ? new Date(value) : value;

  #getFormattedDate(args: { date: Date }): string {
    args.date = this.#toDate(args.date);

    return args.date.toLocaleString("en-US", {
      dateStyle: "medium",
      timeStyle: "medium",
    });
  }

  #getDuration(args: { start: Date; end: Date }) {
    const duration =
      this.#toDate(args.end).getTime() - this.#toDate(args.start).getTime();
    const hours = Math.floor(duration / 3600000);
    const minutes = Math.floor((duration % 3600000) / 60000);
    const seconds = Math.floor((duration % 60000) / 1000);

    return `${hours}h ${minutes}m ${seconds}s`;
  }

  render() {
    return (
      <FrostedGlassOverlay show={false}>
        <DefaultLayout title="Run History">
          <ResponsiveTable
            animationProps={{
              animateOnLoad: true,
              isLoading: logic.repository.busy,
            }}
            data={logic.repository.data.filter(
              (item) => item.isPlaceholder === false
            )}
            maxHeight={"calc(100vh - 380px)"}
            columnDefinitions={[
              (_, index) => {
                return {
                  cellRenderer: () => index! + 1,
                  displayLabel: "#",
                };
              },
              {
                cellRenderer: (item: IRunHistory) => item.scheduleDisplayLabel,
                displayLabel: "Schedule",
              },
              {
                cellRenderer: (item: IRunHistory) =>
                  this.#getFormattedDate({ date: item.start }),
                displayLabel: "Start",
              },
              {
                cellRenderer: (item: IRunHistory) =>
                  this.#getFormattedDate({ date: item.end }),
                displayLabel: "End",
              },
              {
                cellRenderer: (item: IRunHistory) =>
                  this.#getDuration({ start: item.start, end: item.end }),
                displayLabel: "Duration",
              },
              {
                cellRenderer: (item: IRunHistory) =>
                  this.#getTruncated({ maxLength: 100, value: item.result }),
                displayLabel: "Result",
              },
            ]}
          />
        </DefaultLayout>
      </FrostedGlassOverlay>
    );
  }
}
