package defpackage;

import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteStatement;
import androidx.work.BackoffPolicy;
import androidx.work.Constraints;
import androidx.work.Data;
import androidx.work.WorkInfo;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkSpecDao_Impl;
import androidx.work.impl.model.WorkTypeConverters;
import java.util.ArrayList;
import java.util.List;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class ih2 implements Function1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ String b;
    public final /* synthetic */ WorkSpecDao_Impl c;

    public /* synthetic */ ih2(String str, WorkSpecDao_Impl workSpecDao_Impl, byte b) {
        this.a = b;
        this.b = str;
        this.c = workSpecDao_Impl;
    }

    private final Object b(Object obj) throws Exception {
        WorkSpec.WorkInfoPojo workInfoPojo;
        String str = this.b;
        WorkSpecDao_Impl workSpecDao_Impl = this.c;
        SQLiteConnection sQLiteConnection = (SQLiteConnection) obj;
        WorkSpecDao_Impl.Companion companion = WorkSpecDao_Impl.Companion;
        sQLiteConnection.getClass();
        SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare("SELECT id, state, output, run_attempt_count, generation, required_network_type, required_network_request, requires_charging, requires_device_idle, requires_battery_not_low, requires_storage_not_low, trigger_content_update_delay, trigger_max_content_delay, content_uri_triggers, initial_delay, interval_duration, flex_duration, backoff_policy, backoff_delay_duration, last_enqueue_time, period_count, next_schedule_time_override, stop_reason FROM workspec WHERE id=?");
        try {
            sQLiteStatementPrepare.mo10bindText(1, str);
            ib ibVar = new ib(0);
            ib ibVar2 = new ib(0);
            while (sQLiteStatementPrepare.step()) {
                String text = sQLiteStatementPrepare.getText(0);
                if (!ibVar.containsKey(text)) {
                    ibVar.put(text, new ArrayList());
                }
                String text2 = sQLiteStatementPrepare.getText(0);
                if (!ibVar2.containsKey(text2)) {
                    ibVar2.put(text2, new ArrayList());
                }
            }
            sQLiteStatementPrepare.reset();
            workSpecDao_Impl.b(sQLiteConnection, ibVar);
            workSpecDao_Impl.a(sQLiteConnection, ibVar2);
            if (sQLiteStatementPrepare.step()) {
                String text3 = sQLiteStatementPrepare.getText(0);
                WorkInfo.State stateIntToState = WorkTypeConverters.intToState((int) sQLiteStatementPrepare.getLong(1));
                Data dataFromByteArray = Data.Companion.fromByteArray(sQLiteStatementPrepare.getBlob(2));
                int i = (int) sQLiteStatementPrepare.getLong(3);
                int i2 = (int) sQLiteStatementPrepare.getLong(4);
                long j = sQLiteStatementPrepare.getLong(14);
                long j2 = sQLiteStatementPrepare.getLong(15);
                long j3 = sQLiteStatementPrepare.getLong(16);
                BackoffPolicy backoffPolicyIntToBackoffPolicy = WorkTypeConverters.intToBackoffPolicy((int) sQLiteStatementPrepare.getLong(17));
                long j4 = sQLiteStatementPrepare.getLong(18);
                long j5 = sQLiteStatementPrepare.getLong(19);
                int i3 = (int) sQLiteStatementPrepare.getLong(20);
                long j6 = sQLiteStatementPrepare.getLong(21);
                int i4 = (int) sQLiteStatementPrepare.getLong(22);
                Constraints constraints = new Constraints(WorkTypeConverters.b(sQLiteStatementPrepare.getBlob(6)), WorkTypeConverters.intToNetworkType((int) sQLiteStatementPrepare.getLong(5)), ((int) sQLiteStatementPrepare.getLong(7)) != 0, ((int) sQLiteStatementPrepare.getLong(8)) != 0, ((int) sQLiteStatementPrepare.getLong(9)) != 0, ((int) sQLiteStatementPrepare.getLong(10)) != 0, sQLiteStatementPrepare.getLong(11), sQLiteStatementPrepare.getLong(12), WorkTypeConverters.byteArrayToSetOfTriggers(sQLiteStatementPrepare.getBlob(13)));
                Object objA = wv0.A(ibVar, sQLiteStatementPrepare.getText(0));
                objA.getClass();
                List list = (List) objA;
                Object objA2 = wv0.A(ibVar2, sQLiteStatementPrepare.getText(0));
                objA2.getClass();
                workInfoPojo = new WorkSpec.WorkInfoPojo(text3, stateIntToState, dataFromByteArray, j, j2, j3, constraints, i, backoffPolicyIntToBackoffPolicy, j4, j5, i3, i2, j6, i4, list, (List) objA2);
            } else {
                workInfoPojo = null;
            }
            return workInfoPojo;
        } finally {
            sQLiteStatementPrepare.close();
        }
    }

    private final Object d(Object obj) throws Exception {
        String str = this.b;
        WorkSpecDao_Impl workSpecDao_Impl = this.c;
        SQLiteConnection sQLiteConnection = (SQLiteConnection) obj;
        WorkSpecDao_Impl.Companion companion = WorkSpecDao_Impl.Companion;
        sQLiteConnection.getClass();
        SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare("SELECT id, state, output, run_attempt_count, generation, required_network_type, required_network_request, requires_charging, requires_device_idle, requires_battery_not_low, requires_storage_not_low, trigger_content_update_delay, trigger_max_content_delay, content_uri_triggers, initial_delay, interval_duration, flex_duration, backoff_policy, backoff_delay_duration, last_enqueue_time, period_count, next_schedule_time_override, stop_reason FROM workspec WHERE id IN\n            (SELECT work_spec_id FROM worktag WHERE tag=?)");
        int i = 1;
        try {
            sQLiteStatementPrepare.mo10bindText(1, str);
            int i2 = 0;
            ib ibVar = new ib(0);
            ib ibVar2 = new ib(0);
            while (sQLiteStatementPrepare.step()) {
                String text = sQLiteStatementPrepare.getText(0);
                if (!ibVar.containsKey(text)) {
                    ibVar.put(text, new ArrayList());
                }
                String text2 = sQLiteStatementPrepare.getText(0);
                if (!ibVar2.containsKey(text2)) {
                    ibVar2.put(text2, new ArrayList());
                }
            }
            sQLiteStatementPrepare.reset();
            workSpecDao_Impl.b(sQLiteConnection, ibVar);
            workSpecDao_Impl.a(sQLiteConnection, ibVar2);
            ArrayList arrayList = new ArrayList();
            while (sQLiteStatementPrepare.step()) {
                String text3 = sQLiteStatementPrepare.getText(i2);
                WorkInfo.State stateIntToState = WorkTypeConverters.intToState((int) sQLiteStatementPrepare.getLong(i));
                Data dataFromByteArray = Data.Companion.fromByteArray(sQLiteStatementPrepare.getBlob(2));
                int i3 = (int) sQLiteStatementPrepare.getLong(3);
                int i4 = (int) sQLiteStatementPrepare.getLong(4);
                long j = sQLiteStatementPrepare.getLong(14);
                long j2 = sQLiteStatementPrepare.getLong(15);
                long j3 = sQLiteStatementPrepare.getLong(16);
                ib ibVar3 = ibVar2;
                BackoffPolicy backoffPolicyIntToBackoffPolicy = WorkTypeConverters.intToBackoffPolicy((int) sQLiteStatementPrepare.getLong(17));
                long j4 = sQLiteStatementPrepare.getLong(18);
                long j5 = sQLiteStatementPrepare.getLong(19);
                int i5 = (int) sQLiteStatementPrepare.getLong(20);
                long j6 = sQLiteStatementPrepare.getLong(21);
                int i6 = (int) sQLiteStatementPrepare.getLong(22);
                Constraints constraints = new Constraints(WorkTypeConverters.b(sQLiteStatementPrepare.getBlob(6)), WorkTypeConverters.intToNetworkType((int) sQLiteStatementPrepare.getLong(5)), ((int) sQLiteStatementPrepare.getLong(7)) != 0, ((int) sQLiteStatementPrepare.getLong(8)) != 0, ((int) sQLiteStatementPrepare.getLong(9)) != 0, ((int) sQLiteStatementPrepare.getLong(10)) != 0, sQLiteStatementPrepare.getLong(11), sQLiteStatementPrepare.getLong(12), WorkTypeConverters.byteArrayToSetOfTriggers(sQLiteStatementPrepare.getBlob(13)));
                Object objA = wv0.A(ibVar, sQLiteStatementPrepare.getText(0));
                objA.getClass();
                List list = (List) objA;
                ibVar2 = ibVar3;
                Object objA2 = wv0.A(ibVar2, sQLiteStatementPrepare.getText(0));
                objA2.getClass();
                arrayList.add(new WorkSpec.WorkInfoPojo(text3, stateIntToState, dataFromByteArray, j, j2, j3, constraints, i3, backoffPolicyIntToBackoffPolicy, j4, j5, i5, i4, j6, i6, list, (List) objA2));
                i2 = 0;
                i = 1;
            }
            return arrayList;
        } finally {
            sQLiteStatementPrepare.close();
        }
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) throws Exception {
        byte b = this.a;
        int i = 17;
        int i2 = 16;
        int i3 = 15;
        int i4 = 14;
        int i5 = 4;
        int i6 = 3;
        int i7 = 2;
        WorkSpecDao_Impl workSpecDao_Impl = this.c;
        String str = this.b;
        switch (b) {
            case 0:
                SQLiteConnection sQLiteConnection = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion = WorkSpecDao_Impl.Companion;
                sQLiteConnection.getClass();
                SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare("SELECT id, state, output, run_attempt_count, generation, required_network_type, required_network_request, requires_charging, requires_device_idle, requires_battery_not_low, requires_storage_not_low, trigger_content_update_delay, trigger_max_content_delay, content_uri_triggers, initial_delay, interval_duration, flex_duration, backoff_policy, backoff_delay_duration, last_enqueue_time, period_count, next_schedule_time_override, stop_reason FROM workspec WHERE id IN\n            (SELECT work_spec_id FROM worktag WHERE tag=?)");
                try {
                    sQLiteStatementPrepare.mo10bindText(1, str);
                    ib ibVar = new ib(0);
                    ib ibVar2 = new ib(0);
                    while (sQLiteStatementPrepare.step()) {
                        String text = sQLiteStatementPrepare.getText(0);
                        if (!ibVar.containsKey(text)) {
                            ibVar.put(text, new ArrayList());
                        }
                        String text2 = sQLiteStatementPrepare.getText(0);
                        if (!ibVar2.containsKey(text2)) {
                            ibVar2.put(text2, new ArrayList());
                        }
                    }
                    sQLiteStatementPrepare.reset();
                    workSpecDao_Impl.b(sQLiteConnection, ibVar);
                    workSpecDao_Impl.a(sQLiteConnection, ibVar2);
                    ArrayList arrayList = new ArrayList();
                    while (sQLiteStatementPrepare.step()) {
                        String text3 = sQLiteStatementPrepare.getText(0);
                        WorkInfo.State stateIntToState = WorkTypeConverters.intToState((int) sQLiteStatementPrepare.getLong(1));
                        Data dataFromByteArray = Data.Companion.fromByteArray(sQLiteStatementPrepare.getBlob(2));
                        int i8 = (int) sQLiteStatementPrepare.getLong(3);
                        int i9 = (int) sQLiteStatementPrepare.getLong(4);
                        long j = sQLiteStatementPrepare.getLong(14);
                        long j2 = sQLiteStatementPrepare.getLong(15);
                        long j3 = sQLiteStatementPrepare.getLong(16);
                        BackoffPolicy backoffPolicyIntToBackoffPolicy = WorkTypeConverters.intToBackoffPolicy((int) sQLiteStatementPrepare.getLong(17));
                        long j4 = sQLiteStatementPrepare.getLong(18);
                        long j5 = sQLiteStatementPrepare.getLong(19);
                        int i10 = (int) sQLiteStatementPrepare.getLong(20);
                        long j6 = sQLiteStatementPrepare.getLong(21);
                        int i11 = (int) sQLiteStatementPrepare.getLong(22);
                        Constraints constraints = new Constraints(WorkTypeConverters.b(sQLiteStatementPrepare.getBlob(6)), WorkTypeConverters.intToNetworkType((int) sQLiteStatementPrepare.getLong(5)), ((int) sQLiteStatementPrepare.getLong(7)) != 0, ((int) sQLiteStatementPrepare.getLong(8)) != 0, ((int) sQLiteStatementPrepare.getLong(9)) != 0, ((int) sQLiteStatementPrepare.getLong(10)) != 0, sQLiteStatementPrepare.getLong(11), sQLiteStatementPrepare.getLong(12), WorkTypeConverters.byteArrayToSetOfTriggers(sQLiteStatementPrepare.getBlob(13)));
                        Object objA = wv0.A(ibVar, sQLiteStatementPrepare.getText(0));
                        objA.getClass();
                        List list = (List) objA;
                        Object objA2 = wv0.A(ibVar2, sQLiteStatementPrepare.getText(0));
                        objA2.getClass();
                        arrayList.add(new WorkSpec.WorkInfoPojo(text3, stateIntToState, dataFromByteArray, j, j2, j3, constraints, i8, backoffPolicyIntToBackoffPolicy, j4, j5, i10, i9, j6, i11, list, (List) objA2));
                        break;
                    }
                    return arrayList;
                } finally {
                    sQLiteStatementPrepare.close();
                }
            case 1:
                SQLiteConnection sQLiteConnection2 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion2 = WorkSpecDao_Impl.Companion;
                sQLiteConnection2.getClass();
                SQLiteStatement sQLiteStatementPrepare2 = sQLiteConnection2.prepare("SELECT id, state, output, run_attempt_count, generation, required_network_type, required_network_request, requires_charging, requires_device_idle, requires_battery_not_low, requires_storage_not_low, trigger_content_update_delay, trigger_max_content_delay, content_uri_triggers, initial_delay, interval_duration, flex_duration, backoff_policy, backoff_delay_duration, last_enqueue_time, period_count, next_schedule_time_override, stop_reason FROM workspec WHERE id IN\n            (SELECT work_spec_id FROM worktag WHERE tag=?)");
                try {
                    sQLiteStatementPrepare2.mo10bindText(1, str);
                    ib ibVar3 = new ib(0);
                    ib ibVar4 = new ib(0);
                    while (sQLiteStatementPrepare2.step()) {
                        String text4 = sQLiteStatementPrepare2.getText(0);
                        if (!ibVar3.containsKey(text4)) {
                            ibVar3.put(text4, new ArrayList());
                        }
                        String text5 = sQLiteStatementPrepare2.getText(0);
                        if (!ibVar4.containsKey(text5)) {
                            ibVar4.put(text5, new ArrayList());
                        }
                    }
                    sQLiteStatementPrepare2.reset();
                    workSpecDao_Impl.b(sQLiteConnection2, ibVar3);
                    workSpecDao_Impl.a(sQLiteConnection2, ibVar4);
                    ArrayList arrayList2 = new ArrayList();
                    while (sQLiteStatementPrepare2.step()) {
                        String text6 = sQLiteStatementPrepare2.getText(0);
                        WorkInfo.State stateIntToState2 = WorkTypeConverters.intToState((int) sQLiteStatementPrepare2.getLong(1));
                        Data dataFromByteArray2 = Data.Companion.fromByteArray(sQLiteStatementPrepare2.getBlob(2));
                        int i12 = (int) sQLiteStatementPrepare2.getLong(3);
                        int i13 = (int) sQLiteStatementPrepare2.getLong(4);
                        long j7 = sQLiteStatementPrepare2.getLong(14);
                        long j8 = sQLiteStatementPrepare2.getLong(15);
                        long j9 = sQLiteStatementPrepare2.getLong(16);
                        BackoffPolicy backoffPolicyIntToBackoffPolicy2 = WorkTypeConverters.intToBackoffPolicy((int) sQLiteStatementPrepare2.getLong(17));
                        long j10 = sQLiteStatementPrepare2.getLong(18);
                        long j11 = sQLiteStatementPrepare2.getLong(19);
                        int i14 = (int) sQLiteStatementPrepare2.getLong(20);
                        long j12 = sQLiteStatementPrepare2.getLong(21);
                        int i15 = (int) sQLiteStatementPrepare2.getLong(22);
                        Constraints constraints2 = new Constraints(WorkTypeConverters.b(sQLiteStatementPrepare2.getBlob(6)), WorkTypeConverters.intToNetworkType((int) sQLiteStatementPrepare2.getLong(5)), ((int) sQLiteStatementPrepare2.getLong(7)) != 0, ((int) sQLiteStatementPrepare2.getLong(8)) != 0, ((int) sQLiteStatementPrepare2.getLong(9)) != 0, ((int) sQLiteStatementPrepare2.getLong(10)) != 0, sQLiteStatementPrepare2.getLong(11), sQLiteStatementPrepare2.getLong(12), WorkTypeConverters.byteArrayToSetOfTriggers(sQLiteStatementPrepare2.getBlob(13)));
                        Object objA3 = wv0.A(ibVar3, sQLiteStatementPrepare2.getText(0));
                        objA3.getClass();
                        List list2 = (List) objA3;
                        Object objA4 = wv0.A(ibVar4, sQLiteStatementPrepare2.getText(0));
                        objA4.getClass();
                        arrayList2.add(new WorkSpec.WorkInfoPojo(text6, stateIntToState2, dataFromByteArray2, j7, j8, j9, constraints2, i12, backoffPolicyIntToBackoffPolicy2, j10, j11, i14, i13, j12, i15, list2, (List) objA4));
                        break;
                    }
                    return arrayList2;
                } finally {
                    sQLiteStatementPrepare2.close();
                }
            case 2:
                SQLiteConnection sQLiteConnection3 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion3 = WorkSpecDao_Impl.Companion;
                sQLiteConnection3.getClass();
                SQLiteStatement sQLiteStatementPrepare3 = sQLiteConnection3.prepare("SELECT id, state, output, run_attempt_count, generation, required_network_type, required_network_request, requires_charging, requires_device_idle, requires_battery_not_low, requires_storage_not_low, trigger_content_update_delay, trigger_max_content_delay, content_uri_triggers, initial_delay, interval_duration, flex_duration, backoff_policy, backoff_delay_duration, last_enqueue_time, period_count, next_schedule_time_override, stop_reason FROM workspec WHERE id IN (SELECT work_spec_id FROM workname WHERE name=?)");
                try {
                    sQLiteStatementPrepare3.mo10bindText(1, str);
                    ib ibVar5 = new ib(0);
                    ib ibVar6 = new ib(0);
                    while (sQLiteStatementPrepare3.step()) {
                        String text7 = sQLiteStatementPrepare3.getText(0);
                        if (!ibVar5.containsKey(text7)) {
                            ibVar5.put(text7, new ArrayList());
                        }
                        String text8 = sQLiteStatementPrepare3.getText(0);
                        if (!ibVar6.containsKey(text8)) {
                            ibVar6.put(text8, new ArrayList());
                        }
                    }
                    sQLiteStatementPrepare3.reset();
                    workSpecDao_Impl.b(sQLiteConnection3, ibVar5);
                    workSpecDao_Impl.a(sQLiteConnection3, ibVar6);
                    ArrayList arrayList3 = new ArrayList();
                    while (sQLiteStatementPrepare3.step()) {
                        String text9 = sQLiteStatementPrepare3.getText(0);
                        WorkInfo.State stateIntToState3 = WorkTypeConverters.intToState((int) sQLiteStatementPrepare3.getLong(1));
                        Data dataFromByteArray3 = Data.Companion.fromByteArray(sQLiteStatementPrepare3.getBlob(2));
                        int i16 = (int) sQLiteStatementPrepare3.getLong(3);
                        int i17 = (int) sQLiteStatementPrepare3.getLong(4);
                        long j13 = sQLiteStatementPrepare3.getLong(14);
                        long j14 = sQLiteStatementPrepare3.getLong(15);
                        long j15 = sQLiteStatementPrepare3.getLong(16);
                        BackoffPolicy backoffPolicyIntToBackoffPolicy3 = WorkTypeConverters.intToBackoffPolicy((int) sQLiteStatementPrepare3.getLong(17));
                        long j16 = sQLiteStatementPrepare3.getLong(18);
                        long j17 = sQLiteStatementPrepare3.getLong(19);
                        int i18 = (int) sQLiteStatementPrepare3.getLong(20);
                        long j18 = sQLiteStatementPrepare3.getLong(21);
                        int i19 = (int) sQLiteStatementPrepare3.getLong(22);
                        Constraints constraints3 = new Constraints(WorkTypeConverters.b(sQLiteStatementPrepare3.getBlob(6)), WorkTypeConverters.intToNetworkType((int) sQLiteStatementPrepare3.getLong(5)), ((int) sQLiteStatementPrepare3.getLong(7)) != 0, ((int) sQLiteStatementPrepare3.getLong(8)) != 0, ((int) sQLiteStatementPrepare3.getLong(9)) != 0, ((int) sQLiteStatementPrepare3.getLong(10)) != 0, sQLiteStatementPrepare3.getLong(11), sQLiteStatementPrepare3.getLong(12), WorkTypeConverters.byteArrayToSetOfTriggers(sQLiteStatementPrepare3.getBlob(13)));
                        Object objA5 = wv0.A(ibVar5, sQLiteStatementPrepare3.getText(0));
                        objA5.getClass();
                        List list3 = (List) objA5;
                        Object objA6 = wv0.A(ibVar6, sQLiteStatementPrepare3.getText(0));
                        objA6.getClass();
                        arrayList3.add(new WorkSpec.WorkInfoPojo(text9, stateIntToState3, dataFromByteArray3, j13, j14, j15, constraints3, i16, backoffPolicyIntToBackoffPolicy3, j16, j17, i18, i17, j18, i19, list3, (List) objA6));
                        break;
                    }
                    return arrayList3;
                } finally {
                    sQLiteStatementPrepare3.close();
                }
            case 3:
                SQLiteConnection sQLiteConnection4 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion4 = WorkSpecDao_Impl.Companion;
                sQLiteConnection4.getClass();
                SQLiteStatement sQLiteStatementPrepare4 = sQLiteConnection4.prepare("SELECT id, state, output, run_attempt_count, generation, required_network_type, required_network_request, requires_charging, requires_device_idle, requires_battery_not_low, requires_storage_not_low, trigger_content_update_delay, trigger_max_content_delay, content_uri_triggers, initial_delay, interval_duration, flex_duration, backoff_policy, backoff_delay_duration, last_enqueue_time, period_count, next_schedule_time_override, stop_reason FROM workspec WHERE id IN (SELECT work_spec_id FROM workname WHERE name=?)");
                try {
                    sQLiteStatementPrepare4.mo10bindText(1, str);
                    ib ibVar7 = new ib(0);
                    ib ibVar8 = new ib(0);
                    while (sQLiteStatementPrepare4.step()) {
                        String text10 = sQLiteStatementPrepare4.getText(0);
                        if (!ibVar7.containsKey(text10)) {
                            ibVar7.put(text10, new ArrayList());
                        }
                        String text11 = sQLiteStatementPrepare4.getText(0);
                        if (!ibVar8.containsKey(text11)) {
                            ibVar8.put(text11, new ArrayList());
                        }
                    }
                    sQLiteStatementPrepare4.reset();
                    workSpecDao_Impl.b(sQLiteConnection4, ibVar7);
                    workSpecDao_Impl.a(sQLiteConnection4, ibVar8);
                    ArrayList arrayList4 = new ArrayList();
                    while (sQLiteStatementPrepare4.step()) {
                        String text12 = sQLiteStatementPrepare4.getText(0);
                        WorkInfo.State stateIntToState4 = WorkTypeConverters.intToState((int) sQLiteStatementPrepare4.getLong(1));
                        Data dataFromByteArray4 = Data.Companion.fromByteArray(sQLiteStatementPrepare4.getBlob(2));
                        int i20 = (int) sQLiteStatementPrepare4.getLong(3);
                        int i21 = (int) sQLiteStatementPrepare4.getLong(4);
                        long j19 = sQLiteStatementPrepare4.getLong(i4);
                        long j20 = sQLiteStatementPrepare4.getLong(15);
                        long j21 = sQLiteStatementPrepare4.getLong(16);
                        BackoffPolicy backoffPolicyIntToBackoffPolicy4 = WorkTypeConverters.intToBackoffPolicy((int) sQLiteStatementPrepare4.getLong(17));
                        long j22 = sQLiteStatementPrepare4.getLong(18);
                        long j23 = sQLiteStatementPrepare4.getLong(19);
                        int i22 = (int) sQLiteStatementPrepare4.getLong(20);
                        long j24 = sQLiteStatementPrepare4.getLong(21);
                        int i23 = (int) sQLiteStatementPrepare4.getLong(22);
                        Constraints constraints4 = new Constraints(WorkTypeConverters.b(sQLiteStatementPrepare4.getBlob(6)), WorkTypeConverters.intToNetworkType((int) sQLiteStatementPrepare4.getLong(5)), ((int) sQLiteStatementPrepare4.getLong(7)) != 0, ((int) sQLiteStatementPrepare4.getLong(8)) != 0, ((int) sQLiteStatementPrepare4.getLong(9)) != 0, ((int) sQLiteStatementPrepare4.getLong(10)) != 0, sQLiteStatementPrepare4.getLong(11), sQLiteStatementPrepare4.getLong(12), WorkTypeConverters.byteArrayToSetOfTriggers(sQLiteStatementPrepare4.getBlob(13)));
                        Object objA7 = wv0.A(ibVar7, sQLiteStatementPrepare4.getText(0));
                        objA7.getClass();
                        List list4 = (List) objA7;
                        Object objA8 = wv0.A(ibVar8, sQLiteStatementPrepare4.getText(0));
                        objA8.getClass();
                        arrayList4.add(new WorkSpec.WorkInfoPojo(text12, stateIntToState4, dataFromByteArray4, j19, j20, j21, constraints4, i20, backoffPolicyIntToBackoffPolicy4, j22, j23, i22, i21, j24, i23, list4, (List) objA8));
                        i4 = 14;
                        break;
                    }
                    return arrayList4;
                } finally {
                    sQLiteStatementPrepare4.close();
                }
            case 4:
                return b(obj);
            case 5:
                return d(obj);
            default:
                SQLiteConnection sQLiteConnection5 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion5 = WorkSpecDao_Impl.Companion;
                sQLiteConnection5.getClass();
                SQLiteStatement sQLiteStatementPrepare5 = sQLiteConnection5.prepare("SELECT id, state, output, run_attempt_count, generation, required_network_type, required_network_request, requires_charging, requires_device_idle, requires_battery_not_low, requires_storage_not_low, trigger_content_update_delay, trigger_max_content_delay, content_uri_triggers, initial_delay, interval_duration, flex_duration, backoff_policy, backoff_delay_duration, last_enqueue_time, period_count, next_schedule_time_override, stop_reason FROM workspec WHERE id IN (SELECT work_spec_id FROM workname WHERE name=?)");
                try {
                    sQLiteStatementPrepare5.mo10bindText(1, str);
                    ib ibVar9 = new ib(0);
                    ib ibVar10 = new ib(0);
                    while (sQLiteStatementPrepare5.step()) {
                        String text13 = sQLiteStatementPrepare5.getText(0);
                        if (!ibVar9.containsKey(text13)) {
                            ibVar9.put(text13, new ArrayList());
                        }
                        String text14 = sQLiteStatementPrepare5.getText(0);
                        if (!ibVar10.containsKey(text14)) {
                            ibVar10.put(text14, new ArrayList());
                        }
                    }
                    sQLiteStatementPrepare5.reset();
                    workSpecDao_Impl.b(sQLiteConnection5, ibVar9);
                    workSpecDao_Impl.a(sQLiteConnection5, ibVar10);
                    ArrayList arrayList5 = new ArrayList();
                    while (sQLiteStatementPrepare5.step()) {
                        String text15 = sQLiteStatementPrepare5.getText(0);
                        WorkInfo.State stateIntToState5 = WorkTypeConverters.intToState((int) sQLiteStatementPrepare5.getLong(1));
                        Data dataFromByteArray5 = Data.Companion.fromByteArray(sQLiteStatementPrepare5.getBlob(i7));
                        int i24 = (int) sQLiteStatementPrepare5.getLong(i6);
                        int i25 = (int) sQLiteStatementPrepare5.getLong(i5);
                        long j25 = sQLiteStatementPrepare5.getLong(14);
                        long j26 = sQLiteStatementPrepare5.getLong(i3);
                        long j27 = sQLiteStatementPrepare5.getLong(i2);
                        BackoffPolicy backoffPolicyIntToBackoffPolicy5 = WorkTypeConverters.intToBackoffPolicy((int) sQLiteStatementPrepare5.getLong(i));
                        long j28 = sQLiteStatementPrepare5.getLong(18);
                        long j29 = sQLiteStatementPrepare5.getLong(19);
                        int i26 = (int) sQLiteStatementPrepare5.getLong(20);
                        long j30 = sQLiteStatementPrepare5.getLong(21);
                        int i27 = (int) sQLiteStatementPrepare5.getLong(22);
                        Constraints constraints5 = new Constraints(WorkTypeConverters.b(sQLiteStatementPrepare5.getBlob(6)), WorkTypeConverters.intToNetworkType((int) sQLiteStatementPrepare5.getLong(5)), ((int) sQLiteStatementPrepare5.getLong(7)) != 0, ((int) sQLiteStatementPrepare5.getLong(8)) != 0, ((int) sQLiteStatementPrepare5.getLong(9)) != 0, ((int) sQLiteStatementPrepare5.getLong(10)) != 0, sQLiteStatementPrepare5.getLong(11), sQLiteStatementPrepare5.getLong(12), WorkTypeConverters.byteArrayToSetOfTriggers(sQLiteStatementPrepare5.getBlob(13)));
                        Object objA9 = wv0.A(ibVar9, sQLiteStatementPrepare5.getText(0));
                        objA9.getClass();
                        List list5 = (List) objA9;
                        Object objA10 = wv0.A(ibVar10, sQLiteStatementPrepare5.getText(0));
                        objA10.getClass();
                        arrayList5.add(new WorkSpec.WorkInfoPojo(text15, stateIntToState5, dataFromByteArray5, j25, j26, j27, constraints5, i24, backoffPolicyIntToBackoffPolicy5, j28, j29, i26, i25, j30, i27, list5, (List) objA10));
                        i = 17;
                        i2 = 16;
                        i3 = 15;
                        i5 = 4;
                        i6 = 3;
                        i7 = 2;
                        break;
                    }
                    return arrayList5;
                } finally {
                    sQLiteStatementPrepare5.close();
                }
        }
    }
}
