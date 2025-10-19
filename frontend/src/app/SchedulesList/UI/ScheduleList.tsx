import { PureComponent, ReactNode } from "react";

import ActionPanel from "@/ActionPanel/UI/ActionPanel";
import ZestButton from "@/musketeer/ZestButton/UI/ZestButton";
import FrostedGlassOverlay from "@/musketeer/FrostedGlassOverlay/UI/FrostedGlassOverlay";
import ScheduleListLogic from "../State/ScheduleListLogic";
import ResponsiveTable from "jattac.libs.web.responsive-table";
import ISchedule from "../Data/ISchedule";
import HorizontalDivider from "@/app/Forms/Divider/UI/HorizontalDivider";
import ModalDialog from "jattac.libs.web.modal";
import ScheduleForm from "@/app/ScheduleForm/UI/ScheduleForm";
import styles from "../Styles/Schedules.module.css";
import DefaultLayout from "@/DefaultLayout/UI/DefaultLayout";
import { fromCron } from "../CronAdapter";
import { IconDelete, IconEdit } from "@/app/IconsLibrary/Icons";
import CircleButtonStylesHelper from "@/musketeer/CircleButton/CircleButtonStylesHelper";

const logic = new ScheduleListLogic();

interface IState {
  scheduleForModal?: ISchedule;
  scheduleToDelete?: ISchedule;
}
export default class ScheduleList extends PureComponent<object, IState> {
  state: Readonly<IState> = {
    scheduleForModal: undefined,
    scheduleToDelete: undefined,
  };
  async componentDidMount() {
    logic.setRerender(this.forceUpdate.bind(this));
    await logic.initializeAsync();
  }

  get #editModal(): ReactNode {
    const onClose = () => this.setState({ scheduleForModal: undefined });
    if (!this.state.scheduleForModal) {
      return;
    }
    return (
      <ModalDialog isOpen={true} onClose={() => onClose()}>
        <div className={styles.schedulesForm}></div>
        <h2>Manage Schedule</h2>
        <HorizontalDivider />
        <ScheduleForm
          onClose={() => {
            onClose();
          }}
          onChanged={async () => {
            await logic.initializeAsync();
            onClose();
          }}
          schedule={this.state.scheduleForModal}
        />
      </ModalDialog>
    );
  }

  get #deleteModal(): ReactNode {
    if (!this.state.scheduleToDelete) {
      return;
    }
    const onClose = () => this.setState({ scheduleToDelete: undefined });
    const onDelete = async () => {
      await logic.deleteAsync({
        scheduleId: this.state.scheduleToDelete!.id,
      });
      onClose();
    };
    return (
      <ModalDialog isOpen={true} onClose={() => onClose()}>
        <div className={styles.schedulesForm}></div>
        <h2>Delete Schedule {this.state.scheduleToDelete!.displayLabel}?</h2>
        <HorizontalDivider />
        Are you sure you want to delete schedule{" "}
        {this.state.scheduleToDelete!.displayLabel}?
        <HorizontalDivider />
        <ActionPanel>
          <ZestButton visualOptions={{ variant: "danger" }} onClick={onDelete}>
            Delete
          </ZestButton>
          <ZestButton onClick={onClose}>Cancel</ZestButton>
        </ActionPanel>
      </ModalDialog>
    );
  }

  get #modals() {
    return (
      <>
        {this.#editModal}
        {this.#deleteModal}
      </>
    );
  }

  render() {
    return (
      <FrostedGlassOverlay show={false}>
        <DefaultLayout title="Scheduled Runs">
          <ActionPanel>
            <ZestButton
              visualOptions={{ variant: "success" }}
              onClick={() => {
                this.setState({ scheduleForModal: {} as ISchedule });
              }}
            >
              Add Schedule
            </ZestButton>
            <ZestButton
              visualOptions={{ variant: "danger" }}
              onClick={async () => {
                await logic.runNowAsync();
                window.location.reload();
              }}
            >
              Run Now
            </ZestButton>
          </ActionPanel>
          <HorizontalDivider />
          <ResponsiveTable
            data={logic.repository.schedules.filter(
              (item) => item.deleted !== true
            )}
            maxHeight={"calc(100vh - 380px)"}
            animationProps={{
              animateOnLoad: true,
              isLoading: logic.repository.busy,
            }}
            columnDefinitions={[
              (_, index) => {
                return { cellRenderer: () => index! + 1, displayLabel: "#" };
              },
              {
                cellRenderer: (item: ISchedule) => item.displayLabel,
                displayLabel: "Name",
              },
              {
                cellRenderer: (item: ISchedule) => {
                  if (item.nextRun) {
                    const date = new Date(item.nextRun);

                    const formatted = new Intl.DateTimeFormat("en-KE", {
                      dateStyle: "full",
                      timeStyle: "short",
                    }).format(date);
                    return formatted;
                  } else {
                    return "";
                  }
                },
                displayLabel: "Next Scheduled Run",
              },
              {
                cellRenderer: (item: ISchedule) => {
                  const cron = fromCron(item.cronExpressionString);
                  return `Runs: ${cron.time} on ${cron.daysOfWeek?.join(", ")}`;
                },
                displayLabel: "Description",
              },
              {
                cellRenderer: (item: ISchedule) => {
                  return (
                    <ActionPanel>
                      <div
                        className={CircleButtonStylesHelper.getCircleButtonStyle(
                          { variant: "primary" }
                        )}
                      >
                        <IconEdit
                          onClick={() => {
                            this.setState({
                              scheduleForModal: item,
                            });
                          }}
                        />
                      </div>
                      <div
                        className={CircleButtonStylesHelper.getCircleButtonStyle(
                          { variant: "danger", className: styles.circleButton }
                        )}
                      >
                        <IconDelete
                          onClick={() => {
                            this.setState({
                              scheduleToDelete: item,
                            });
                          }}
                        />
                      </div>
                    </ActionPanel>
                  );
                },
                displayLabel: "",
              },
            ]}
          />
          {this.#modals}
        </DefaultLayout>
      </FrostedGlassOverlay>
    );
  }
}
