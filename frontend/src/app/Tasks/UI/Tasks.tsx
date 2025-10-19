import ZestButton from "@/musketeer/ZestButton/UI/ZestButton";
import { PureComponent } from "react";
import TasksLogic from "../State/TasksLogic";
import FrostedGlassOverlay from "@/musketeer/FrostedGlassOverlay/UI/FrostedGlassOverlay";
import styles from "../Styles/Tasks.module.css";
import DefaultLayout from "@/DefaultLayout/UI/DefaultLayout";

const logic = new TasksLogic();
export default class Tasks extends PureComponent {
  componentDidMount(): void {
    logic.setRerender(this.forceUpdate.bind(this));
  }
  render() {
    return (
      <FrostedGlassOverlay show={logic.repository.busy}>
        <DefaultLayout title="Tasks">
          <div className={styles.container}>
            <ZestButton
              onClick={async () => {
                await logic.downloadFromTaillogAsync();
              }}
            >
              Download From Taillog
            </ZestButton>
            <ZestButton
              onClick={async () => {
                await logic.uploadToMFilesAsync();
              }}
            >
              Upload To M-Files
            </ZestButton>
          </div>
        </DefaultLayout>
      </FrostedGlassOverlay>
    );
  }
}
