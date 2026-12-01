package defpackage;

import androidx.room.util.SQLiteConnectionUtil;
import androidx.room.util.SQLiteStatementUtil;
import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteStatement;
import androidx.work.BackoffPolicy;
import androidx.work.Constraints;
import androidx.work.Data;
import androidx.work.NetworkType;
import androidx.work.OutOfQuotaPolicy;
import androidx.work.WorkInfo;
import androidx.work.impl.constraints.controllers.ConstraintController;
import androidx.work.impl.model.SystemIdInfoDao_Impl;
import androidx.work.impl.model.WorkProgressDao_Impl;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkSpecDao_Impl;
import androidx.work.impl.model.WorkTypeConverters;
import java.util.ArrayList;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class vs1 implements Function1 {
    public final /* synthetic */ byte a;

    public /* synthetic */ vs1(byte b) {
        this.a = b;
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) throws Exception {
        Boolean boolValueOf;
        boolean z;
        Boolean boolValueOf2;
        Boolean boolValueOf3;
        switch (this.a) {
            case 0:
                return Boolean.valueOf(obj == null);
            case 1:
                SQLiteConnection sQLiteConnection = (SQLiteConnection) obj;
                SystemIdInfoDao_Impl.Companion companion = SystemIdInfoDao_Impl.Companion;
                sQLiteConnection.getClass();
                SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare("SELECT DISTINCT work_spec_id FROM SystemIdInfo");
                try {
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
            case 2:
                SQLiteStatement sQLiteStatement = (SQLiteStatement) obj;
                sQLiteStatement.getClass();
                return Boolean.valueOf(sQLiteStatement.step());
            case 3:
                SQLiteStatement sQLiteStatement2 = (SQLiteStatement) obj;
                sQLiteStatement2.getClass();
                gt1 gt1Var = new gt1();
                while (sQLiteStatement2.step()) {
                    gt1Var.add(Integer.valueOf((int) sQLiteStatement2.getLong(0)));
                }
                return gw.a(gt1Var);
            case 4:
                ConstraintController constraintController = (ConstraintController) obj;
                constraintController.getClass();
                return constraintController.getClass().getSimpleName();
            case 5:
                SQLiteConnection sQLiteConnection2 = (SQLiteConnection) obj;
                WorkProgressDao_Impl.Companion companion2 = WorkProgressDao_Impl.Companion;
                sQLiteConnection2.getClass();
                SQLiteStatement sQLiteStatementPrepare2 = sQLiteConnection2.prepare("DELETE FROM WorkProgress");
                try {
                    sQLiteStatementPrepare2.step();
                    return w82.INSTANCE;
                } finally {
                    sQLiteStatementPrepare2.close();
                }
            case 6:
                SQLiteConnection sQLiteConnection3 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion3 = WorkSpecDao_Impl.Companion;
                sQLiteConnection3.getClass();
                SQLiteStatement sQLiteStatementPrepare3 = sQLiteConnection3.prepare("SELECT id FROM workspec WHERE state NOT IN (2, 3, 5)");
                try {
                    ArrayList arrayList2 = new ArrayList();
                    while (sQLiteStatementPrepare3.step()) {
                        arrayList2.add(sQLiteStatementPrepare3.getText(0));
                    }
                    sQLiteStatementPrepare3.close();
                    return arrayList2;
                } catch (Throwable th2) {
                    sQLiteStatementPrepare3.close();
                    throw th2;
                }
            case 7:
                SQLiteConnection sQLiteConnection4 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion4 = WorkSpecDao_Impl.Companion;
                sQLiteConnection4.getClass();
                SQLiteStatement sQLiteStatementPrepare4 = sQLiteConnection4.prepare("SELECT * FROM workspec WHERE state=0 AND schedule_requested_at=-1 AND LENGTH(content_uri_triggers)<>0 ORDER BY last_enqueue_time");
                try {
                    int columnIndexOrThrow = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "id");
                    int columnIndexOrThrow2 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "state");
                    int columnIndexOrThrow3 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "worker_class_name");
                    int columnIndexOrThrow4 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "input_merger_class_name");
                    int columnIndexOrThrow5 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "input");
                    int columnIndexOrThrow6 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "output");
                    int columnIndexOrThrow7 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "initial_delay");
                    int columnIndexOrThrow8 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "interval_duration");
                    int columnIndexOrThrow9 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "flex_duration");
                    int columnIndexOrThrow10 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "run_attempt_count");
                    int columnIndexOrThrow11 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "backoff_policy");
                    int columnIndexOrThrow12 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "backoff_delay_duration");
                    int columnIndexOrThrow13 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "last_enqueue_time");
                    int columnIndexOrThrow14 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "minimum_retention_duration");
                    int columnIndexOrThrow15 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "schedule_requested_at");
                    int columnIndexOrThrow16 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "run_in_foreground");
                    int columnIndexOrThrow17 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "out_of_quota_policy");
                    int columnIndexOrThrow18 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "period_count");
                    int columnIndexOrThrow19 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "generation");
                    int columnIndexOrThrow20 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "next_schedule_time_override");
                    int columnIndexOrThrow21 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "next_schedule_time_override_generation");
                    int columnIndexOrThrow22 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "stop_reason");
                    int columnIndexOrThrow23 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "trace_tag");
                    int columnIndexOrThrow24 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "backoff_on_system_interruptions");
                    int columnIndexOrThrow25 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "required_network_type");
                    int columnIndexOrThrow26 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "required_network_request");
                    int columnIndexOrThrow27 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "requires_charging");
                    int columnIndexOrThrow28 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "requires_device_idle");
                    int columnIndexOrThrow29 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "requires_battery_not_low");
                    int columnIndexOrThrow30 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "requires_storage_not_low");
                    int columnIndexOrThrow31 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "trigger_content_update_delay");
                    int columnIndexOrThrow32 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "trigger_max_content_delay");
                    int columnIndexOrThrow33 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare4, "content_uri_triggers");
                    ArrayList arrayList3 = new ArrayList();
                    while (sQLiteStatementPrepare4.step()) {
                        String text = sQLiteStatementPrepare4.getText(columnIndexOrThrow);
                        int i = columnIndexOrThrow14;
                        int i2 = columnIndexOrThrow13;
                        WorkInfo.State stateIntToState = WorkTypeConverters.intToState((int) sQLiteStatementPrepare4.getLong(columnIndexOrThrow2));
                        String text2 = sQLiteStatementPrepare4.getText(columnIndexOrThrow3);
                        String text3 = sQLiteStatementPrepare4.getText(columnIndexOrThrow4);
                        byte[] blob = sQLiteStatementPrepare4.getBlob(columnIndexOrThrow5);
                        Data.Companion companion5 = Data.Companion;
                        Data dataFromByteArray = companion5.fromByteArray(blob);
                        Data dataFromByteArray2 = companion5.fromByteArray(sQLiteStatementPrepare4.getBlob(columnIndexOrThrow6));
                        long j = sQLiteStatementPrepare4.getLong(columnIndexOrThrow7);
                        long j2 = sQLiteStatementPrepare4.getLong(columnIndexOrThrow8);
                        long j3 = sQLiteStatementPrepare4.getLong(columnIndexOrThrow9);
                        int i3 = (int) sQLiteStatementPrepare4.getLong(columnIndexOrThrow10);
                        int i4 = columnIndexOrThrow4;
                        int i5 = columnIndexOrThrow3;
                        BackoffPolicy backoffPolicyIntToBackoffPolicy = WorkTypeConverters.intToBackoffPolicy((int) sQLiteStatementPrepare4.getLong(columnIndexOrThrow11));
                        long j4 = sQLiteStatementPrepare4.getLong(columnIndexOrThrow12);
                        long j5 = sQLiteStatementPrepare4.getLong(i2);
                        long j6 = sQLiteStatementPrepare4.getLong(i);
                        int i6 = columnIndexOrThrow15;
                        long j7 = sQLiteStatementPrepare4.getLong(i6);
                        columnIndexOrThrow15 = i6;
                        int i7 = columnIndexOrThrow16;
                        int i8 = columnIndexOrThrow2;
                        boolean z2 = ((int) sQLiteStatementPrepare4.getLong(i7)) != 0;
                        int i9 = columnIndexOrThrow17;
                        int i10 = columnIndexOrThrow;
                        OutOfQuotaPolicy outOfQuotaPolicyIntToOutOfQuotaPolicy = WorkTypeConverters.intToOutOfQuotaPolicy((int) sQLiteStatementPrepare4.getLong(i9));
                        int i11 = columnIndexOrThrow18;
                        int i12 = (int) sQLiteStatementPrepare4.getLong(i11);
                        int i13 = columnIndexOrThrow19;
                        int i14 = (int) sQLiteStatementPrepare4.getLong(i13);
                        int i15 = columnIndexOrThrow20;
                        long j8 = sQLiteStatementPrepare4.getLong(i15);
                        int i16 = columnIndexOrThrow21;
                        int i17 = (int) sQLiteStatementPrepare4.getLong(i16);
                        columnIndexOrThrow21 = i16;
                        columnIndexOrThrow22 = columnIndexOrThrow22;
                        int i18 = (int) sQLiteStatementPrepare4.getLong(columnIndexOrThrow22);
                        columnIndexOrThrow23 = columnIndexOrThrow23;
                        String text4 = sQLiteStatementPrepare4.isNull(columnIndexOrThrow23) ? null : sQLiteStatementPrepare4.getText(columnIndexOrThrow23);
                        int i19 = columnIndexOrThrow24;
                        Integer numValueOf = sQLiteStatementPrepare4.isNull(i19) ? null : Integer.valueOf((int) sQLiteStatementPrepare4.getLong(i19));
                        if (numValueOf != null) {
                            boolValueOf = Boolean.valueOf(numValueOf.intValue() != 0);
                        } else {
                            boolValueOf = null;
                        }
                        int i20 = columnIndexOrThrow25;
                        NetworkType networkTypeIntToNetworkType = WorkTypeConverters.intToNetworkType((int) sQLiteStatementPrepare4.getLong(i20));
                        int i21 = columnIndexOrThrow26;
                        o61 o61VarB = WorkTypeConverters.b(sQLiteStatementPrepare4.getBlob(i21));
                        int i22 = columnIndexOrThrow27;
                        boolean z3 = ((int) sQLiteStatementPrepare4.getLong(i22)) != 0;
                        int i23 = columnIndexOrThrow28;
                        boolean z4 = ((int) sQLiteStatementPrepare4.getLong(i23)) != 0;
                        int i24 = columnIndexOrThrow29;
                        boolean z5 = ((int) sQLiteStatementPrepare4.getLong(i24)) != 0;
                        columnIndexOrThrow29 = i24;
                        int i25 = columnIndexOrThrow30;
                        int i26 = columnIndexOrThrow31;
                        int i27 = columnIndexOrThrow32;
                        columnIndexOrThrow31 = i26;
                        int i28 = columnIndexOrThrow33;
                        arrayList3.add(new WorkSpec(text, stateIntToState, text2, text3, dataFromByteArray, dataFromByteArray2, j, j2, j3, new Constraints(o61VarB, networkTypeIntToNetworkType, z3, z4, z5, ((int) sQLiteStatementPrepare4.getLong(i25)) != 0, sQLiteStatementPrepare4.getLong(i26), sQLiteStatementPrepare4.getLong(i27), WorkTypeConverters.byteArrayToSetOfTriggers(sQLiteStatementPrepare4.getBlob(i28))), i3, backoffPolicyIntToBackoffPolicy, j4, j5, j6, j7, z2, outOfQuotaPolicyIntToOutOfQuotaPolicy, i12, i14, j8, i17, i18, text4, boolValueOf));
                        columnIndexOrThrow28 = i23;
                        columnIndexOrThrow = i10;
                        columnIndexOrThrow17 = i9;
                        columnIndexOrThrow18 = i11;
                        columnIndexOrThrow19 = i13;
                        columnIndexOrThrow20 = i15;
                        columnIndexOrThrow24 = i19;
                        columnIndexOrThrow25 = i20;
                        columnIndexOrThrow26 = i21;
                        columnIndexOrThrow27 = i22;
                        columnIndexOrThrow33 = i28;
                        columnIndexOrThrow32 = i27;
                        columnIndexOrThrow30 = i25;
                        columnIndexOrThrow3 = i5;
                        columnIndexOrThrow2 = i8;
                        columnIndexOrThrow13 = i2;
                        columnIndexOrThrow14 = i;
                        columnIndexOrThrow4 = i4;
                        columnIndexOrThrow16 = i7;
                        break;
                    }
                    return arrayList3;
                } finally {
                    sQLiteStatementPrepare4.close();
                }
            case 8:
                SQLiteConnection sQLiteConnection5 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion6 = WorkSpecDao_Impl.Companion;
                sQLiteConnection5.getClass();
                SQLiteStatement sQLiteStatementPrepare5 = sQLiteConnection5.prepare("Select COUNT(*) FROM workspec WHERE LENGTH(content_uri_triggers)<>0 AND state NOT IN (2, 3, 5)");
                try {
                    int i29 = sQLiteStatementPrepare5.step() ? (int) sQLiteStatementPrepare5.getLong(0) : 0;
                    sQLiteStatementPrepare5.close();
                    return Integer.valueOf(i29);
                } catch (Throwable th3) {
                    sQLiteStatementPrepare5.close();
                    throw th3;
                }
            case 9:
                SQLiteConnection sQLiteConnection6 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion7 = WorkSpecDao_Impl.Companion;
                sQLiteConnection6.getClass();
                SQLiteStatement sQLiteStatementPrepare6 = sQLiteConnection6.prepare("DELETE FROM workspec WHERE state IN (2, 3, 5) AND (SELECT COUNT(*)=0 FROM dependency WHERE     prerequisite_id=id AND     work_spec_id NOT IN         (SELECT id FROM workspec WHERE state IN (2, 3, 5)))");
                try {
                    sQLiteStatementPrepare6.step();
                    return w82.INSTANCE;
                } finally {
                    sQLiteStatementPrepare6.close();
                }
            case 10:
                SQLiteConnection sQLiteConnection7 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion8 = WorkSpecDao_Impl.Companion;
                sQLiteConnection7.getClass();
                SQLiteStatement sQLiteStatementPrepare7 = sQLiteConnection7.prepare("SELECT COUNT(*) > 0 FROM workspec WHERE state NOT IN (2, 3, 5) LIMIT 1");
                try {
                    if (sQLiteStatementPrepare7.step()) {
                        z = ((int) sQLiteStatementPrepare7.getLong(0)) != 0;
                    } else {
                        z = false;
                    }
                    sQLiteStatementPrepare7.close();
                    return Boolean.valueOf(z);
                } catch (Throwable th4) {
                    sQLiteStatementPrepare7.close();
                    throw th4;
                }
            case 11:
                SQLiteConnection sQLiteConnection8 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion9 = WorkSpecDao_Impl.Companion;
                sQLiteConnection8.getClass();
                SQLiteStatement sQLiteStatementPrepare8 = sQLiteConnection8.prepare("UPDATE workspec SET schedule_requested_at=-1 WHERE state NOT IN (2, 3, 5)");
                try {
                    sQLiteStatementPrepare8.step();
                    return Integer.valueOf(SQLiteConnectionUtil.getTotalChangedRows(sQLiteConnection8));
                } finally {
                    sQLiteStatementPrepare8.close();
                }
            case 12:
                SQLiteConnection sQLiteConnection9 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion10 = WorkSpecDao_Impl.Companion;
                sQLiteConnection9.getClass();
                SQLiteStatement sQLiteStatementPrepare9 = sQLiteConnection9.prepare("SELECT * FROM workspec WHERE state=0 AND schedule_requested_at<>-1");
                try {
                    int columnIndexOrThrow34 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "id");
                    int columnIndexOrThrow35 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "state");
                    int columnIndexOrThrow36 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "worker_class_name");
                    int columnIndexOrThrow37 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "input_merger_class_name");
                    int columnIndexOrThrow38 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "input");
                    int columnIndexOrThrow39 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "output");
                    int columnIndexOrThrow40 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "initial_delay");
                    int columnIndexOrThrow41 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "interval_duration");
                    int columnIndexOrThrow42 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "flex_duration");
                    int columnIndexOrThrow43 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "run_attempt_count");
                    int columnIndexOrThrow44 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "backoff_policy");
                    int columnIndexOrThrow45 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "backoff_delay_duration");
                    int columnIndexOrThrow46 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "last_enqueue_time");
                    int columnIndexOrThrow47 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "minimum_retention_duration");
                    int columnIndexOrThrow48 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "schedule_requested_at");
                    int columnIndexOrThrow49 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "run_in_foreground");
                    int columnIndexOrThrow50 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "out_of_quota_policy");
                    int columnIndexOrThrow51 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "period_count");
                    int columnIndexOrThrow52 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "generation");
                    int columnIndexOrThrow53 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "next_schedule_time_override");
                    int columnIndexOrThrow54 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "next_schedule_time_override_generation");
                    int columnIndexOrThrow55 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "stop_reason");
                    int columnIndexOrThrow56 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "trace_tag");
                    int columnIndexOrThrow57 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "backoff_on_system_interruptions");
                    int columnIndexOrThrow58 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "required_network_type");
                    int columnIndexOrThrow59 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "required_network_request");
                    int columnIndexOrThrow60 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "requires_charging");
                    int columnIndexOrThrow61 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "requires_device_idle");
                    int columnIndexOrThrow62 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "requires_battery_not_low");
                    int columnIndexOrThrow63 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "requires_storage_not_low");
                    int columnIndexOrThrow64 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "trigger_content_update_delay");
                    int columnIndexOrThrow65 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "trigger_max_content_delay");
                    int columnIndexOrThrow66 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare9, "content_uri_triggers");
                    ArrayList arrayList4 = new ArrayList();
                    while (sQLiteStatementPrepare9.step()) {
                        String text5 = sQLiteStatementPrepare9.getText(columnIndexOrThrow34);
                        int i30 = columnIndexOrThrow47;
                        int i31 = columnIndexOrThrow46;
                        WorkInfo.State stateIntToState2 = WorkTypeConverters.intToState((int) sQLiteStatementPrepare9.getLong(columnIndexOrThrow35));
                        String text6 = sQLiteStatementPrepare9.getText(columnIndexOrThrow36);
                        String text7 = sQLiteStatementPrepare9.getText(columnIndexOrThrow37);
                        byte[] blob2 = sQLiteStatementPrepare9.getBlob(columnIndexOrThrow38);
                        Data.Companion companion11 = Data.Companion;
                        Data dataFromByteArray3 = companion11.fromByteArray(blob2);
                        Data dataFromByteArray4 = companion11.fromByteArray(sQLiteStatementPrepare9.getBlob(columnIndexOrThrow39));
                        long j9 = sQLiteStatementPrepare9.getLong(columnIndexOrThrow40);
                        long j10 = sQLiteStatementPrepare9.getLong(columnIndexOrThrow41);
                        long j11 = sQLiteStatementPrepare9.getLong(columnIndexOrThrow42);
                        int i32 = (int) sQLiteStatementPrepare9.getLong(columnIndexOrThrow43);
                        int i33 = columnIndexOrThrow37;
                        int i34 = columnIndexOrThrow36;
                        BackoffPolicy backoffPolicyIntToBackoffPolicy2 = WorkTypeConverters.intToBackoffPolicy((int) sQLiteStatementPrepare9.getLong(columnIndexOrThrow44));
                        long j12 = sQLiteStatementPrepare9.getLong(columnIndexOrThrow45);
                        long j13 = sQLiteStatementPrepare9.getLong(i31);
                        long j14 = sQLiteStatementPrepare9.getLong(i30);
                        int i35 = columnIndexOrThrow48;
                        long j15 = sQLiteStatementPrepare9.getLong(i35);
                        int i36 = columnIndexOrThrow35;
                        int i37 = columnIndexOrThrow49;
                        boolean z6 = ((int) sQLiteStatementPrepare9.getLong(i37)) != 0;
                        int i38 = columnIndexOrThrow50;
                        int i39 = columnIndexOrThrow34;
                        OutOfQuotaPolicy outOfQuotaPolicyIntToOutOfQuotaPolicy2 = WorkTypeConverters.intToOutOfQuotaPolicy((int) sQLiteStatementPrepare9.getLong(i38));
                        columnIndexOrThrow49 = i37;
                        int i40 = columnIndexOrThrow51;
                        int i41 = (int) sQLiteStatementPrepare9.getLong(i40);
                        columnIndexOrThrow51 = i40;
                        int i42 = columnIndexOrThrow52;
                        int i43 = (int) sQLiteStatementPrepare9.getLong(i42);
                        int i44 = columnIndexOrThrow53;
                        long j16 = sQLiteStatementPrepare9.getLong(i44);
                        int i45 = columnIndexOrThrow54;
                        int i46 = (int) sQLiteStatementPrepare9.getLong(i45);
                        columnIndexOrThrow54 = i45;
                        columnIndexOrThrow55 = columnIndexOrThrow55;
                        int i47 = (int) sQLiteStatementPrepare9.getLong(columnIndexOrThrow55);
                        columnIndexOrThrow56 = columnIndexOrThrow56;
                        String text8 = sQLiteStatementPrepare9.isNull(columnIndexOrThrow56) ? null : sQLiteStatementPrepare9.getText(columnIndexOrThrow56);
                        int i48 = columnIndexOrThrow57;
                        Integer numValueOf2 = sQLiteStatementPrepare9.isNull(i48) ? null : Integer.valueOf((int) sQLiteStatementPrepare9.getLong(i48));
                        if (numValueOf2 != null) {
                            boolValueOf2 = Boolean.valueOf(numValueOf2.intValue() != 0);
                        } else {
                            boolValueOf2 = null;
                        }
                        int i49 = columnIndexOrThrow58;
                        NetworkType networkTypeIntToNetworkType2 = WorkTypeConverters.intToNetworkType((int) sQLiteStatementPrepare9.getLong(i49));
                        int i50 = columnIndexOrThrow59;
                        o61 o61VarB2 = WorkTypeConverters.b(sQLiteStatementPrepare9.getBlob(i50));
                        int i51 = columnIndexOrThrow60;
                        boolean z7 = ((int) sQLiteStatementPrepare9.getLong(i51)) != 0;
                        int i52 = columnIndexOrThrow61;
                        boolean z8 = ((int) sQLiteStatementPrepare9.getLong(i52)) != 0;
                        int i53 = columnIndexOrThrow62;
                        boolean z9 = ((int) sQLiteStatementPrepare9.getLong(i53)) != 0;
                        columnIndexOrThrow62 = i53;
                        int i54 = columnIndexOrThrow63;
                        int i55 = columnIndexOrThrow64;
                        int i56 = columnIndexOrThrow65;
                        columnIndexOrThrow64 = i55;
                        int i57 = columnIndexOrThrow66;
                        arrayList4.add(new WorkSpec(text5, stateIntToState2, text6, text7, dataFromByteArray3, dataFromByteArray4, j9, j10, j11, new Constraints(o61VarB2, networkTypeIntToNetworkType2, z7, z8, z9, ((int) sQLiteStatementPrepare9.getLong(i54)) != 0, sQLiteStatementPrepare9.getLong(i55), sQLiteStatementPrepare9.getLong(i56), WorkTypeConverters.byteArrayToSetOfTriggers(sQLiteStatementPrepare9.getBlob(i57))), i32, backoffPolicyIntToBackoffPolicy2, j12, j13, j14, j15, z6, outOfQuotaPolicyIntToOutOfQuotaPolicy2, i41, i43, j16, i46, i47, text8, boolValueOf2));
                        columnIndexOrThrow61 = i52;
                        columnIndexOrThrow34 = i39;
                        columnIndexOrThrow50 = i38;
                        columnIndexOrThrow52 = i42;
                        columnIndexOrThrow53 = i44;
                        columnIndexOrThrow57 = i48;
                        columnIndexOrThrow58 = i49;
                        columnIndexOrThrow59 = i50;
                        columnIndexOrThrow60 = i51;
                        columnIndexOrThrow66 = i57;
                        columnIndexOrThrow65 = i56;
                        columnIndexOrThrow63 = i54;
                        columnIndexOrThrow47 = i30;
                        columnIndexOrThrow36 = i34;
                        columnIndexOrThrow37 = i33;
                        columnIndexOrThrow35 = i36;
                        columnIndexOrThrow48 = i35;
                        columnIndexOrThrow46 = i31;
                        break;
                    }
                    return arrayList4;
                } finally {
                    sQLiteStatementPrepare9.close();
                }
            case 13:
                SQLiteConnection sQLiteConnection10 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion12 = WorkSpecDao_Impl.Companion;
                sQLiteConnection10.getClass();
                SQLiteStatement sQLiteStatementPrepare10 = sQLiteConnection10.prepare("SELECT id FROM workspec");
                try {
                    ArrayList arrayList5 = new ArrayList();
                    while (sQLiteStatementPrepare10.step()) {
                        arrayList5.add(sQLiteStatementPrepare10.getText(0));
                    }
                    sQLiteStatementPrepare10.close();
                    return arrayList5;
                } catch (Throwable th5) {
                    sQLiteStatementPrepare10.close();
                    throw th5;
                }
            case 14:
                SQLiteConnection sQLiteConnection11 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion13 = WorkSpecDao_Impl.Companion;
                sQLiteConnection11.getClass();
                SQLiteStatement sQLiteStatementPrepare11 = sQLiteConnection11.prepare("SELECT id FROM workspec");
                try {
                    ArrayList arrayList6 = new ArrayList();
                    while (sQLiteStatementPrepare11.step()) {
                        arrayList6.add(sQLiteStatementPrepare11.getText(0));
                    }
                    sQLiteStatementPrepare11.close();
                    return arrayList6;
                } catch (Throwable th6) {
                    sQLiteStatementPrepare11.close();
                    throw th6;
                }
            default:
                SQLiteConnection sQLiteConnection12 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion14 = WorkSpecDao_Impl.Companion;
                sQLiteConnection12.getClass();
                SQLiteStatement sQLiteStatementPrepare12 = sQLiteConnection12.prepare("SELECT * FROM workspec WHERE state=1");
                try {
                    int columnIndexOrThrow67 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "id");
                    int columnIndexOrThrow68 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "state");
                    int columnIndexOrThrow69 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "worker_class_name");
                    int columnIndexOrThrow70 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "input_merger_class_name");
                    int columnIndexOrThrow71 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "input");
                    int columnIndexOrThrow72 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "output");
                    int columnIndexOrThrow73 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "initial_delay");
                    int columnIndexOrThrow74 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "interval_duration");
                    int columnIndexOrThrow75 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "flex_duration");
                    int columnIndexOrThrow76 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "run_attempt_count");
                    int columnIndexOrThrow77 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "backoff_policy");
                    int columnIndexOrThrow78 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "backoff_delay_duration");
                    int columnIndexOrThrow79 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "last_enqueue_time");
                    int columnIndexOrThrow80 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "minimum_retention_duration");
                    int columnIndexOrThrow81 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "schedule_requested_at");
                    int columnIndexOrThrow82 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "run_in_foreground");
                    int columnIndexOrThrow83 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "out_of_quota_policy");
                    int columnIndexOrThrow84 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "period_count");
                    int columnIndexOrThrow85 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "generation");
                    int columnIndexOrThrow86 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "next_schedule_time_override");
                    int columnIndexOrThrow87 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "next_schedule_time_override_generation");
                    int columnIndexOrThrow88 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "stop_reason");
                    int columnIndexOrThrow89 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "trace_tag");
                    int columnIndexOrThrow90 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "backoff_on_system_interruptions");
                    int columnIndexOrThrow91 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "required_network_type");
                    int columnIndexOrThrow92 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "required_network_request");
                    int columnIndexOrThrow93 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "requires_charging");
                    int columnIndexOrThrow94 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "requires_device_idle");
                    int columnIndexOrThrow95 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "requires_battery_not_low");
                    int columnIndexOrThrow96 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "requires_storage_not_low");
                    int columnIndexOrThrow97 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "trigger_content_update_delay");
                    int columnIndexOrThrow98 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "trigger_max_content_delay");
                    int columnIndexOrThrow99 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare12, "content_uri_triggers");
                    ArrayList arrayList7 = new ArrayList();
                    while (sQLiteStatementPrepare12.step()) {
                        String text9 = sQLiteStatementPrepare12.getText(columnIndexOrThrow67);
                        int i58 = columnIndexOrThrow80;
                        int i59 = columnIndexOrThrow79;
                        WorkInfo.State stateIntToState3 = WorkTypeConverters.intToState((int) sQLiteStatementPrepare12.getLong(columnIndexOrThrow68));
                        String text10 = sQLiteStatementPrepare12.getText(columnIndexOrThrow69);
                        String text11 = sQLiteStatementPrepare12.getText(columnIndexOrThrow70);
                        byte[] blob3 = sQLiteStatementPrepare12.getBlob(columnIndexOrThrow71);
                        Data.Companion companion15 = Data.Companion;
                        Data dataFromByteArray5 = companion15.fromByteArray(blob3);
                        Data dataFromByteArray6 = companion15.fromByteArray(sQLiteStatementPrepare12.getBlob(columnIndexOrThrow72));
                        long j17 = sQLiteStatementPrepare12.getLong(columnIndexOrThrow73);
                        long j18 = sQLiteStatementPrepare12.getLong(columnIndexOrThrow74);
                        long j19 = sQLiteStatementPrepare12.getLong(columnIndexOrThrow75);
                        int i60 = (int) sQLiteStatementPrepare12.getLong(columnIndexOrThrow76);
                        int i61 = columnIndexOrThrow70;
                        int i62 = columnIndexOrThrow69;
                        BackoffPolicy backoffPolicyIntToBackoffPolicy3 = WorkTypeConverters.intToBackoffPolicy((int) sQLiteStatementPrepare12.getLong(columnIndexOrThrow77));
                        long j20 = sQLiteStatementPrepare12.getLong(columnIndexOrThrow78);
                        long j21 = sQLiteStatementPrepare12.getLong(i59);
                        long j22 = sQLiteStatementPrepare12.getLong(i58);
                        int i63 = columnIndexOrThrow81;
                        long j23 = sQLiteStatementPrepare12.getLong(i63);
                        int i64 = columnIndexOrThrow68;
                        int i65 = columnIndexOrThrow82;
                        boolean z10 = ((int) sQLiteStatementPrepare12.getLong(i65)) != 0;
                        int i66 = columnIndexOrThrow83;
                        int i67 = columnIndexOrThrow67;
                        OutOfQuotaPolicy outOfQuotaPolicyIntToOutOfQuotaPolicy3 = WorkTypeConverters.intToOutOfQuotaPolicy((int) sQLiteStatementPrepare12.getLong(i66));
                        columnIndexOrThrow82 = i65;
                        int i68 = columnIndexOrThrow84;
                        int i69 = (int) sQLiteStatementPrepare12.getLong(i68);
                        columnIndexOrThrow84 = i68;
                        int i70 = columnIndexOrThrow85;
                        int i71 = (int) sQLiteStatementPrepare12.getLong(i70);
                        int i72 = columnIndexOrThrow86;
                        long j24 = sQLiteStatementPrepare12.getLong(i72);
                        int i73 = columnIndexOrThrow87;
                        int i74 = (int) sQLiteStatementPrepare12.getLong(i73);
                        columnIndexOrThrow87 = i73;
                        columnIndexOrThrow88 = columnIndexOrThrow88;
                        int i75 = (int) sQLiteStatementPrepare12.getLong(columnIndexOrThrow88);
                        columnIndexOrThrow89 = columnIndexOrThrow89;
                        String text12 = sQLiteStatementPrepare12.isNull(columnIndexOrThrow89) ? null : sQLiteStatementPrepare12.getText(columnIndexOrThrow89);
                        int i76 = columnIndexOrThrow90;
                        Integer numValueOf3 = sQLiteStatementPrepare12.isNull(i76) ? null : Integer.valueOf((int) sQLiteStatementPrepare12.getLong(i76));
                        if (numValueOf3 != null) {
                            boolValueOf3 = Boolean.valueOf(numValueOf3.intValue() != 0);
                        } else {
                            boolValueOf3 = null;
                        }
                        int i77 = columnIndexOrThrow91;
                        NetworkType networkTypeIntToNetworkType3 = WorkTypeConverters.intToNetworkType((int) sQLiteStatementPrepare12.getLong(i77));
                        int i78 = columnIndexOrThrow92;
                        o61 o61VarB3 = WorkTypeConverters.b(sQLiteStatementPrepare12.getBlob(i78));
                        int i79 = columnIndexOrThrow93;
                        boolean z11 = ((int) sQLiteStatementPrepare12.getLong(i79)) != 0;
                        int i80 = columnIndexOrThrow94;
                        boolean z12 = ((int) sQLiteStatementPrepare12.getLong(i80)) != 0;
                        int i81 = columnIndexOrThrow95;
                        boolean z13 = ((int) sQLiteStatementPrepare12.getLong(i81)) != 0;
                        columnIndexOrThrow95 = i81;
                        int i82 = columnIndexOrThrow96;
                        int i83 = columnIndexOrThrow97;
                        int i84 = columnIndexOrThrow98;
                        columnIndexOrThrow97 = i83;
                        int i85 = columnIndexOrThrow99;
                        arrayList7.add(new WorkSpec(text9, stateIntToState3, text10, text11, dataFromByteArray5, dataFromByteArray6, j17, j18, j19, new Constraints(o61VarB3, networkTypeIntToNetworkType3, z11, z12, z13, ((int) sQLiteStatementPrepare12.getLong(i82)) != 0, sQLiteStatementPrepare12.getLong(i83), sQLiteStatementPrepare12.getLong(i84), WorkTypeConverters.byteArrayToSetOfTriggers(sQLiteStatementPrepare12.getBlob(i85))), i60, backoffPolicyIntToBackoffPolicy3, j20, j21, j22, j23, z10, outOfQuotaPolicyIntToOutOfQuotaPolicy3, i69, i71, j24, i74, i75, text12, boolValueOf3));
                        columnIndexOrThrow94 = i80;
                        columnIndexOrThrow67 = i67;
                        columnIndexOrThrow83 = i66;
                        columnIndexOrThrow85 = i70;
                        columnIndexOrThrow86 = i72;
                        columnIndexOrThrow90 = i76;
                        columnIndexOrThrow91 = i77;
                        columnIndexOrThrow92 = i78;
                        columnIndexOrThrow93 = i79;
                        columnIndexOrThrow99 = i85;
                        columnIndexOrThrow98 = i84;
                        columnIndexOrThrow96 = i82;
                        columnIndexOrThrow80 = i58;
                        columnIndexOrThrow69 = i62;
                        columnIndexOrThrow70 = i61;
                        columnIndexOrThrow68 = i64;
                        columnIndexOrThrow81 = i63;
                        columnIndexOrThrow79 = i59;
                        break;
                    }
                    return arrayList7;
                } finally {
                    sQLiteStatementPrepare12.close();
                }
        }
    }
}
