package defpackage;

import androidx.room.util.SQLiteStatementUtil;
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
import java.util.ArrayList;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class bp implements Function1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ int b;

    public /* synthetic */ bp(int i, byte b) {
        this.a = b;
        this.b = i;
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) {
        Boolean boolValueOf;
        Boolean boolValueOf2;
        byte b = this.a;
        int i = this.b;
        switch (b) {
            case 0:
                ((Integer) obj).intValue();
                throw new IndexOutOfBoundsException("Collection doesn't contain element at index " + i + '.');
            case 1:
                SQLiteConnection sQLiteConnection = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion = WorkSpecDao_Impl.Companion;
                sQLiteConnection.getClass();
                SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare("SELECT * FROM workspec WHERE state=0 ORDER BY last_enqueue_time LIMIT ?");
                try {
                    sQLiteStatementPrepare.mo8bindLong(1, i);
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
                        int i2 = columnIndexOrThrow;
                        int i3 = columnIndexOrThrow13;
                        WorkInfo.State stateIntToState = WorkTypeConverters.intToState((int) sQLiteStatementPrepare.getLong(columnIndexOrThrow2));
                        String text2 = sQLiteStatementPrepare.getText(columnIndexOrThrow3);
                        String text3 = sQLiteStatementPrepare.getText(columnIndexOrThrow4);
                        byte[] blob = sQLiteStatementPrepare.getBlob(columnIndexOrThrow5);
                        Data.Companion companion2 = Data.Companion;
                        Data dataFromByteArray = companion2.fromByteArray(blob);
                        Data dataFromByteArray2 = companion2.fromByteArray(sQLiteStatementPrepare.getBlob(columnIndexOrThrow6));
                        long j = sQLiteStatementPrepare.getLong(columnIndexOrThrow7);
                        long j2 = sQLiteStatementPrepare.getLong(columnIndexOrThrow8);
                        long j3 = sQLiteStatementPrepare.getLong(columnIndexOrThrow9);
                        int i4 = (int) sQLiteStatementPrepare.getLong(columnIndexOrThrow10);
                        int i5 = columnIndexOrThrow4;
                        int i6 = columnIndexOrThrow3;
                        BackoffPolicy backoffPolicyIntToBackoffPolicy = WorkTypeConverters.intToBackoffPolicy((int) sQLiteStatementPrepare.getLong(columnIndexOrThrow11));
                        long j4 = sQLiteStatementPrepare.getLong(columnIndexOrThrow12);
                        long j5 = sQLiteStatementPrepare.getLong(i3);
                        long j6 = sQLiteStatementPrepare.getLong(columnIndexOrThrow14);
                        int i7 = columnIndexOrThrow15;
                        long j7 = sQLiteStatementPrepare.getLong(i7);
                        int i8 = columnIndexOrThrow2;
                        int i9 = columnIndexOrThrow16;
                        boolean z = ((int) sQLiteStatementPrepare.getLong(i9)) != 0;
                        int i10 = columnIndexOrThrow17;
                        OutOfQuotaPolicy outOfQuotaPolicyIntToOutOfQuotaPolicy = WorkTypeConverters.intToOutOfQuotaPolicy((int) sQLiteStatementPrepare.getLong(i10));
                        columnIndexOrThrow16 = i9;
                        columnIndexOrThrow17 = i10;
                        int i11 = columnIndexOrThrow18;
                        int i12 = (int) sQLiteStatementPrepare.getLong(i11);
                        columnIndexOrThrow18 = i11;
                        int i13 = columnIndexOrThrow19;
                        int i14 = (int) sQLiteStatementPrepare.getLong(i13);
                        int i15 = columnIndexOrThrow20;
                        long j8 = sQLiteStatementPrepare.getLong(i15);
                        columnIndexOrThrow19 = i13;
                        int i16 = columnIndexOrThrow21;
                        int i17 = (int) sQLiteStatementPrepare.getLong(i16);
                        columnIndexOrThrow21 = i16;
                        columnIndexOrThrow22 = columnIndexOrThrow22;
                        int i18 = (int) sQLiteStatementPrepare.getLong(columnIndexOrThrow22);
                        columnIndexOrThrow23 = columnIndexOrThrow23;
                        String text4 = sQLiteStatementPrepare.isNull(columnIndexOrThrow23) ? null : sQLiteStatementPrepare.getText(columnIndexOrThrow23);
                        int i19 = columnIndexOrThrow24;
                        Integer numValueOf = sQLiteStatementPrepare.isNull(i19) ? null : Integer.valueOf((int) sQLiteStatementPrepare.getLong(i19));
                        if (numValueOf != null) {
                            boolValueOf = Boolean.valueOf(numValueOf.intValue() != 0);
                        } else {
                            boolValueOf = null;
                        }
                        columnIndexOrThrow20 = i15;
                        int i20 = columnIndexOrThrow25;
                        NetworkType networkTypeIntToNetworkType = WorkTypeConverters.intToNetworkType((int) sQLiteStatementPrepare.getLong(i20));
                        int i21 = columnIndexOrThrow26;
                        o61 o61VarB = WorkTypeConverters.b(sQLiteStatementPrepare.getBlob(i21));
                        columnIndexOrThrow24 = i19;
                        columnIndexOrThrow25 = i20;
                        int i22 = columnIndexOrThrow27;
                        boolean z2 = ((int) sQLiteStatementPrepare.getLong(i22)) != 0;
                        columnIndexOrThrow26 = i21;
                        int i23 = columnIndexOrThrow28;
                        boolean z3 = ((int) sQLiteStatementPrepare.getLong(i23)) != 0;
                        columnIndexOrThrow27 = i22;
                        int i24 = columnIndexOrThrow29;
                        boolean z4 = ((int) sQLiteStatementPrepare.getLong(i24)) != 0;
                        columnIndexOrThrow28 = i23;
                        columnIndexOrThrow29 = i24;
                        int i25 = columnIndexOrThrow30;
                        int i26 = columnIndexOrThrow31;
                        int i27 = columnIndexOrThrow32;
                        int i28 = columnIndexOrThrow33;
                        columnIndexOrThrow31 = i26;
                        arrayList.add(new WorkSpec(text, stateIntToState, text2, text3, dataFromByteArray, dataFromByteArray2, j, j2, j3, new Constraints(o61VarB, networkTypeIntToNetworkType, z2, z3, z4, ((int) sQLiteStatementPrepare.getLong(i25)) != 0, sQLiteStatementPrepare.getLong(i26), sQLiteStatementPrepare.getLong(i27), WorkTypeConverters.byteArrayToSetOfTriggers(sQLiteStatementPrepare.getBlob(i28))), i4, backoffPolicyIntToBackoffPolicy, j4, j5, j6, j7, z, outOfQuotaPolicyIntToOutOfQuotaPolicy, i12, i14, j8, i17, i18, text4, boolValueOf));
                        columnIndexOrThrow32 = i27;
                        columnIndexOrThrow30 = i25;
                        columnIndexOrThrow33 = i28;
                        columnIndexOrThrow3 = i6;
                        columnIndexOrThrow = i2;
                        columnIndexOrThrow13 = i3;
                        columnIndexOrThrow4 = i5;
                        columnIndexOrThrow2 = i8;
                        columnIndexOrThrow15 = i7;
                        break;
                    }
                    return arrayList;
                } finally {
                    sQLiteStatementPrepare.close();
                }
            default:
                SQLiteConnection sQLiteConnection2 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion3 = WorkSpecDao_Impl.Companion;
                sQLiteConnection2.getClass();
                SQLiteStatement sQLiteStatementPrepare2 = sQLiteConnection2.prepare("SELECT * FROM workspec WHERE state=0 AND schedule_requested_at=-1 ORDER BY last_enqueue_time LIMIT (SELECT MAX(?-COUNT(*), 0) FROM workspec WHERE schedule_requested_at<>-1 AND LENGTH(content_uri_triggers)=0 AND state NOT IN (2, 3, 5))");
                try {
                    sQLiteStatementPrepare2.mo8bindLong(1, i);
                    int columnIndexOrThrow34 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "id");
                    int columnIndexOrThrow35 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "state");
                    int columnIndexOrThrow36 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "worker_class_name");
                    int columnIndexOrThrow37 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "input_merger_class_name");
                    int columnIndexOrThrow38 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "input");
                    int columnIndexOrThrow39 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "output");
                    int columnIndexOrThrow40 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "initial_delay");
                    int columnIndexOrThrow41 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "interval_duration");
                    int columnIndexOrThrow42 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "flex_duration");
                    int columnIndexOrThrow43 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "run_attempt_count");
                    int columnIndexOrThrow44 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "backoff_policy");
                    int columnIndexOrThrow45 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "backoff_delay_duration");
                    int columnIndexOrThrow46 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "last_enqueue_time");
                    int columnIndexOrThrow47 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "minimum_retention_duration");
                    int columnIndexOrThrow48 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "schedule_requested_at");
                    int columnIndexOrThrow49 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "run_in_foreground");
                    int columnIndexOrThrow50 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "out_of_quota_policy");
                    int columnIndexOrThrow51 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "period_count");
                    int columnIndexOrThrow52 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "generation");
                    int columnIndexOrThrow53 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "next_schedule_time_override");
                    int columnIndexOrThrow54 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "next_schedule_time_override_generation");
                    int columnIndexOrThrow55 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "stop_reason");
                    int columnIndexOrThrow56 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "trace_tag");
                    int columnIndexOrThrow57 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "backoff_on_system_interruptions");
                    int columnIndexOrThrow58 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "required_network_type");
                    int columnIndexOrThrow59 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "required_network_request");
                    int columnIndexOrThrow60 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "requires_charging");
                    int columnIndexOrThrow61 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "requires_device_idle");
                    int columnIndexOrThrow62 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "requires_battery_not_low");
                    int columnIndexOrThrow63 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "requires_storage_not_low");
                    int columnIndexOrThrow64 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "trigger_content_update_delay");
                    int columnIndexOrThrow65 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "trigger_max_content_delay");
                    int columnIndexOrThrow66 = SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "content_uri_triggers");
                    ArrayList arrayList2 = new ArrayList();
                    while (sQLiteStatementPrepare2.step()) {
                        String text5 = sQLiteStatementPrepare2.getText(columnIndexOrThrow34);
                        int i29 = columnIndexOrThrow47;
                        ArrayList arrayList3 = arrayList2;
                        WorkInfo.State stateIntToState2 = WorkTypeConverters.intToState((int) sQLiteStatementPrepare2.getLong(columnIndexOrThrow35));
                        String text6 = sQLiteStatementPrepare2.getText(columnIndexOrThrow36);
                        String text7 = sQLiteStatementPrepare2.getText(columnIndexOrThrow37);
                        byte[] blob2 = sQLiteStatementPrepare2.getBlob(columnIndexOrThrow38);
                        Data.Companion companion4 = Data.Companion;
                        Data dataFromByteArray3 = companion4.fromByteArray(blob2);
                        Data dataFromByteArray4 = companion4.fromByteArray(sQLiteStatementPrepare2.getBlob(columnIndexOrThrow39));
                        long j9 = sQLiteStatementPrepare2.getLong(columnIndexOrThrow40);
                        long j10 = sQLiteStatementPrepare2.getLong(columnIndexOrThrow41);
                        long j11 = sQLiteStatementPrepare2.getLong(columnIndexOrThrow42);
                        int i30 = (int) sQLiteStatementPrepare2.getLong(columnIndexOrThrow43);
                        int i31 = columnIndexOrThrow34;
                        int i32 = columnIndexOrThrow37;
                        BackoffPolicy backoffPolicyIntToBackoffPolicy2 = WorkTypeConverters.intToBackoffPolicy((int) sQLiteStatementPrepare2.getLong(columnIndexOrThrow44));
                        long j12 = sQLiteStatementPrepare2.getLong(columnIndexOrThrow45);
                        long j13 = sQLiteStatementPrepare2.getLong(columnIndexOrThrow46);
                        long j14 = sQLiteStatementPrepare2.getLong(i29);
                        int i33 = columnIndexOrThrow48;
                        long j15 = sQLiteStatementPrepare2.getLong(i33);
                        int i34 = columnIndexOrThrow49;
                        columnIndexOrThrow48 = i33;
                        boolean z5 = ((int) sQLiteStatementPrepare2.getLong(i34)) != 0;
                        int i35 = columnIndexOrThrow36;
                        int i36 = columnIndexOrThrow50;
                        OutOfQuotaPolicy outOfQuotaPolicyIntToOutOfQuotaPolicy2 = WorkTypeConverters.intToOutOfQuotaPolicy((int) sQLiteStatementPrepare2.getLong(i36));
                        int i37 = columnIndexOrThrow51;
                        int i38 = columnIndexOrThrow35;
                        int i39 = (int) sQLiteStatementPrepare2.getLong(i37);
                        columnIndexOrThrow50 = i36;
                        int i40 = columnIndexOrThrow52;
                        int i41 = (int) sQLiteStatementPrepare2.getLong(i40);
                        long j16 = sQLiteStatementPrepare2.getLong(columnIndexOrThrow53);
                        int i42 = columnIndexOrThrow54;
                        int i43 = (int) sQLiteStatementPrepare2.getLong(i42);
                        columnIndexOrThrow54 = i42;
                        columnIndexOrThrow55 = columnIndexOrThrow55;
                        int i44 = (int) sQLiteStatementPrepare2.getLong(columnIndexOrThrow55);
                        columnIndexOrThrow56 = columnIndexOrThrow56;
                        String text8 = sQLiteStatementPrepare2.isNull(columnIndexOrThrow56) ? null : sQLiteStatementPrepare2.getText(columnIndexOrThrow56);
                        int i45 = columnIndexOrThrow57;
                        Integer numValueOf2 = sQLiteStatementPrepare2.isNull(i45) ? null : Integer.valueOf((int) sQLiteStatementPrepare2.getLong(i45));
                        if (numValueOf2 != null) {
                            boolValueOf2 = Boolean.valueOf(numValueOf2.intValue() != 0);
                        } else {
                            boolValueOf2 = null;
                        }
                        int i46 = columnIndexOrThrow58;
                        NetworkType networkTypeIntToNetworkType2 = WorkTypeConverters.intToNetworkType((int) sQLiteStatementPrepare2.getLong(i46));
                        int i47 = columnIndexOrThrow59;
                        o61 o61VarB2 = WorkTypeConverters.b(sQLiteStatementPrepare2.getBlob(i47));
                        int i48 = columnIndexOrThrow60;
                        boolean z6 = ((int) sQLiteStatementPrepare2.getLong(i48)) != 0;
                        int i49 = columnIndexOrThrow61;
                        boolean z7 = ((int) sQLiteStatementPrepare2.getLong(i49)) != 0;
                        int i50 = columnIndexOrThrow62;
                        boolean z8 = ((int) sQLiteStatementPrepare2.getLong(i50)) != 0;
                        columnIndexOrThrow62 = i50;
                        int i51 = columnIndexOrThrow63;
                        int i52 = columnIndexOrThrow64;
                        int i53 = columnIndexOrThrow65;
                        columnIndexOrThrow64 = i52;
                        int i54 = columnIndexOrThrow66;
                        columnIndexOrThrow66 = i54;
                        arrayList3.add(new WorkSpec(text5, stateIntToState2, text6, text7, dataFromByteArray3, dataFromByteArray4, j9, j10, j11, new Constraints(o61VarB2, networkTypeIntToNetworkType2, z6, z7, z8, ((int) sQLiteStatementPrepare2.getLong(i51)) != 0, sQLiteStatementPrepare2.getLong(i52), sQLiteStatementPrepare2.getLong(i53), WorkTypeConverters.byteArrayToSetOfTriggers(sQLiteStatementPrepare2.getBlob(i54))), i30, backoffPolicyIntToBackoffPolicy2, j12, j13, j14, j15, z5, outOfQuotaPolicyIntToOutOfQuotaPolicy2, i39, i41, j16, i43, i44, text8, boolValueOf2));
                        columnIndexOrThrow61 = i49;
                        columnIndexOrThrow35 = i38;
                        columnIndexOrThrow51 = i37;
                        columnIndexOrThrow52 = i40;
                        columnIndexOrThrow57 = i45;
                        columnIndexOrThrow58 = i46;
                        columnIndexOrThrow59 = i47;
                        columnIndexOrThrow60 = i48;
                        columnIndexOrThrow65 = i53;
                        columnIndexOrThrow63 = i51;
                        columnIndexOrThrow47 = i29;
                        columnIndexOrThrow37 = i32;
                        columnIndexOrThrow36 = i35;
                        columnIndexOrThrow49 = i34;
                        arrayList2 = arrayList3;
                        columnIndexOrThrow34 = i31;
                        break;
                    }
                    return arrayList2;
                } finally {
                    sQLiteStatementPrepare2.close();
                }
        }
    }
}
