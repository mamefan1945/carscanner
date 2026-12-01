package androidx.work.impl.model;

import androidx.lifecycle.LiveData;
import androidx.room.RoomDatabase;
import androidx.room.coroutines.FlowUtil;
import androidx.room.util.DBUtil;
import androidx.room.util.RelationUtil;
import androidx.room.util.SQLiteStatementUtil;
import androidx.room.util.StringUtil;
import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteStatement;
import androidx.work.BackoffPolicy;
import androidx.work.Constraints;
import androidx.work.Data;
import androidx.work.NetworkType;
import androidx.work.OutOfQuotaPolicy;
import androidx.work.WorkInfo;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkSpecDao_Impl;
import androidx.work.impl.model.WorkTypeConverters;
import defpackage.bp;
import defpackage.eb;
import defpackage.fb;
import defpackage.fy;
import defpackage.hh2;
import defpackage.ib;
import defpackage.ih2;
import defpackage.jh2;
import defpackage.kc;
import defpackage.kh2;
import defpackage.l02;
import defpackage.mh2;
import defpackage.nh2;
import defpackage.oh2;
import defpackage.vs1;
import defpackage.y40;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;
import kotlin.jvm.functions.Function1;
import kotlin.reflect.KClass;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class WorkSpecDao_Impl implements WorkSpecDao {
    public static final Companion Companion = new Companion(0);
    public final RoomDatabase a;
    public final hh2 b;
    public final mh2 c;

    public WorkSpecDao_Impl(RoomDatabase roomDatabase) {
        roomDatabase.getClass();
        this.a = roomDatabase;
        this.b = new hh2();
        this.c = new mh2();
    }

    public final void a(SQLiteConnection sQLiteConnection, ib ibVar) {
        fb fbVar = (fb) ibVar.keySet();
        ib ibVar2 = fbVar.a;
        if (ibVar2.isEmpty()) {
            return;
        }
        if (ibVar.c > 999) {
            RelationUtil.recursiveFetchArrayMap(ibVar, true, new oh2(this, sQLiteConnection, (byte) 0));
            return;
        }
        StringBuilder sb = new StringBuilder();
        sb.append("SELECT `progress`,`work_spec_id` FROM `WorkProgress` WHERE `work_spec_id` IN (");
        StringUtil.appendPlaceholders(sb, ibVar2.c);
        sb.append(")");
        SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare(sb.toString());
        Iterator it = fbVar.iterator();
        int i = 1;
        while (true) {
            eb ebVar = (eb) it;
            if (!ebVar.hasNext()) {
                try {
                    break;
                } catch (Throwable th) {
                    sQLiteStatementPrepare.close();
                    throw th;
                }
            }
            sQLiteStatementPrepare.mo10bindText(i, (String) ebVar.next());
            i++;
        }
        int columnIndex = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "work_spec_id");
        if (columnIndex == -1) {
            sQLiteStatementPrepare.close();
            return;
        }
        while (sQLiteStatementPrepare.step()) {
            List list = (List) ibVar.get(sQLiteStatementPrepare.getText(columnIndex));
            if (list != null) {
                list.add(Data.Companion.fromByteArray(sQLiteStatementPrepare.getBlob(0)));
            }
        }
        sQLiteStatementPrepare.close();
    }

    public final void b(SQLiteConnection sQLiteConnection, ib ibVar) {
        fb fbVar = (fb) ibVar.keySet();
        ib ibVar2 = fbVar.a;
        if (ibVar2.isEmpty()) {
            return;
        }
        if (ibVar.c > 999) {
            RelationUtil.recursiveFetchArrayMap(ibVar, true, new oh2(this, sQLiteConnection, (byte) 1));
            return;
        }
        StringBuilder sb = new StringBuilder();
        sb.append("SELECT `tag`,`work_spec_id` FROM `WorkTag` WHERE `work_spec_id` IN (");
        StringUtil.appendPlaceholders(sb, ibVar2.c);
        sb.append(")");
        SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare(sb.toString());
        Iterator it = fbVar.iterator();
        int i = 1;
        while (true) {
            eb ebVar = (eb) it;
            if (!ebVar.hasNext()) {
                try {
                    break;
                } catch (Throwable th) {
                    sQLiteStatementPrepare.close();
                    throw th;
                }
            }
            sQLiteStatementPrepare.mo10bindText(i, (String) ebVar.next());
            i++;
        }
        int columnIndex = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "work_spec_id");
        if (columnIndex == -1) {
            sQLiteStatementPrepare.close();
            return;
        }
        while (sQLiteStatementPrepare.step()) {
            List list = (List) ibVar.get(sQLiteStatementPrepare.getText(columnIndex));
            if (list != null) {
                list.add(sQLiteStatementPrepare.getText(0));
            }
        }
        sQLiteStatementPrepare.close();
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public int countNonFinishedContentUriTriggerWorkers() {
        return ((Number) DBUtil.performBlocking(this.a, true, false, new vs1((byte) 8))).intValue();
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public void delete(String str) {
        str.getClass();
        DBUtil.performBlocking(this.a, false, true, new fy(str, (byte) 14));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public List<WorkSpec> getAllEligibleWorkSpecsForScheduling(int i) {
        return (List) DBUtil.performBlocking(this.a, true, false, new bp(i, (byte) 1));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public List<String> getAllUnfinishedWork() {
        return (List) DBUtil.performBlocking(this.a, true, false, new vs1((byte) 6));
    }

    public List<String> getAllWorkSpecIds() {
        return (List) DBUtil.performBlocking(this.a, true, false, new vs1((byte) 13));
    }

    public LiveData<List<String>> getAllWorkSpecIdsLiveData() {
        return this.a.getInvalidationTracker().b(new String[]{"workspec"}, true, new vs1((byte) 14));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public List<WorkSpec> getEligibleWorkForScheduling(int i) {
        return (List) DBUtil.performBlocking(this.a, true, false, new bp(i, (byte) 2));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public List<WorkSpec> getEligibleWorkForSchedulingWithContentUris() {
        return (List) DBUtil.performBlocking(this.a, true, false, new vs1((byte) 7));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public List<Data> getInputsFromPrerequisites(String str) {
        str.getClass();
        return (List) DBUtil.performBlocking(this.a, true, false, new fy(str, (byte) 19));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public List<WorkSpec> getRecentlyCompletedWork(final long j) {
        return (List) DBUtil.performBlocking(this.a, true, false, new Function1() { // from class: lh2
            @Override // kotlin.jvm.functions.Function1
            public final Object invoke(Object obj) throws Exception {
                long j2 = j;
                SQLiteConnection sQLiteConnection = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion = WorkSpecDao_Impl.Companion;
                sQLiteConnection.getClass();
                SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare("SELECT * FROM workspec WHERE last_enqueue_time >= ? AND state IN (2, 3, 5) ORDER BY last_enqueue_time DESC");
                try {
                    sQLiteStatementPrepare.mo8bindLong(1, j2);
                    int columnIndexOrThrow = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "id");
                    int columnIndexOrThrow2 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "state");
                    int columnIndexOrThrow3 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "worker_class_name");
                    int columnIndexOrThrow4 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "input_merger_class_name");
                    int columnIndexOrThrow5 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "input");
                    int columnIndexOrThrow6 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "output");
                    int columnIndexOrThrow7 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "initial_delay");
                    int columnIndexOrThrow8 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "interval_duration");
                    int columnIndexOrThrow9 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "flex_duration");
                    int columnIndexOrThrow10 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "run_attempt_count");
                    int columnIndexOrThrow11 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "backoff_policy");
                    int columnIndexOrThrow12 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "backoff_delay_duration");
                    int columnIndexOrThrow13 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "last_enqueue_time");
                    int columnIndexOrThrow14 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "minimum_retention_duration");
                    int columnIndexOrThrow15 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "schedule_requested_at");
                    int columnIndexOrThrow16 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "run_in_foreground");
                    int columnIndexOrThrow17 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "out_of_quota_policy");
                    int columnIndexOrThrow18 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "period_count");
                    int columnIndexOrThrow19 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "generation");
                    int columnIndexOrThrow20 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "next_schedule_time_override");
                    int columnIndexOrThrow21 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "next_schedule_time_override_generation");
                    int columnIndexOrThrow22 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "stop_reason");
                    int columnIndexOrThrow23 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "trace_tag");
                    int columnIndexOrThrow24 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "backoff_on_system_interruptions");
                    int columnIndexOrThrow25 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "required_network_type");
                    int columnIndexOrThrow26 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "required_network_request");
                    int columnIndexOrThrow27 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "requires_charging");
                    int columnIndexOrThrow28 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "requires_device_idle");
                    int columnIndexOrThrow29 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "requires_battery_not_low");
                    int columnIndexOrThrow30 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "requires_storage_not_low");
                    int columnIndexOrThrow31 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "trigger_content_update_delay");
                    int columnIndexOrThrow32 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "trigger_max_content_delay");
                    int columnIndexOrThrow33 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare, "content_uri_triggers");
                    ArrayList arrayList = new ArrayList();
                    while (sQLiteStatementPrepare.step()) {
                        String text = sQLiteStatementPrepare.getText(columnIndexOrThrow);
                        int i = columnIndexOrThrow13;
                        int i2 = columnIndexOrThrow14;
                        WorkInfo.State stateIntToState = WorkTypeConverters.intToState((int) sQLiteStatementPrepare.getLong(columnIndexOrThrow2));
                        String text2 = sQLiteStatementPrepare.getText(columnIndexOrThrow3);
                        String text3 = sQLiteStatementPrepare.getText(columnIndexOrThrow4);
                        byte[] blob = sQLiteStatementPrepare.getBlob(columnIndexOrThrow5);
                        Data.Companion companion2 = Data.Companion;
                        Data dataFromByteArray = companion2.fromByteArray(blob);
                        Data dataFromByteArray2 = companion2.fromByteArray(sQLiteStatementPrepare.getBlob(columnIndexOrThrow6));
                        long j3 = sQLiteStatementPrepare.getLong(columnIndexOrThrow7);
                        long j4 = sQLiteStatementPrepare.getLong(columnIndexOrThrow8);
                        long j5 = sQLiteStatementPrepare.getLong(columnIndexOrThrow9);
                        int i3 = (int) sQLiteStatementPrepare.getLong(columnIndexOrThrow10);
                        int i4 = columnIndexOrThrow;
                        int i5 = columnIndexOrThrow2;
                        BackoffPolicy backoffPolicyIntToBackoffPolicy = WorkTypeConverters.intToBackoffPolicy((int) sQLiteStatementPrepare.getLong(columnIndexOrThrow11));
                        long j6 = sQLiteStatementPrepare.getLong(columnIndexOrThrow12);
                        long j7 = sQLiteStatementPrepare.getLong(i);
                        long j8 = sQLiteStatementPrepare.getLong(i2);
                        int i6 = columnIndexOrThrow15;
                        long j9 = sQLiteStatementPrepare.getLong(i6);
                        columnIndexOrThrow15 = i6;
                        int i7 = columnIndexOrThrow4;
                        int i8 = columnIndexOrThrow16;
                        int i9 = columnIndexOrThrow3;
                        boolean z = ((int) sQLiteStatementPrepare.getLong(i8)) != 0;
                        int i10 = columnIndexOrThrow17;
                        int i11 = columnIndexOrThrow5;
                        OutOfQuotaPolicy outOfQuotaPolicyIntToOutOfQuotaPolicy = WorkTypeConverters.intToOutOfQuotaPolicy((int) sQLiteStatementPrepare.getLong(i10));
                        int i12 = columnIndexOrThrow18;
                        int i13 = (int) sQLiteStatementPrepare.getLong(i12);
                        int i14 = columnIndexOrThrow19;
                        int i15 = (int) sQLiteStatementPrepare.getLong(i14);
                        long j10 = sQLiteStatementPrepare.getLong(columnIndexOrThrow20);
                        int i16 = columnIndexOrThrow21;
                        int i17 = (int) sQLiteStatementPrepare.getLong(i16);
                        int i18 = columnIndexOrThrow22;
                        int i19 = (int) sQLiteStatementPrepare.getLong(i18);
                        int i20 = columnIndexOrThrow23;
                        Boolean boolValueOf = null;
                        String text4 = sQLiteStatementPrepare.isNull(i20) ? null : sQLiteStatementPrepare.getText(i20);
                        int i21 = columnIndexOrThrow24;
                        Integer numValueOf = sQLiteStatementPrepare.isNull(i21) ? null : Integer.valueOf((int) sQLiteStatementPrepare.getLong(i21));
                        if (numValueOf != null) {
                            boolValueOf = Boolean.valueOf(numValueOf.intValue() != 0);
                        }
                        columnIndexOrThrow24 = i21;
                        int i22 = columnIndexOrThrow25;
                        Boolean bool = boolValueOf;
                        NetworkType networkTypeIntToNetworkType = WorkTypeConverters.intToNetworkType((int) sQLiteStatementPrepare.getLong(i22));
                        int i23 = columnIndexOrThrow26;
                        o61 o61VarB = WorkTypeConverters.b(sQLiteStatementPrepare.getBlob(i23));
                        columnIndexOrThrow25 = i22;
                        int i24 = columnIndexOrThrow27;
                        boolean z2 = ((int) sQLiteStatementPrepare.getLong(i24)) != 0;
                        columnIndexOrThrow27 = i24;
                        int i25 = columnIndexOrThrow28;
                        boolean z3 = ((int) sQLiteStatementPrepare.getLong(i25)) != 0;
                        columnIndexOrThrow28 = i25;
                        int i26 = columnIndexOrThrow29;
                        boolean z4 = ((int) sQLiteStatementPrepare.getLong(i26)) != 0;
                        columnIndexOrThrow29 = i26;
                        int i27 = columnIndexOrThrow30;
                        int i28 = columnIndexOrThrow31;
                        int i29 = columnIndexOrThrow32;
                        columnIndexOrThrow31 = i28;
                        int i30 = columnIndexOrThrow33;
                        arrayList.add(new WorkSpec(text, stateIntToState, text2, text3, dataFromByteArray, dataFromByteArray2, j3, j4, j5, new Constraints(o61VarB, networkTypeIntToNetworkType, z2, z3, z4, ((int) sQLiteStatementPrepare.getLong(i27)) != 0, sQLiteStatementPrepare.getLong(i28), sQLiteStatementPrepare.getLong(i29), WorkTypeConverters.byteArrayToSetOfTriggers(sQLiteStatementPrepare.getBlob(i30))), i3, backoffPolicyIntToBackoffPolicy, j6, j7, j8, j9, z, outOfQuotaPolicyIntToOutOfQuotaPolicy, i13, i15, j10, i17, i19, text4, bool));
                        columnIndexOrThrow33 = i30;
                        columnIndexOrThrow32 = i29;
                        columnIndexOrThrow30 = i27;
                        columnIndexOrThrow = i4;
                        columnIndexOrThrow3 = i9;
                        columnIndexOrThrow16 = i8;
                        columnIndexOrThrow13 = i;
                        columnIndexOrThrow2 = i5;
                        columnIndexOrThrow18 = i12;
                        columnIndexOrThrow14 = i2;
                        columnIndexOrThrow5 = i11;
                        columnIndexOrThrow17 = i10;
                        columnIndexOrThrow19 = i14;
                        columnIndexOrThrow21 = i16;
                        columnIndexOrThrow22 = i18;
                        columnIndexOrThrow23 = i20;
                        columnIndexOrThrow26 = i23;
                        columnIndexOrThrow4 = i7;
                    }
                    return arrayList;
                } finally {
                    sQLiteStatementPrepare.close();
                }
            }
        });
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public List<WorkSpec> getRunningWork() {
        return (List) DBUtil.performBlocking(this.a, true, false, new vs1((byte) 15));
    }

    public LiveData<Long> getScheduleRequestedAtLiveData(String str) {
        str.getClass();
        return this.a.getInvalidationTracker().b(new String[]{"workspec"}, false, new fy(str, (byte) 13));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public List<WorkSpec> getScheduledWork() {
        return (List) DBUtil.performBlocking(this.a, true, false, new vs1((byte) 12));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public WorkInfo.State getState(String str) {
        str.getClass();
        return (WorkInfo.State) DBUtil.performBlocking(this.a, true, false, new fy(str, (byte) 25));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public List<String> getUnfinishedWorkWithName(String str) {
        str.getClass();
        return (List) DBUtil.performBlocking(this.a, true, false, new fy(str, (byte) 16));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public List<String> getUnfinishedWorkWithTag(String str) {
        str.getClass();
        return (List) DBUtil.performBlocking(this.a, true, false, new fy(str, (byte) 22));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public WorkSpec getWorkSpec(String str) {
        str.getClass();
        return (WorkSpec) DBUtil.performBlocking(this.a, true, false, new fy(str, (byte) 24));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public List<WorkSpec.IdAndState> getWorkSpecIdAndStatesForName(String str) {
        str.getClass();
        return (List) DBUtil.performBlocking(this.a, true, false, new fy(str, (byte) 15));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public Flow<List<WorkSpec.WorkInfoPojo>> getWorkStatusPojoFlowDataForIds(List<String> list) {
        list.getClass();
        StringBuilder sb = new StringBuilder();
        sb.append("SELECT id, state, output, run_attempt_count, generation, required_network_type, required_network_request, requires_charging, requires_device_idle, requires_battery_not_low, requires_storage_not_low, trigger_content_update_delay, trigger_max_content_delay, content_uri_triggers, initial_delay, interval_duration, flex_duration, backoff_policy, backoff_delay_duration, last_enqueue_time, period_count, next_schedule_time_override, stop_reason FROM workspec WHERE id IN (");
        StringUtil.appendPlaceholders(sb, list.size());
        sb.append(")");
        jh2 jh2Var = new jh2(sb.toString(), list, this, (byte) 0);
        return FlowUtil.createFlow(this.a, true, new String[]{"WorkTag", "WorkProgress", "workspec"}, jh2Var);
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public Flow<List<WorkSpec.WorkInfoPojo>> getWorkStatusPojoFlowForName(String str) {
        str.getClass();
        ih2 ih2Var = new ih2(str, this, (byte) 3);
        return FlowUtil.createFlow(this.a, true, new String[]{"WorkTag", "WorkProgress", "workspec", "workname"}, ih2Var);
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public Flow<List<WorkSpec.WorkInfoPojo>> getWorkStatusPojoFlowForTag(String str) {
        str.getClass();
        ih2 ih2Var = new ih2(str, this, (byte) 0);
        return FlowUtil.createFlow(this.a, true, new String[]{"WorkTag", "WorkProgress", "workspec", "worktag"}, ih2Var);
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public WorkSpec.WorkInfoPojo getWorkStatusPojoForId(String str) {
        str.getClass();
        return (WorkSpec.WorkInfoPojo) DBUtil.performBlocking(this.a, true, true, new ih2(str, this, (byte) 4));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public List<WorkSpec.WorkInfoPojo> getWorkStatusPojoForIds(List<String> list) {
        list.getClass();
        StringBuilder sb = new StringBuilder();
        sb.append("SELECT id, state, output, run_attempt_count, generation, required_network_type, required_network_request, requires_charging, requires_device_idle, requires_battery_not_low, requires_storage_not_low, trigger_content_update_delay, trigger_max_content_delay, content_uri_triggers, initial_delay, interval_duration, flex_duration, backoff_policy, backoff_delay_duration, last_enqueue_time, period_count, next_schedule_time_override, stop_reason FROM workspec WHERE id IN (");
        StringUtil.appendPlaceholders(sb, list.size());
        sb.append(")");
        return (List) DBUtil.performBlocking(this.a, true, true, new jh2(sb.toString(), list, this, (byte) 2));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public List<WorkSpec.WorkInfoPojo> getWorkStatusPojoForName(String str) {
        str.getClass();
        return (List) DBUtil.performBlocking(this.a, true, true, new ih2(str, this, (byte) 2));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public List<WorkSpec.WorkInfoPojo> getWorkStatusPojoForTag(String str) {
        str.getClass();
        return (List) DBUtil.performBlocking(this.a, true, true, new ih2(str, this, (byte) 1));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public LiveData<List<WorkSpec.WorkInfoPojo>> getWorkStatusPojoLiveDataForIds(List<String> list) {
        list.getClass();
        StringBuilder sb = new StringBuilder();
        sb.append("SELECT id, state, output, run_attempt_count, generation, required_network_type, required_network_request, requires_charging, requires_device_idle, requires_battery_not_low, requires_storage_not_low, trigger_content_update_delay, trigger_max_content_delay, content_uri_triggers, initial_delay, interval_duration, flex_duration, backoff_policy, backoff_delay_duration, last_enqueue_time, period_count, next_schedule_time_override, stop_reason FROM workspec WHERE id IN (");
        StringUtil.appendPlaceholders(sb, list.size());
        sb.append(")");
        return this.a.getInvalidationTracker().b(new String[]{"WorkTag", "WorkProgress", "workspec"}, true, new jh2(sb.toString(), list, this, (byte) 1));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public LiveData<List<WorkSpec.WorkInfoPojo>> getWorkStatusPojoLiveDataForName(String str) {
        str.getClass();
        return this.a.getInvalidationTracker().b(new String[]{"WorkTag", "WorkProgress", "workspec", "workname"}, true, new ih2(str, this, (byte) 6));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public LiveData<List<WorkSpec.WorkInfoPojo>> getWorkStatusPojoLiveDataForTag(String str) {
        str.getClass();
        return this.a.getInvalidationTracker().b(new String[]{"WorkTag", "WorkProgress", "workspec", "worktag"}, true, new ih2(str, this, (byte) 5));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public Flow<Boolean> hasUnfinishedWorkFlow() {
        vs1 vs1Var = new vs1((byte) 10);
        return FlowUtil.createFlow(this.a, false, new String[]{"workspec"}, vs1Var);
    }

    public void incrementGeneration(String str) {
        str.getClass();
        DBUtil.performBlocking(this.a, false, true, new fy(str, (byte) 20));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public void incrementPeriodCount(String str) {
        str.getClass();
        DBUtil.performBlocking(this.a, false, true, new fy(str, (byte) 18));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public int incrementWorkSpecRunAttemptCount(String str) {
        str.getClass();
        return ((Number) DBUtil.performBlocking(this.a, false, true, new fy(str, (byte) 23))).intValue();
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public void insertWorkSpec(WorkSpec workSpec) {
        workSpec.getClass();
        DBUtil.performBlocking(this.a, false, true, new kh2(this, workSpec, (byte) 1));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public int markWorkSpecScheduled(String str, long j) {
        str.getClass();
        return ((Number) DBUtil.performBlocking(this.a, false, true, new nh2(j, str, (byte) 1))).intValue();
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public void pruneFinishedWorkWithZeroDependentsIgnoringKeepForAtLeast() {
        DBUtil.performBlocking(this.a, false, true, new vs1((byte) 9));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public int resetScheduledState() {
        return ((Number) DBUtil.performBlocking(this.a, false, true, new vs1((byte) 11))).intValue();
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public void resetWorkSpecNextScheduleTimeOverride(String str, int i) {
        str.getClass();
        DBUtil.performBlocking(this.a, false, true, new l02(str, i, (byte) 3));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public int resetWorkSpecRunAttemptCount(String str) {
        str.getClass();
        return ((Number) DBUtil.performBlocking(this.a, false, true, new fy(str, (byte) 17))).intValue();
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public int setCancelledState(String str) {
        str.getClass();
        return ((Number) DBUtil.performBlocking(this.a, false, true, new fy(str, (byte) 21))).intValue();
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public void setLastEnqueueTime(String str, long j) {
        str.getClass();
        DBUtil.performBlocking(this.a, false, true, new nh2(j, str, (byte) 2));
    }

    public void setNextScheduleTimeOverride(String str, long j) {
        str.getClass();
        DBUtil.performBlocking(this.a, false, true, new nh2(j, str, (byte) 0));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public void setOutput(String str, Data data) {
        str.getClass();
        data.getClass();
        DBUtil.performBlocking(this.a, false, true, new kc(data, str, (byte) 13));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public int setState(WorkInfo.State state, String str) {
        state.getClass();
        str.getClass();
        return ((Number) DBUtil.performBlocking(this.a, false, true, new kc(state, str, (byte) 14))).intValue();
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public void setStopReason(String str, int i) {
        str.getClass();
        DBUtil.performBlocking(this.a, false, true, new l02(i, str));
    }

    @Override // androidx.work.impl.model.WorkSpecDao
    public void updateWorkSpec(WorkSpec workSpec) {
        workSpec.getClass();
        DBUtil.performBlocking(this.a, false, true, new kh2(this, workSpec, (byte) 0));
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        public final List<KClass<?>> getRequiredConverters() {
            return y40.INSTANCE;
        }

        private Companion() {
        }
    }
}
