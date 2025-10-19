import { FormControlGroup, FormLabel, FormRow } from "@/app/Forms/Form/UI/Form";
import { PureComponent } from "react";
import { ZestTextbox } from "@/musketeer/ZestTextbox/UI/ZestTextbox";
import SchedulesFormLogic from "../State/SchedulesFormLogic";
import Portify from "@/musketeer/Portify/UI/Portify";
import SelectPrimitive from "@/app/Forms/SelectWrapper/UI/SelectPrimitive";
import ActionPanel from "@/ActionPanel/UI/ActionPanel";
import ZestButton from "@/musketeer/ZestButton/UI/ZestButton";
import styles from "../Styles/ScheduleForm.module.css";
import DaysOfTheWeekNames, {
  daysOfTheWeekNames,
  fromCron,
  toCron,
} from "@/app/SchedulesList/CronAdapter";
import ISchedule from "@/app/SchedulesList/Data/ISchedule";

const logic = new SchedulesFormLogic();

interface IScheduleFormProps {
  onClose: () => void;
  onChanged: () => void;
  schedule?: ISchedule;
}

export default class ScheduleForm extends PureComponent<IScheduleFormProps> {
  async componentDidMount() {
    logic.setRerender(this.forceUpdate.bind(this));
    if (this.props.schedule) {
      logic.model = this.props.schedule;
    }
  }
  render() {
    return (
      <div className={styles.schedulesContainer}>
        <FormRow>
          <FormControlGroup>
            <FormLabel>Name</FormLabel>
            <ZestTextbox
              aria-label="Name"
              type="text"
              value={logic.model.displayLabel ?? ""}
              onChange={(e) =>
                logic.updateModel({ displayLabel: e.target.value })
              }
              stretch={true}
              maxLength={50}
              placeholder="Name of Schedule"
            />
          </FormControlGroup>

          <FormControlGroup>
            <FormLabel>Run At</FormLabel>
            <ZestTextbox
              aria-label="Time"
              type="time"
              value={fromCron(logic.model.cronExpressionString).time ?? ""}
              onChange={(e) => {
                const parsedCron = fromCron(logic.model.cronExpressionString);
                logic.updateModel({
                  cronExpressionString: toCron({
                    ...parsedCron,
                    time: e.target.value,
                  }),
                });
              }}
            />
          </FormControlGroup>
        </FormRow>
        <FormRow>
          <FormControlGroup>
            <FormLabel>On Days</FormLabel>
            <Portify>
              <SelectPrimitive
                disabled={logic.model.cronExpressionString ? false : true}
                selectedResolver={(data) => {
                  const result = fromCron(
                    logic.model.cronExpressionString
                  ).daysOfWeek?.includes(data as DaysOfTheWeekNames);
                  return result ?? false;
                }}
                required={true}
                isClearable={true}
                isMulti={true}
                placeholder="Select Day"
                items={daysOfTheWeekNames}
                onChange={(data: string[]) => {
                  const parsedCron = fromCron(logic.model.cronExpressionString);
                  logic.updateModel({
                    cronExpressionString: toCron({
                      ...parsedCron,
                      daysOfWeek: data.map((day) => day as DaysOfTheWeekNames),
                    }),
                  });
                }}
              />
            </Portify>
          </FormControlGroup>
        </FormRow>
        <ActionPanel>
          <ZestButton
            visualOptions={{ variant: "danger" }}
            onClick={() => {
              this.props.onClose();
            }}
          >
            Close
          </ZestButton>
          <ZestButton
            visualOptions={{ variant: "success" }}
            disabled={logic.canSave === false}
            onClick={async () => {
              const saved = await logic.saveAsync();
              
              if (saved) {
                this.props.onChanged();
              }
            }}
          >
            Save
          </ZestButton>
        </ActionPanel>
      </div>
    );
  }
}
