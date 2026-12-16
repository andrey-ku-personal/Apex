import { TuiTime } from '@taiga-ui/cdk';
import { BrokerScheduleModel } from '../../../models/broker-schedule.model';

export function parseBrokerSchedule(data: string | null): BrokerScheduleModel | null {
  if (!data) {
    return null;
  }

  try {
    return JSON.parse(data) as BrokerScheduleModel;
  } catch {
    return null;
  }
}

export function timeFromString(value?: string): TuiTime | null {
  if (!value) {
    return null;
  }

  const [hours, minutes] = value.split(':');

  return TuiTime.fromAbsoluteMilliseconds((Number(hours) * 60 + Number(minutes)) * 60_000);
}

