package defpackage;

import androidx.room.EntityDeleteOrUpdateAdapter;
import androidx.sqlite.SQLiteStatement;
import androidx.work.Constraints;
import androidx.work.Data;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkTypeConverters;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mh2 extends EntityDeleteOrUpdateAdapter {
    @Override // androidx.room.EntityDeleteOrUpdateAdapter
    public final void bind(SQLiteStatement sQLiteStatement, Object obj) {
        WorkSpec workSpec = (WorkSpec) obj;
        sQLiteStatement.getClass();
        workSpec.getClass();
        sQLiteStatement.mo10bindText(1, workSpec.id);
        sQLiteStatement.mo8bindLong(2, WorkTypeConverters.stateToInt(workSpec.state));
        sQLiteStatement.mo10bindText(3, workSpec.workerClassName);
        sQLiteStatement.mo10bindText(4, workSpec.inputMergerClassName);
        Data.Companion companion = Data.Companion;
        sQLiteStatement.mo6bindBlob(5, companion.toByteArrayInternalV1(workSpec.input));
        sQLiteStatement.mo6bindBlob(6, companion.toByteArrayInternalV1(workSpec.output));
        sQLiteStatement.mo8bindLong(7, workSpec.initialDelay);
        sQLiteStatement.mo8bindLong(8, workSpec.intervalDuration);
        sQLiteStatement.mo8bindLong(9, workSpec.flexDuration);
        sQLiteStatement.mo8bindLong(10, workSpec.runAttemptCount);
        sQLiteStatement.mo8bindLong(11, WorkTypeConverters.backoffPolicyToInt(workSpec.backoffPolicy));
        sQLiteStatement.mo8bindLong(12, workSpec.backoffDelayDuration);
        sQLiteStatement.mo8bindLong(13, workSpec.lastEnqueueTime);
        sQLiteStatement.mo8bindLong(14, workSpec.minimumRetentionDuration);
        sQLiteStatement.mo8bindLong(15, workSpec.scheduleRequestedAt);
        sQLiteStatement.mo8bindLong(16, workSpec.expedited ? 1L : 0L);
        sQLiteStatement.mo8bindLong(17, WorkTypeConverters.outOfQuotaPolicyToInt(workSpec.outOfQuotaPolicy));
        sQLiteStatement.mo8bindLong(18, workSpec.getPeriodCount());
        sQLiteStatement.mo8bindLong(19, workSpec.getGeneration());
        sQLiteStatement.mo8bindLong(20, workSpec.getNextScheduleTimeOverride());
        sQLiteStatement.mo8bindLong(21, workSpec.getNextScheduleTimeOverrideGeneration());
        sQLiteStatement.mo8bindLong(22, workSpec.getStopReason());
        String traceTag = workSpec.getTraceTag();
        if (traceTag == null) {
            sQLiteStatement.mo9bindNull(23);
        } else {
            sQLiteStatement.mo10bindText(23, traceTag);
        }
        Boolean backOffOnSystemInterruptions = workSpec.getBackOffOnSystemInterruptions();
        Integer numValueOf = backOffOnSystemInterruptions != null ? Integer.valueOf(backOffOnSystemInterruptions.booleanValue() ? 1 : 0) : null;
        if (numValueOf == null) {
            sQLiteStatement.mo9bindNull(24);
        } else {
            sQLiteStatement.mo8bindLong(24, numValueOf.intValue());
        }
        Constraints constraints = workSpec.constraints;
        sQLiteStatement.mo8bindLong(25, WorkTypeConverters.networkTypeToInt(constraints.getRequiredNetworkType()));
        sQLiteStatement.mo6bindBlob(26, WorkTypeConverters.a(constraints.b));
        sQLiteStatement.mo8bindLong(27, constraints.requiresCharging() ? 1L : 0L);
        sQLiteStatement.mo8bindLong(28, constraints.requiresDeviceIdle() ? 1L : 0L);
        sQLiteStatement.mo8bindLong(29, constraints.requiresBatteryNotLow() ? 1L : 0L);
        sQLiteStatement.mo8bindLong(30, constraints.requiresStorageNotLow() ? 1L : 0L);
        sQLiteStatement.mo8bindLong(31, constraints.getContentTriggerUpdateDelayMillis());
        sQLiteStatement.mo8bindLong(32, constraints.getContentTriggerMaxDelayMillis());
        sQLiteStatement.mo6bindBlob(33, WorkTypeConverters.setOfTriggersToByteArray(constraints.getContentUriTriggers()));
        sQLiteStatement.mo10bindText(34, workSpec.id);
    }

    @Override // androidx.room.EntityDeleteOrUpdateAdapter
    public final String createQuery() {
        return "UPDATE OR ABORT `WorkSpec` SET `id` = ?,`state` = ?,`worker_class_name` = ?,`input_merger_class_name` = ?,`input` = ?,`output` = ?,`initial_delay` = ?,`interval_duration` = ?,`flex_duration` = ?,`run_attempt_count` = ?,`backoff_policy` = ?,`backoff_delay_duration` = ?,`last_enqueue_time` = ?,`minimum_retention_duration` = ?,`schedule_requested_at` = ?,`run_in_foreground` = ?,`out_of_quota_policy` = ?,`period_count` = ?,`generation` = ?,`next_schedule_time_override` = ?,`next_schedule_time_override_generation` = ?,`stop_reason` = ?,`trace_tag` = ?,`backoff_on_system_interruptions` = ?,`required_network_type` = ?,`required_network_request` = ?,`requires_charging` = ?,`requires_device_idle` = ?,`requires_battery_not_low` = ?,`requires_storage_not_low` = ?,`trigger_content_update_delay` = ?,`trigger_max_content_delay` = ?,`content_uri_triggers` = ? WHERE `id` = ?";
    }
}
