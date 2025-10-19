import { PureComponent } from "react";

import { Tab, Tabs, TabList, TabPanel } from "react-tabs";
import "react-tabs/style/react-tabs.css";
import Tasks from "./Tasks/UI/Tasks";
import RunHistory from "./RunHistories/UI/RunHistory";
import styles from "./Styles/Home.module.css";
import ScheduleList from "./SchedulesList/UI/ScheduleList";
import Configuration from "./Configuration/UI/Configuration";
import { Form, FormSection } from "./Forms/Form/UI/Form";
export default class Home extends PureComponent {
  render() {
    return (
      <Tabs className={styles.container}>
        <TabList>
          <Tab>Run History</Tab>
          <Tab>Scheduled Runs</Tab>
          <Tab>Configuration</Tab>
          <Tab>Tasks</Tab>
        </TabList>
        <TabPanel className={styles.tabPanel}>
          <RunHistory />
        </TabPanel>
        <TabPanel className={styles.tabPanel}>
          <ScheduleList />
        </TabPanel>
        <TabPanel className={styles.tabPanel}>
          <Configuration />
        </TabPanel>
        <TabPanel className={styles.tabPanel}>
          <Tasks />
        </TabPanel>
      </Tabs>
    );
  }
}
