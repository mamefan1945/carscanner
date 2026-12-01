package defpackage;

import androidx.room.util.SQLiteConnectionUtil;
import androidx.room.util.SQLiteStatementUtil;
import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteStatement;
import androidx.work.BackoffPolicy;
import androidx.work.Constraints;
import androidx.work.Data;
import androidx.work.OutOfQuotaPolicy;
import androidx.work.WorkInfo;
import androidx.work.impl.WorkDatabase;
import androidx.work.impl.model.DependencyDao_Impl;
import androidx.work.impl.model.PreferenceDao_Impl;
import androidx.work.impl.model.SystemIdInfoDao_Impl;
import androidx.work.impl.model.WorkNameDao_Impl;
import androidx.work.impl.model.WorkProgressDao_Impl;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkSpecDao_Impl;
import androidx.work.impl.model.WorkTagDao_Impl;
import androidx.work.impl.model.WorkTypeConverters;
import java.util.ArrayList;
import java.util.List;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class fy implements Function1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ String b;

    public /* synthetic */ fy(String str, byte b) {
        this.a = b;
        this.b = str;
    }

    /* JADX WARN: Code duplicated, block: B:225:0x0556  */
    /* JADX WARN: Code duplicated, block: B:43:0x00b6  */
    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) throws Exception {
        Long lValueOf;
        Long lValueOf2;
        Data dataFromByteArray;
        Long lValueOf3;
        WorkSpec workSpec;
        WorkInfo.State stateIntToState;
        byte b = this.a;
        String str = this.b;
        switch (b) {
            case 0:
                SQLiteConnection sQLiteConnection = (SQLiteConnection) obj;
                DependencyDao_Impl.Companion companion = DependencyDao_Impl.Companion;
                sQLiteConnection.getClass();
                SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare("SELECT work_spec_id FROM dependency WHERE prerequisite_id=?");
                try {
                    sQLiteStatementPrepare.mo10bindText(1, str);
                    ArrayList arrayList = new ArrayList();
                    while (sQLiteStatementPrepare.step()) {
                        arrayList.add(sQLiteStatementPrepare.getText(0));
                    }
                    sQLiteStatementPrepare.close();
                    return arrayList;
                } catch (Throwable th) {
                    sQLiteStatementPrepare.close();
                    throw th;
                }
            case 1:
                SQLiteConnection sQLiteConnection2 = (SQLiteConnection) obj;
                DependencyDao_Impl.Companion companion2 = DependencyDao_Impl.Companion;
                sQLiteConnection2.getClass();
                SQLiteStatement sQLiteStatementPrepare2 = sQLiteConnection2.prepare("SELECT COUNT(*)>0 FROM dependency WHERE prerequisite_id=?");
                try {
                    sQLiteStatementPrepare2.mo10bindText(1, str);
                    return Boolean.valueOf(sQLiteStatementPrepare2.step() && ((int) sQLiteStatementPrepare2.getLong(0)) != 0);
                } finally {
                    sQLiteStatementPrepare2.close();
                }
            case 2:
                SQLiteConnection sQLiteConnection3 = (SQLiteConnection) obj;
                DependencyDao_Impl.Companion companion3 = DependencyDao_Impl.Companion;
                sQLiteConnection3.getClass();
                SQLiteStatement sQLiteStatementPrepare3 = sQLiteConnection3.prepare("SELECT COUNT(*)=0 FROM dependency WHERE work_spec_id=? AND prerequisite_id IN (SELECT id FROM workspec WHERE state!=2)");
                try {
                    sQLiteStatementPrepare3.mo10bindText(1, str);
                    return Boolean.valueOf(sQLiteStatementPrepare3.step() && ((int) sQLiteStatementPrepare3.getLong(0)) != 0);
                } finally {
                    sQLiteStatementPrepare3.close();
                }
            case 3:
                SQLiteConnection sQLiteConnection4 = (SQLiteConnection) obj;
                DependencyDao_Impl.Companion companion4 = DependencyDao_Impl.Companion;
                sQLiteConnection4.getClass();
                SQLiteStatement sQLiteStatementPrepare4 = sQLiteConnection4.prepare("SELECT prerequisite_id FROM dependency WHERE work_spec_id=?");
                try {
                    sQLiteStatementPrepare4.mo10bindText(1, str);
                    ArrayList arrayList2 = new ArrayList();
                    while (sQLiteStatementPrepare4.step()) {
                        arrayList2.add(sQLiteStatementPrepare4.getText(0));
                    }
                    sQLiteStatementPrepare4.close();
                    return arrayList2;
                } catch (Throwable th2) {
                    sQLiteStatementPrepare4.close();
                    throw th2;
                }
            case 4:
                SQLiteConnection sQLiteConnection5 = (SQLiteConnection) obj;
                PreferenceDao_Impl.Companion companion5 = PreferenceDao_Impl.Companion;
                sQLiteConnection5.getClass();
                SQLiteStatement sQLiteStatementPrepare5 = sQLiteConnection5.prepare("SELECT long_value FROM Preference where `key`=?");
                try {
                    sQLiteStatementPrepare5.mo10bindText(1, str);
                    if (sQLiteStatementPrepare5.step() && !sQLiteStatementPrepare5.isNull(0)) {
                        lValueOf = Long.valueOf(sQLiteStatementPrepare5.getLong(0));
                        break;
                    } else {
                        lValueOf = null;
                    }
                    return lValueOf;
                } finally {
                    sQLiteStatementPrepare5.close();
                }
            case 5:
                SQLiteConnection sQLiteConnection6 = (SQLiteConnection) obj;
                PreferenceDao_Impl.Companion companion6 = PreferenceDao_Impl.Companion;
                sQLiteConnection6.getClass();
                SQLiteStatement sQLiteStatementPrepare6 = sQLiteConnection6.prepare("SELECT long_value FROM Preference where `key`=?");
                try {
                    sQLiteStatementPrepare6.mo10bindText(1, str);
                    if (sQLiteStatementPrepare6.step() && !sQLiteStatementPrepare6.isNull(0)) {
                        lValueOf2 = Long.valueOf(sQLiteStatementPrepare6.getLong(0));
                        break;
                    } else {
                        lValueOf2 = null;
                    }
                    return lValueOf2;
                } finally {
                    sQLiteStatementPrepare6.close();
                }
            case 6:
                WorkDatabase workDatabase = (WorkDatabase) obj;
                workDatabase.getClass();
                Object objApply = WorkSpec.WORK_INFO_MAPPER.apply(workDatabase.h().getWorkStatusPojoForName(str));
                objApply.getClass();
                return (List) objApply;
            case 7:
                WorkDatabase workDatabase2 = (WorkDatabase) obj;
                workDatabase2.getClass();
                Object objApply2 = WorkSpec.WORK_INFO_MAPPER.apply(workDatabase2.h().getWorkStatusPojoForTag(str));
                objApply2.getClass();
                return (List) objApply2;
            case 8:
                SQLiteConnection sQLiteConnection7 = (SQLiteConnection) obj;
                SystemIdInfoDao_Impl.Companion companion7 = SystemIdInfoDao_Impl.Companion;
                sQLiteConnection7.getClass();
                SQLiteStatement sQLiteStatementPrepare7 = sQLiteConnection7.prepare("DELETE FROM SystemIdInfo where work_spec_id=?");
                try {
                    sQLiteStatementPrepare7.mo10bindText(1, str);
                    sQLiteStatementPrepare7.step();
                    return w82.INSTANCE;
                } finally {
                    sQLiteStatementPrepare7.close();
                }
            case 9:
                SQLiteConnection sQLiteConnection8 = (SQLiteConnection) obj;
                WorkNameDao_Impl.Companion companion8 = WorkNameDao_Impl.Companion;
                sQLiteConnection8.getClass();
                SQLiteStatement sQLiteStatementPrepare8 = sQLiteConnection8.prepare("SELECT work_spec_id FROM workname WHERE name=?");
                try {
                    sQLiteStatementPrepare8.mo10bindText(1, str);
                    ArrayList arrayList3 = new ArrayList();
                    while (sQLiteStatementPrepare8.step()) {
                        arrayList3.add(sQLiteStatementPrepare8.getText(0));
                    }
                    sQLiteStatementPrepare8.close();
                    return arrayList3;
                } catch (Throwable th3) {
                    sQLiteStatementPrepare8.close();
                    throw th3;
                }
            case 10:
                SQLiteConnection sQLiteConnection9 = (SQLiteConnection) obj;
                WorkNameDao_Impl.Companion companion9 = WorkNameDao_Impl.Companion;
                sQLiteConnection9.getClass();
                SQLiteStatement sQLiteStatementPrepare9 = sQLiteConnection9.prepare("SELECT name FROM workname WHERE work_spec_id=?");
                try {
                    sQLiteStatementPrepare9.mo10bindText(1, str);
                    ArrayList arrayList4 = new ArrayList();
                    while (sQLiteStatementPrepare9.step()) {
                        arrayList4.add(sQLiteStatementPrepare9.getText(0));
                    }
                    sQLiteStatementPrepare9.close();
                    return arrayList4;
                } catch (Throwable th4) {
                    sQLiteStatementPrepare9.close();
                    throw th4;
                }
            case 11:
                SQLiteConnection sQLiteConnection10 = (SQLiteConnection) obj;
                WorkProgressDao_Impl.Companion companion10 = WorkProgressDao_Impl.Companion;
                sQLiteConnection10.getClass();
                SQLiteStatement sQLiteStatementPrepare10 = sQLiteConnection10.prepare("SELECT progress FROM WorkProgress WHERE work_spec_id=?");
                try {
                    sQLiteStatementPrepare10.mo10bindText(1, str);
                    if (sQLiteStatementPrepare10.step()) {
                        byte[] blob = sQLiteStatementPrepare10.isNull(0) ? null : sQLiteStatementPrepare10.getBlob(0);
                        if (blob != null) {
                            dataFromByteArray = Data.Companion.fromByteArray(blob);
                        } else {
                            dataFromByteArray = null;
                        }
                        break;
                    } else {
                        dataFromByteArray = null;
                    }
                    return dataFromByteArray;
                } finally {
                    sQLiteStatementPrepare10.close();
                }
            case 12:
                SQLiteConnection sQLiteConnection11 = (SQLiteConnection) obj;
                WorkProgressDao_Impl.Companion companion11 = WorkProgressDao_Impl.Companion;
                sQLiteConnection11.getClass();
                SQLiteStatement sQLiteStatementPrepare11 = sQLiteConnection11.prepare("DELETE from WorkProgress where work_spec_id=?");
                try {
                    sQLiteStatementPrepare11.mo10bindText(1, str);
                    sQLiteStatementPrepare11.step();
                    return w82.INSTANCE;
                } finally {
                    sQLiteStatementPrepare11.close();
                }
            case 13:
                SQLiteConnection sQLiteConnection12 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion12 = WorkSpecDao_Impl.Companion;
                sQLiteConnection12.getClass();
                SQLiteStatement sQLiteStatementPrepare12 = sQLiteConnection12.prepare("SELECT schedule_requested_at FROM workspec WHERE id=?");
                try {
                    sQLiteStatementPrepare12.mo10bindText(1, str);
                    if (sQLiteStatementPrepare12.step() && !sQLiteStatementPrepare12.isNull(0)) {
                        lValueOf3 = Long.valueOf(sQLiteStatementPrepare12.getLong(0));
                        break;
                    } else {
                        lValueOf3 = null;
                    }
                    return lValueOf3;
                } finally {
                    sQLiteStatementPrepare12.close();
                }
            case 14:
                SQLiteConnection sQLiteConnection13 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion13 = WorkSpecDao_Impl.Companion;
                sQLiteConnection13.getClass();
                SQLiteStatement sQLiteStatementPrepare13 = sQLiteConnection13.prepare("DELETE FROM workspec WHERE id=?");
                try {
                    sQLiteStatementPrepare13.mo10bindText(1, str);
                    sQLiteStatementPrepare13.step();
                    return w82.INSTANCE;
                } finally {
                    sQLiteStatementPrepare13.close();
                }
            case 15:
                SQLiteConnection sQLiteConnection14 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion14 = WorkSpecDao_Impl.Companion;
                sQLiteConnection14.getClass();
                SQLiteStatement sQLiteStatementPrepare14 = sQLiteConnection14.prepare("SELECT id, state FROM workspec WHERE id IN (SELECT work_spec_id FROM workname WHERE name=?)");
                try {
                    sQLiteStatementPrepare14.mo10bindText(1, str);
                    ArrayList arrayList5 = new ArrayList();
                    while (sQLiteStatementPrepare14.step()) {
                        arrayList5.add(new WorkSpec.IdAndState(sQLiteStatementPrepare14.getText(0), WorkTypeConverters.intToState((int) sQLiteStatementPrepare14.getLong(1))));
                    }
                    sQLiteStatementPrepare14.close();
                    return arrayList5;
                } catch (Throwable th5) {
                    sQLiteStatementPrepare14.close();
                    throw th5;
                }
            case 16:
                SQLiteConnection sQLiteConnection15 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion15 = WorkSpecDao_Impl.Companion;
                sQLiteConnection15.getClass();
                SQLiteStatement sQLiteStatementPrepare15 = sQLiteConnection15.prepare("SELECT id FROM workspec WHERE state NOT IN (2, 3, 5) AND id IN (SELECT work_spec_id FROM workname WHERE name=?)");
                try {
                    sQLiteStatementPrepare15.mo10bindText(1, str);
                    ArrayList arrayList6 = new ArrayList();
                    while (sQLiteStatementPrepare15.step()) {
                        arrayList6.add(sQLiteStatementPrepare15.getText(0));
                    }
                    sQLiteStatementPrepare15.close();
                    return arrayList6;
                } catch (Throwable th6) {
                    sQLiteStatementPrepare15.close();
                    throw th6;
                }
            case 17:
                SQLiteConnection sQLiteConnection16 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion16 = WorkSpecDao_Impl.Companion;
                sQLiteConnection16.getClass();
                SQLiteStatement sQLiteStatementPrepare16 = sQLiteConnection16.prepare("UPDATE workspec SET run_attempt_count=0 WHERE id=?");
                try {
                    sQLiteStatementPrepare16.mo10bindText(1, str);
                    sQLiteStatementPrepare16.step();
                    return Integer.valueOf(SQLiteConnectionUtil.getTotalChangedRows(sQLiteConnection16));
                } finally {
                    sQLiteStatementPrepare16.close();
                }
            case 18:
                SQLiteConnection sQLiteConnection17 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion17 = WorkSpecDao_Impl.Companion;
                sQLiteConnection17.getClass();
                SQLiteStatement sQLiteStatementPrepare17 = sQLiteConnection17.prepare("UPDATE workspec SET period_count=period_count+1 WHERE id=?");
                try {
                    sQLiteStatementPrepare17.mo10bindText(1, str);
                    sQLiteStatementPrepare17.step();
                    return w82.INSTANCE;
                } finally {
                    sQLiteStatementPrepare17.close();
                }
            case 19:
                SQLiteConnection sQLiteConnection18 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion18 = WorkSpecDao_Impl.Companion;
                sQLiteConnection18.getClass();
                SQLiteStatement sQLiteStatementPrepare18 = sQLiteConnection18.prepare("SELECT output FROM workspec WHERE id IN\n             (SELECT prerequisite_id FROM dependency WHERE work_spec_id=?)");
                try {
                    sQLiteStatementPrepare18.mo10bindText(1, str);
                    ArrayList arrayList7 = new ArrayList();
                    while (sQLiteStatementPrepare18.step()) {
                        arrayList7.add(Data.Companion.fromByteArray(sQLiteStatementPrepare18.getBlob(0)));
                    }
                    sQLiteStatementPrepare18.close();
                    return arrayList7;
                } catch (Throwable th7) {
                    sQLiteStatementPrepare18.close();
                    throw th7;
                }
            case 20:
                SQLiteConnection sQLiteConnection19 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion19 = WorkSpecDao_Impl.Companion;
                sQLiteConnection19.getClass();
                SQLiteStatement sQLiteStatementPrepare19 = sQLiteConnection19.prepare("UPDATE workspec SET generation=generation+1 WHERE id=?");
                try {
                    sQLiteStatementPrepare19.mo10bindText(1, str);
                    sQLiteStatementPrepare19.step();
                    return w82.INSTANCE;
                } finally {
                    sQLiteStatementPrepare19.close();
                }
            case 21:
                SQLiteConnection sQLiteConnection20 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion20 = WorkSpecDao_Impl.Companion;
                sQLiteConnection20.getClass();
                SQLiteStatement sQLiteStatementPrepare20 = sQLiteConnection20.prepare("UPDATE workspec SET stop_reason = CASE WHEN state=1 THEN 1 ELSE -256 END, state=5 WHERE id=?");
                try {
                    sQLiteStatementPrepare20.mo10bindText(1, str);
                    sQLiteStatementPrepare20.step();
                    return Integer.valueOf(SQLiteConnectionUtil.getTotalChangedRows(sQLiteConnection20));
                } finally {
                    sQLiteStatementPrepare20.close();
                }
            case 22:
                SQLiteConnection sQLiteConnection21 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion21 = WorkSpecDao_Impl.Companion;
                sQLiteConnection21.getClass();
                SQLiteStatement sQLiteStatementPrepare21 = sQLiteConnection21.prepare("SELECT id FROM workspec WHERE state NOT IN (2, 3, 5) AND id IN (SELECT work_spec_id FROM worktag WHERE tag=?)");
                try {
                    sQLiteStatementPrepare21.mo10bindText(1, str);
                    ArrayList arrayList8 = new ArrayList();
                    while (sQLiteStatementPrepare21.step()) {
                        arrayList8.add(sQLiteStatementPrepare21.getText(0));
                    }
                    sQLiteStatementPrepare21.close();
                    return arrayList8;
                } catch (Throwable th8) {
                    sQLiteStatementPrepare21.close();
                    throw th8;
                }
            case 23:
                SQLiteConnection sQLiteConnection22 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion22 = WorkSpecDao_Impl.Companion;
                sQLiteConnection22.getClass();
                SQLiteStatement sQLiteStatementPrepare22 = sQLiteConnection22.prepare("UPDATE workspec SET run_attempt_count=run_attempt_count+1 WHERE id=?");
                try {
                    sQLiteStatementPrepare22.mo10bindText(1, str);
                    sQLiteStatementPrepare22.step();
                    return Integer.valueOf(SQLiteConnectionUtil.getTotalChangedRows(sQLiteConnection22));
                } finally {
                    sQLiteStatementPrepare22.close();
                }
            case 24:
                SQLiteConnection sQLiteConnection23 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion23 = WorkSpecDao_Impl.Companion;
                sQLiteConnection23.getClass();
                SQLiteStatement sQLiteStatementPrepare23 = sQLiteConnection23.prepare("SELECT * FROM workspec WHERE id=?");
                try {
                    sQLiteStatementPrepare23.mo10bindText(1, str);
                    int columnIndexOrThrow = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "id");
                    int columnIndexOrThrow2 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "state");
                    int columnIndexOrThrow3 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "worker_class_name");
                    int columnIndexOrThrow4 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "input_merger_class_name");
                    int columnIndexOrThrow5 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "input");
                    int columnIndexOrThrow6 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "output");
                    int columnIndexOrThrow7 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "initial_delay");
                    int columnIndexOrThrow8 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "interval_duration");
                    int columnIndexOrThrow9 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "flex_duration");
                    int columnIndexOrThrow10 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "run_attempt_count");
                    int columnIndexOrThrow11 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "backoff_policy");
                    int columnIndexOrThrow12 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "backoff_delay_duration");
                    int columnIndexOrThrow13 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "last_enqueue_time");
                    int columnIndexOrThrow14 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "minimum_retention_duration");
                    int columnIndexOrThrow15 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "schedule_requested_at");
                    int columnIndexOrThrow16 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "run_in_foreground");
                    int columnIndexOrThrow17 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "out_of_quota_policy");
                    int columnIndexOrThrow18 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "period_count");
                    int columnIndexOrThrow19 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "generation");
                    int columnIndexOrThrow20 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "next_schedule_time_override");
                    int columnIndexOrThrow21 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "next_schedule_time_override_generation");
                    int columnIndexOrThrow22 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "stop_reason");
                    int columnIndexOrThrow23 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "trace_tag");
                    int columnIndexOrThrow24 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "backoff_on_system_interruptions");
                    int columnIndexOrThrow25 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "required_network_type");
                    int columnIndexOrThrow26 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "required_network_request");
                    int columnIndexOrThrow27 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "requires_charging");
                    int columnIndexOrThrow28 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "requires_device_idle");
                    int columnIndexOrThrow29 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "requires_battery_not_low");
                    int columnIndexOrThrow30 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "requires_storage_not_low");
                    int columnIndexOrThrow31 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "trigger_content_update_delay");
                    int columnIndexOrThrow32 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "trigger_max_content_delay");
                    int columnIndexOrThrow33 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare23, "content_uri_triggers");
                    if (sQLiteStatementPrepare23.step()) {
                        String text = sQLiteStatementPrepare23.getText(columnIndexOrThrow);
                        WorkInfo.State stateIntToState2 = WorkTypeConverters.intToState((int) sQLiteStatementPrepare23.getLong(columnIndexOrThrow2));
                        String text2 = sQLiteStatementPrepare23.getText(columnIndexOrThrow3);
                        String text3 = sQLiteStatementPrepare23.getText(columnIndexOrThrow4);
                        byte[] blob2 = sQLiteStatementPrepare23.getBlob(columnIndexOrThrow5);
                        Data.Companion companion24 = Data.Companion;
                        Data dataFromByteArray2 = companion24.fromByteArray(blob2);
                        Data dataFromByteArray3 = companion24.fromByteArray(sQLiteStatementPrepare23.getBlob(columnIndexOrThrow6));
                        long j = sQLiteStatementPrepare23.getLong(columnIndexOrThrow7);
                        long j2 = sQLiteStatementPrepare23.getLong(columnIndexOrThrow8);
                        long j3 = sQLiteStatementPrepare23.getLong(columnIndexOrThrow9);
                        int i = (int) sQLiteStatementPrepare23.getLong(columnIndexOrThrow10);
                        BackoffPolicy backoffPolicyIntToBackoffPolicy = WorkTypeConverters.intToBackoffPolicy((int) sQLiteStatementPrepare23.getLong(columnIndexOrThrow11));
                        long j4 = sQLiteStatementPrepare23.getLong(columnIndexOrThrow12);
                        long j5 = sQLiteStatementPrepare23.getLong(columnIndexOrThrow13);
                        long j6 = sQLiteStatementPrepare23.getLong(columnIndexOrThrow14);
                        long j7 = sQLiteStatementPrepare23.getLong(columnIndexOrThrow15);
                        boolean z = ((int) sQLiteStatementPrepare23.getLong(columnIndexOrThrow16)) != 0;
                        OutOfQuotaPolicy outOfQuotaPolicyIntToOutOfQuotaPolicy = WorkTypeConverters.intToOutOfQuotaPolicy((int) sQLiteStatementPrepare23.getLong(columnIndexOrThrow17));
                        int i2 = (int) sQLiteStatementPrepare23.getLong(columnIndexOrThrow18);
                        int i3 = (int) sQLiteStatementPrepare23.getLong(columnIndexOrThrow19);
                        long j8 = sQLiteStatementPrepare23.getLong(columnIndexOrThrow20);
                        int i4 = (int) sQLiteStatementPrepare23.getLong(columnIndexOrThrow21);
                        int i5 = (int) sQLiteStatementPrepare23.getLong(columnIndexOrThrow22);
                        String text4 = sQLiteStatementPrepare23.isNull(columnIndexOrThrow23) ? null : sQLiteStatementPrepare23.getText(columnIndexOrThrow23);
                        Integer numValueOf = sQLiteStatementPrepare23.isNull(columnIndexOrThrow24) ? null : Integer.valueOf((int) sQLiteStatementPrepare23.getLong(columnIndexOrThrow24));
                        workSpec = new WorkSpec(text, stateIntToState2, text2, text3, dataFromByteArray2, dataFromByteArray3, j, j2, j3, new Constraints(WorkTypeConverters.b(sQLiteStatementPrepare23.getBlob(columnIndexOrThrow26)), WorkTypeConverters.intToNetworkType((int) sQLiteStatementPrepare23.getLong(columnIndexOrThrow25)), ((int) sQLiteStatementPrepare23.getLong(columnIndexOrThrow27)) != 0, ((int) sQLiteStatementPrepare23.getLong(columnIndexOrThrow28)) != 0, ((int) sQLiteStatementPrepare23.getLong(columnIndexOrThrow29)) != 0, ((int) sQLiteStatementPrepare23.getLong(columnIndexOrThrow30)) != 0, sQLiteStatementPrepare23.getLong(columnIndexOrThrow31), sQLiteStatementPrepare23.getLong(columnIndexOrThrow32), WorkTypeConverters.byteArrayToSetOfTriggers(sQLiteStatementPrepare23.getBlob(columnIndexOrThrow33))), i, backoffPolicyIntToBackoffPolicy, j4, j5, j6, j7, z, outOfQuotaPolicyIntToOutOfQuotaPolicy, i2, i3, j8, i4, i5, text4, numValueOf != null ? Boolean.valueOf(numValueOf.intValue() != 0) : null);
                    } else {
                        workSpec = null;
                    }
                    return workSpec;
                } finally {
                    sQLiteStatementPrepare23.close();
                }
            case 25:
                SQLiteConnection sQLiteConnection24 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion25 = WorkSpecDao_Impl.Companion;
                sQLiteConnection24.getClass();
                SQLiteStatement sQLiteStatementPrepare24 = sQLiteConnection24.prepare("SELECT state FROM workspec WHERE id=?");
                try {
                    sQLiteStatementPrepare24.mo10bindText(1, str);
                    if (sQLiteStatementPrepare24.step()) {
                        Integer numValueOf2 = sQLiteStatementPrepare24.isNull(0) ? null : Integer.valueOf((int) sQLiteStatementPrepare24.getLong(0));
                        if (numValueOf2 != null) {
                            stateIntToState = WorkTypeConverters.intToState(numValueOf2.intValue());
                        } else {
                            stateIntToState = null;
                        }
                        break;
                    } else {
                        stateIntToState = null;
                    }
                    return stateIntToState;
                } finally {
                    sQLiteStatementPrepare24.close();
                }
            case 26:
                SQLiteConnection sQLiteConnection25 = (SQLiteConnection) obj;
                WorkTagDao_Impl.Companion companion26 = WorkTagDao_Impl.Companion;
                sQLiteConnection25.getClass();
                SQLiteStatement sQLiteStatementPrepare25 = sQLiteConnection25.prepare("DELETE FROM worktag WHERE work_spec_id=?");
                try {
                    sQLiteStatementPrepare25.mo10bindText(1, str);
                    sQLiteStatementPrepare25.step();
                    return w82.INSTANCE;
                } finally {
                    sQLiteStatementPrepare25.close();
                }
            case 27:
                SQLiteConnection sQLiteConnection26 = (SQLiteConnection) obj;
                WorkTagDao_Impl.Companion companion27 = WorkTagDao_Impl.Companion;
                sQLiteConnection26.getClass();
                SQLiteStatement sQLiteStatementPrepare26 = sQLiteConnection26.prepare("SELECT DISTINCT tag FROM worktag WHERE work_spec_id=?");
                try {
                    sQLiteStatementPrepare26.mo10bindText(1, str);
                    ArrayList arrayList9 = new ArrayList();
                    while (sQLiteStatementPrepare26.step()) {
                        arrayList9.add(sQLiteStatementPrepare26.getText(0));
                    }
                    sQLiteStatementPrepare26.close();
                    return arrayList9;
                } catch (Throwable th9) {
                    sQLiteStatementPrepare26.close();
                    throw th9;
                }
            default:
                SQLiteConnection sQLiteConnection27 = (SQLiteConnection) obj;
                WorkTagDao_Impl.Companion companion28 = WorkTagDao_Impl.Companion;
                sQLiteConnection27.getClass();
                SQLiteStatement sQLiteStatementPrepare27 = sQLiteConnection27.prepare("SELECT work_spec_id FROM worktag WHERE tag=?");
                try {
                    sQLiteStatementPrepare27.mo10bindText(1, str);
                    ArrayList arrayList10 = new ArrayList();
                    while (sQLiteStatementPrepare27.step()) {
                        arrayList10.add(sQLiteStatementPrepare27.getText(0));
                    }
                    sQLiteStatementPrepare27.close();
                    return arrayList10;
                } catch (Throwable th10) {
                    sQLiteStatementPrepare27.close();
                    throw th10;
                }
        }
    }
}
