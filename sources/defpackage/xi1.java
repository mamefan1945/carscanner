package defpackage;

import androidx.room.RoomRawQuery;
import androidx.room.util.SQLiteStatementUtil;
import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteStatement;
import androidx.work.BackoffPolicy;
import androidx.work.Constraints;
import androidx.work.Data;
import androidx.work.NetworkType;
import androidx.work.WorkInfo;
import androidx.work.impl.model.RawWorkInfoDao_Impl;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkTypeConverters;
import java.util.ArrayList;
import java.util.List;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class xi1 implements Function1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ String b;
    public final /* synthetic */ RoomRawQuery c;
    public final /* synthetic */ RawWorkInfoDao_Impl d;

    public /* synthetic */ xi1(String str, RoomRawQuery roomRawQuery, RawWorkInfoDao_Impl rawWorkInfoDao_Impl, byte b) {
        this.a = b;
        this.b = str;
        this.c = roomRawQuery;
        this.d = rawWorkInfoDao_Impl;
    }

    private final Object b(Object obj) throws Exception {
        boolean z;
        boolean z2;
        boolean z3;
        boolean z4;
        RoomRawQuery roomRawQuery = this.c;
        RawWorkInfoDao_Impl rawWorkInfoDao_Impl = this.d;
        SQLiteConnection sQLiteConnection = (SQLiteConnection) obj;
        RawWorkInfoDao_Impl.Companion companion = RawWorkInfoDao_Impl.Companion;
        sQLiteConnection.getClass();
        SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare(this.b);
        try {
            roomRawQuery.getBindingFunction().invoke(sQLiteStatementPrepare);
            int columnIndex = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "id");
            int columnIndex2 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "state");
            int columnIndex3 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "output");
            int columnIndex4 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "initial_delay");
            int columnIndex5 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "interval_duration");
            int columnIndex6 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "flex_duration");
            int columnIndex7 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "run_attempt_count");
            int columnIndex8 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "backoff_policy");
            int columnIndex9 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "backoff_delay_duration");
            int columnIndex10 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "last_enqueue_time");
            int columnIndex11 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "period_count");
            int columnIndex12 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "generation");
            int columnIndex13 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "next_schedule_time_override");
            int columnIndex14 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "stop_reason");
            int columnIndex15 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "required_network_type");
            int columnIndex16 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "required_network_request");
            int columnIndex17 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "requires_charging");
            int columnIndex18 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "requires_device_idle");
            int columnIndex19 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "requires_battery_not_low");
            int columnIndex20 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "requires_storage_not_low");
            int columnIndex21 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "trigger_content_update_delay");
            int columnIndex22 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "trigger_max_content_delay");
            int columnIndex23 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "content_uri_triggers");
            int i = columnIndex12;
            ib ibVar = new ib(0);
            int i2 = columnIndex11;
            ib ibVar2 = new ib(0);
            while (sQLiteStatementPrepare.step()) {
                String text = sQLiteStatementPrepare.getText(columnIndex);
                if (!ibVar.containsKey(text)) {
                    ibVar.put(text, new ArrayList());
                }
                String text2 = sQLiteStatementPrepare.getText(columnIndex);
                if (!ibVar2.containsKey(text2)) {
                    ibVar2.put(text2, new ArrayList());
                }
                columnIndex10 = columnIndex10;
            }
            int i3 = columnIndex10;
            sQLiteStatementPrepare.reset();
            rawWorkInfoDao_Impl.b(sQLiteConnection, ibVar);
            rawWorkInfoDao_Impl.a(sQLiteConnection, ibVar2);
            ArrayList arrayList = new ArrayList();
            while (sQLiteStatementPrepare.step()) {
                if (columnIndex == -1) {
                    throw new IllegalStateException("Missing value for a NON-NULL column 'id', found NULL value instead.");
                }
                String text3 = sQLiteStatementPrepare.getText(columnIndex);
                if (columnIndex2 == -1) {
                    throw new IllegalStateException("Missing value for a NON-NULL column 'state', found NULL value instead.");
                }
                ib ibVar3 = ibVar2;
                WorkInfo.State stateIntToState = WorkTypeConverters.intToState((int) sQLiteStatementPrepare.getLong(columnIndex2));
                if (columnIndex3 == -1) {
                    throw new IllegalStateException("Missing value for a NON-NULL column 'output', found NULL value instead.");
                }
                Data dataFromByteArray = Data.Companion.fromByteArray(sQLiteStatementPrepare.getBlob(columnIndex3));
                long j = columnIndex4 == -1 ? 0L : sQLiteStatementPrepare.getLong(columnIndex4);
                long j2 = columnIndex5 == -1 ? 0L : sQLiteStatementPrepare.getLong(columnIndex5);
                long j3 = columnIndex6 == -1 ? 0L : sQLiteStatementPrepare.getLong(columnIndex6);
                int i4 = columnIndex7 == -1 ? 0 : (int) sQLiteStatementPrepare.getLong(columnIndex7);
                if (columnIndex8 == -1) {
                    throw new IllegalStateException("Missing value for a NON-NULL column 'backoff_policy', found NULL value instead.");
                }
                int i5 = columnIndex3;
                int i6 = columnIndex4;
                BackoffPolicy backoffPolicyIntToBackoffPolicy = WorkTypeConverters.intToBackoffPolicy((int) sQLiteStatementPrepare.getLong(columnIndex8));
                long j4 = columnIndex9 == -1 ? 0L : sQLiteStatementPrepare.getLong(columnIndex9);
                int i7 = i3;
                long j5 = i7 == -1 ? 0L : sQLiteStatementPrepare.getLong(i7);
                int i8 = i2;
                int i9 = i8 == -1 ? 0 : (int) sQLiteStatementPrepare.getLong(i8);
                int i10 = i;
                int i11 = i10 == -1 ? 0 : (int) sQLiteStatementPrepare.getLong(i10);
                int i12 = columnIndex13;
                long j6 = i12 == -1 ? 0L : sQLiteStatementPrepare.getLong(i12);
                int i13 = columnIndex14;
                int i14 = i13 == -1 ? 0 : (int) sQLiteStatementPrepare.getLong(i13);
                int i15 = columnIndex15;
                if (i15 == -1) {
                    throw new IllegalStateException("Missing value for a NON-NULL column 'required_network_type', found NULL value instead.");
                }
                NetworkType networkTypeIntToNetworkType = WorkTypeConverters.intToNetworkType((int) sQLiteStatementPrepare.getLong(i15));
                int i16 = columnIndex16;
                if (i16 == -1) {
                    throw new IllegalStateException("Missing value for a NON-NULL column 'required_network_request', found NULL value instead.");
                }
                o61 o61VarB = WorkTypeConverters.b(sQLiteStatementPrepare.getBlob(i16));
                int i17 = columnIndex17;
                if (i17 == -1) {
                    z = false;
                } else {
                    z = ((int) sQLiteStatementPrepare.getLong(i17)) != 0;
                }
                int i18 = columnIndex18;
                if (i18 == -1) {
                    z2 = false;
                } else {
                    z2 = ((int) sQLiteStatementPrepare.getLong(i18)) != 0;
                }
                int i19 = columnIndex19;
                if (i19 == -1) {
                    z3 = false;
                } else {
                    z3 = ((int) sQLiteStatementPrepare.getLong(i19)) != 0;
                }
                int i20 = columnIndex20;
                if (i20 == -1) {
                    z4 = false;
                } else {
                    z4 = ((int) sQLiteStatementPrepare.getLong(i20)) != 0;
                }
                int i21 = columnIndex21;
                long j7 = i21 == -1 ? 0L : sQLiteStatementPrepare.getLong(i21);
                int i22 = columnIndex22;
                long j8 = i22 == -1 ? 0L : sQLiteStatementPrepare.getLong(i22);
                int i23 = columnIndex2;
                int i24 = columnIndex23;
                if (i24 == -1) {
                    throw new IllegalStateException("Missing value for a NON-NULL column 'content_uri_triggers', found NULL value instead.");
                }
                Constraints constraints = new Constraints(o61VarB, networkTypeIntToNetworkType, z, z2, z3, z4, j7, j8, WorkTypeConverters.byteArrayToSetOfTriggers(sQLiteStatementPrepare.getBlob(i24)));
                Object objA = wv0.A(ibVar, sQLiteStatementPrepare.getText(columnIndex));
                objA.getClass();
                List list = (List) objA;
                Object objA2 = wv0.A(ibVar3, sQLiteStatementPrepare.getText(columnIndex));
                objA2.getClass();
                arrayList.add(new WorkSpec.WorkInfoPojo(text3, stateIntToState, dataFromByteArray, j, j2, j3, constraints, i4, backoffPolicyIntToBackoffPolicy, j4, j5, i9, i11, j6, i14, list, (List) objA2));
                columnIndex23 = i24;
                columnIndex21 = i21;
                columnIndex22 = i22;
                columnIndex2 = i23;
                columnIndex16 = i16;
                columnIndex5 = columnIndex5;
                columnIndex6 = columnIndex6;
                i3 = i7;
                columnIndex20 = i20;
                columnIndex14 = i13;
                columnIndex15 = i15;
                columnIndex17 = i17;
                columnIndex18 = i18;
                i2 = i8;
                columnIndex4 = i6;
                i = i10;
                columnIndex19 = i19;
                columnIndex3 = i5;
                ibVar2 = ibVar3;
                columnIndex13 = i12;
            }
            sQLiteStatementPrepare.close();
            return arrayList;
        } catch (Throwable th) {
            sQLiteStatementPrepare.close();
            throw th;
        }
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) throws Exception {
        int i;
        int i2;
        int i3;
        int i4;
        int i5;
        boolean z;
        int i6;
        boolean z2;
        int i7;
        boolean z3;
        int i8;
        boolean z4;
        int i9;
        int i10;
        int i11;
        int i12;
        int i13;
        long j;
        int i14;
        int i15;
        boolean z5;
        int i16;
        boolean z6;
        int i17;
        boolean z7;
        int i18;
        boolean z8;
        int i19;
        byte b = this.a;
        RawWorkInfoDao_Impl rawWorkInfoDao_Impl = this.d;
        RoomRawQuery roomRawQuery = this.c;
        String str = this.b;
        switch (b) {
            case 0:
                SQLiteConnection sQLiteConnection = (SQLiteConnection) obj;
                RawWorkInfoDao_Impl.Companion companion = RawWorkInfoDao_Impl.Companion;
                sQLiteConnection.getClass();
                SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare(str);
                try {
                    roomRawQuery.getBindingFunction().invoke(sQLiteStatementPrepare);
                    int columnIndex = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "id");
                    int columnIndex2 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "state");
                    int columnIndex3 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "output");
                    int columnIndex4 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "initial_delay");
                    int columnIndex5 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "interval_duration");
                    int columnIndex6 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "flex_duration");
                    int columnIndex7 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "run_attempt_count");
                    int columnIndex8 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "backoff_policy");
                    int columnIndex9 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "backoff_delay_duration");
                    int columnIndex10 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "last_enqueue_time");
                    int columnIndex11 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "period_count");
                    int columnIndex12 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "generation");
                    int columnIndex13 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "next_schedule_time_override");
                    int columnIndex14 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "stop_reason");
                    int columnIndex15 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "required_network_type");
                    int columnIndex16 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "required_network_request");
                    int columnIndex17 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "requires_charging");
                    int columnIndex18 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "requires_device_idle");
                    int columnIndex19 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "requires_battery_not_low");
                    int columnIndex20 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "requires_storage_not_low");
                    int columnIndex21 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "trigger_content_update_delay");
                    int columnIndex22 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "trigger_max_content_delay");
                    int columnIndex23 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "content_uri_triggers");
                    int i20 = columnIndex14;
                    ib ibVar = new ib(0);
                    int i21 = columnIndex13;
                    ib ibVar2 = new ib(0);
                    while (sQLiteStatementPrepare.step()) {
                        String text = sQLiteStatementPrepare.getText(columnIndex);
                        if (!ibVar.containsKey(text)) {
                            ibVar.put(text, new ArrayList());
                        }
                        String text2 = sQLiteStatementPrepare.getText(columnIndex);
                        if (!ibVar2.containsKey(text2)) {
                            ibVar2.put(text2, new ArrayList());
                        }
                        columnIndex12 = columnIndex12;
                    }
                    int i22 = columnIndex12;
                    sQLiteStatementPrepare.reset();
                    rawWorkInfoDao_Impl.b(sQLiteConnection, ibVar);
                    rawWorkInfoDao_Impl.a(sQLiteConnection, ibVar2);
                    ArrayList arrayList = new ArrayList();
                    while (sQLiteStatementPrepare.step()) {
                        if (columnIndex == -1) {
                            throw new IllegalStateException("Missing value for a NON-NULL column 'id', found NULL value instead.");
                        }
                        String text3 = sQLiteStatementPrepare.getText(columnIndex);
                        if (columnIndex2 == -1) {
                            throw new IllegalStateException("Missing value for a NON-NULL column 'state', found NULL value instead.");
                        }
                        int i23 = columnIndex11;
                        WorkInfo.State stateIntToState = WorkTypeConverters.intToState((int) sQLiteStatementPrepare.getLong(columnIndex2));
                        if (columnIndex3 == -1) {
                            throw new IllegalStateException("Missing value for a NON-NULL column 'output', found NULL value instead.");
                        }
                        Data dataFromByteArray = Data.Companion.fromByteArray(sQLiteStatementPrepare.getBlob(columnIndex3));
                        int i24 = -1;
                        long j2 = columnIndex4 == -1 ? 0L : sQLiteStatementPrepare.getLong(columnIndex4);
                        long j3 = columnIndex5 == -1 ? 0L : sQLiteStatementPrepare.getLong(columnIndex5);
                        long j4 = columnIndex6 == -1 ? 0L : sQLiteStatementPrepare.getLong(columnIndex6);
                        if (columnIndex7 == -1) {
                            i = 0;
                        } else {
                            i = (int) sQLiteStatementPrepare.getLong(columnIndex7);
                            i24 = -1;
                        }
                        if (columnIndex8 == i24) {
                            throw new IllegalStateException("Missing value for a NON-NULL column 'backoff_policy', found NULL value instead.");
                        }
                        BackoffPolicy backoffPolicyIntToBackoffPolicy = WorkTypeConverters.intToBackoffPolicy((int) sQLiteStatementPrepare.getLong(columnIndex8));
                        long j5 = columnIndex9 == -1 ? 0L : sQLiteStatementPrepare.getLong(columnIndex9);
                        long j6 = columnIndex10 == -1 ? 0L : sQLiteStatementPrepare.getLong(columnIndex10);
                        int i25 = i23 == -1 ? 0 : (int) sQLiteStatementPrepare.getLong(i23);
                        int i26 = i22;
                        if (i26 == -1) {
                            i3 = -1;
                            i2 = 0;
                        } else {
                            i2 = (int) sQLiteStatementPrepare.getLong(i26);
                            i3 = -1;
                        }
                        int i27 = i21;
                        long j7 = i27 == i3 ? 0L : sQLiteStatementPrepare.getLong(i27);
                        int i28 = i20;
                        if (i28 == i3) {
                            i4 = 0;
                            i5 = i3;
                        } else {
                            i4 = (int) sQLiteStatementPrepare.getLong(i28);
                            i5 = -1;
                        }
                        int i29 = columnIndex15;
                        if (i29 == i5) {
                            throw new IllegalStateException("Missing value for a NON-NULL column 'required_network_type', found NULL value instead.");
                        }
                        int i30 = columnIndex7;
                        NetworkType networkTypeIntToNetworkType = WorkTypeConverters.intToNetworkType((int) sQLiteStatementPrepare.getLong(i29));
                        int i31 = columnIndex16;
                        if (i31 == -1) {
                            throw new IllegalStateException("Missing value for a NON-NULL column 'required_network_request', found NULL value instead.");
                        }
                        o61 o61VarB = WorkTypeConverters.b(sQLiteStatementPrepare.getBlob(i31));
                        int i32 = columnIndex2;
                        int i33 = columnIndex17;
                        if (i33 == -1) {
                            z = false;
                            i6 = -1;
                        } else {
                            z = ((int) sQLiteStatementPrepare.getLong(i33)) != 0;
                            i6 = -1;
                        }
                        int i34 = columnIndex18;
                        if (i34 == i6) {
                            z2 = false;
                            i7 = i6;
                        } else {
                            z2 = ((int) sQLiteStatementPrepare.getLong(i34)) != 0;
                            i7 = -1;
                        }
                        int i35 = columnIndex19;
                        if (i35 == i7) {
                            z3 = false;
                            i8 = i7;
                        } else {
                            z3 = ((int) sQLiteStatementPrepare.getLong(i35)) != 0;
                            i8 = -1;
                        }
                        int i36 = columnIndex20;
                        if (i36 == i8) {
                            z4 = false;
                            i9 = i8;
                        } else {
                            z4 = ((int) sQLiteStatementPrepare.getLong(i36)) != 0;
                            i9 = -1;
                        }
                        int i37 = columnIndex21;
                        long j8 = i37 == i9 ? 0L : sQLiteStatementPrepare.getLong(i37);
                        int i38 = columnIndex22;
                        long j9 = i38 == i9 ? 0L : sQLiteStatementPrepare.getLong(i38);
                        columnIndex22 = i38;
                        int i39 = columnIndex23;
                        if (i39 == i9) {
                            throw new IllegalStateException("Missing value for a NON-NULL column 'content_uri_triggers', found NULL value instead.");
                        }
                        Constraints constraints = new Constraints(o61VarB, networkTypeIntToNetworkType, z, z2, z3, z4, j8, j9, WorkTypeConverters.byteArrayToSetOfTriggers(sQLiteStatementPrepare.getBlob(i39)));
                        Object objA = wv0.A(ibVar, sQLiteStatementPrepare.getText(columnIndex));
                        objA.getClass();
                        columnIndex23 = i39;
                        Object objA2 = wv0.A(ibVar2, sQLiteStatementPrepare.getText(columnIndex));
                        objA2.getClass();
                        arrayList.add(new WorkSpec.WorkInfoPojo(text3, stateIntToState, dataFromByteArray, j2, j3, j4, constraints, i, backoffPolicyIntToBackoffPolicy, j5, j6, i25, i2, j7, i4, (List) objA, (List) objA2));
                        columnIndex19 = i35;
                        columnIndex6 = columnIndex6;
                        columnIndex17 = i33;
                        columnIndex21 = i37;
                        columnIndex4 = columnIndex4;
                        i20 = i28;
                        columnIndex2 = i32;
                        columnIndex3 = columnIndex3;
                        columnIndex11 = i23;
                        i22 = i26;
                        columnIndex16 = i31;
                        columnIndex20 = i36;
                        columnIndex10 = columnIndex10;
                        columnIndex8 = columnIndex8;
                        columnIndex5 = columnIndex5;
                        i21 = i27;
                        columnIndex18 = i34;
                        columnIndex7 = i30;
                        columnIndex15 = i29;
                        columnIndex9 = columnIndex9;
                    }
                    sQLiteStatementPrepare.close();
                    return arrayList;
                } catch (Throwable th) {
                    sQLiteStatementPrepare.close();
                    throw th;
                }
            case 1:
                return b(obj);
            default:
                SQLiteConnection sQLiteConnection2 = (SQLiteConnection) obj;
                RawWorkInfoDao_Impl.Companion companion2 = RawWorkInfoDao_Impl.Companion;
                sQLiteConnection2.getClass();
                SQLiteStatement sQLiteStatementPrepare2 = sQLiteConnection2.prepare(str);
                try {
                    roomRawQuery.getBindingFunction().invoke(sQLiteStatementPrepare2);
                    int columnIndex24 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "id");
                    int columnIndex25 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "state");
                    int columnIndex26 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "output");
                    int columnIndex27 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "initial_delay");
                    int columnIndex28 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "interval_duration");
                    int columnIndex29 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "flex_duration");
                    int columnIndex30 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "run_attempt_count");
                    int columnIndex31 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "backoff_policy");
                    int columnIndex32 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "backoff_delay_duration");
                    int columnIndex33 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "last_enqueue_time");
                    int columnIndex34 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "period_count");
                    int columnIndex35 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "generation");
                    int columnIndex36 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "next_schedule_time_override");
                    int columnIndex37 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "stop_reason");
                    int columnIndex38 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "required_network_type");
                    int columnIndex39 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "required_network_request");
                    int columnIndex40 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "requires_charging");
                    int columnIndex41 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "requires_device_idle");
                    int columnIndex42 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "requires_battery_not_low");
                    int columnIndex43 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "requires_storage_not_low");
                    int columnIndex44 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "trigger_content_update_delay");
                    int columnIndex45 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "trigger_max_content_delay");
                    int columnIndex46 = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare2, "content_uri_triggers");
                    int i40 = columnIndex37;
                    ib ibVar3 = new ib(0);
                    int i41 = columnIndex36;
                    ib ibVar4 = new ib(0);
                    while (sQLiteStatementPrepare2.step()) {
                        String text4 = sQLiteStatementPrepare2.getText(columnIndex24);
                        if (!ibVar3.containsKey(text4)) {
                            ibVar3.put(text4, new ArrayList());
                        }
                        String text5 = sQLiteStatementPrepare2.getText(columnIndex24);
                        if (!ibVar4.containsKey(text5)) {
                            ibVar4.put(text5, new ArrayList());
                        }
                        columnIndex35 = columnIndex35;
                    }
                    int i42 = columnIndex35;
                    sQLiteStatementPrepare2.reset();
                    rawWorkInfoDao_Impl.b(sQLiteConnection2, ibVar3);
                    rawWorkInfoDao_Impl.a(sQLiteConnection2, ibVar4);
                    ArrayList arrayList2 = new ArrayList();
                    while (sQLiteStatementPrepare2.step()) {
                        if (columnIndex24 == -1) {
                            throw new IllegalStateException("Missing value for a NON-NULL column 'id', found NULL value instead.");
                        }
                        String text6 = sQLiteStatementPrepare2.getText(columnIndex24);
                        if (columnIndex25 == -1) {
                            throw new IllegalStateException("Missing value for a NON-NULL column 'state', found NULL value instead.");
                        }
                        int i43 = columnIndex34;
                        WorkInfo.State stateIntToState2 = WorkTypeConverters.intToState((int) sQLiteStatementPrepare2.getLong(columnIndex25));
                        if (columnIndex26 == -1) {
                            throw new IllegalStateException("Missing value for a NON-NULL column 'output', found NULL value instead.");
                        }
                        Data dataFromByteArray2 = Data.Companion.fromByteArray(sQLiteStatementPrepare2.getBlob(columnIndex26));
                        int i44 = -1;
                        long j10 = columnIndex27 == -1 ? 0L : sQLiteStatementPrepare2.getLong(columnIndex27);
                        long j11 = columnIndex28 == -1 ? 0L : sQLiteStatementPrepare2.getLong(columnIndex28);
                        long j12 = columnIndex29 == -1 ? 0L : sQLiteStatementPrepare2.getLong(columnIndex29);
                        if (columnIndex30 == -1) {
                            i10 = 0;
                        } else {
                            i10 = (int) sQLiteStatementPrepare2.getLong(columnIndex30);
                            i44 = -1;
                        }
                        if (columnIndex31 == i44) {
                            throw new IllegalStateException("Missing value for a NON-NULL column 'backoff_policy', found NULL value instead.");
                        }
                        BackoffPolicy backoffPolicyIntToBackoffPolicy2 = WorkTypeConverters.intToBackoffPolicy((int) sQLiteStatementPrepare2.getLong(columnIndex31));
                        long j13 = columnIndex32 == -1 ? 0L : sQLiteStatementPrepare2.getLong(columnIndex32);
                        long j14 = columnIndex33 == -1 ? 0L : sQLiteStatementPrepare2.getLong(columnIndex33);
                        int i45 = i43 == -1 ? 0 : (int) sQLiteStatementPrepare2.getLong(i43);
                        i42 = i42;
                        if (i42 == -1) {
                            i11 = 0;
                            i12 = -1;
                        } else {
                            i11 = (int) sQLiteStatementPrepare2.getLong(i42);
                            i12 = -1;
                        }
                        int i46 = i41;
                        if (i46 == i12) {
                            i13 = i40;
                            j = 0;
                        } else {
                            i13 = i40;
                            j = sQLiteStatementPrepare2.getLong(i46);
                        }
                        if (i13 == i12) {
                            i14 = 0;
                            i15 = i12;
                        } else {
                            i14 = (int) sQLiteStatementPrepare2.getLong(i13);
                            i15 = -1;
                        }
                        int i47 = columnIndex38;
                        if (i47 == i15) {
                            throw new IllegalStateException("Missing value for a NON-NULL column 'required_network_type', found NULL value instead.");
                        }
                        NetworkType networkTypeIntToNetworkType2 = WorkTypeConverters.intToNetworkType((int) sQLiteStatementPrepare2.getLong(i47));
                        int i48 = columnIndex39;
                        if (i48 == -1) {
                            throw new IllegalStateException("Missing value for a NON-NULL column 'required_network_request', found NULL value instead.");
                        }
                        o61 o61VarB2 = WorkTypeConverters.b(sQLiteStatementPrepare2.getBlob(i48));
                        int i49 = i13;
                        int i50 = columnIndex40;
                        if (i50 == -1) {
                            z5 = false;
                            i16 = -1;
                        } else {
                            z5 = ((int) sQLiteStatementPrepare2.getLong(i50)) != 0;
                            i16 = -1;
                        }
                        int i51 = columnIndex41;
                        if (i51 == i16) {
                            z6 = false;
                            i17 = i16;
                        } else {
                            z6 = ((int) sQLiteStatementPrepare2.getLong(i51)) != 0;
                            i17 = -1;
                        }
                        int i52 = columnIndex42;
                        if (i52 == i17) {
                            z7 = false;
                            i18 = i17;
                        } else {
                            z7 = ((int) sQLiteStatementPrepare2.getLong(i52)) != 0;
                            i18 = -1;
                        }
                        int i53 = columnIndex43;
                        if (i53 == i18) {
                            z8 = false;
                            i19 = i18;
                        } else {
                            z8 = ((int) sQLiteStatementPrepare2.getLong(i53)) != 0;
                            i19 = -1;
                        }
                        int i54 = columnIndex44;
                        long j15 = i54 == i19 ? 0L : sQLiteStatementPrepare2.getLong(i54);
                        int i55 = columnIndex45;
                        long j16 = i55 == i19 ? 0L : sQLiteStatementPrepare2.getLong(i55);
                        columnIndex45 = i55;
                        int i56 = columnIndex46;
                        if (i56 == i19) {
                            throw new IllegalStateException("Missing value for a NON-NULL column 'content_uri_triggers', found NULL value instead.");
                        }
                        Constraints constraints2 = new Constraints(o61VarB2, networkTypeIntToNetworkType2, z5, z6, z7, z8, j15, j16, WorkTypeConverters.byteArrayToSetOfTriggers(sQLiteStatementPrepare2.getBlob(i56)));
                        Object objA3 = wv0.A(ibVar3, sQLiteStatementPrepare2.getText(columnIndex24));
                        objA3.getClass();
                        columnIndex46 = i56;
                        Object objA4 = wv0.A(ibVar4, sQLiteStatementPrepare2.getText(columnIndex24));
                        objA4.getClass();
                        arrayList2.add(new WorkSpec.WorkInfoPojo(text6, stateIntToState2, dataFromByteArray2, j10, j11, j12, constraints2, i10, backoffPolicyIntToBackoffPolicy2, j13, j14, i45, i11, j, i14, (List) objA3, (List) objA4));
                        columnIndex34 = i43;
                        columnIndex38 = i47;
                        columnIndex42 = i52;
                        columnIndex31 = columnIndex31;
                        columnIndex40 = i50;
                        columnIndex44 = i54;
                        columnIndex29 = columnIndex29;
                        i41 = i46;
                        columnIndex28 = columnIndex28;
                        columnIndex25 = columnIndex25;
                        columnIndex43 = i53;
                        i40 = i49;
                        columnIndex30 = columnIndex30;
                        columnIndex39 = i48;
                        columnIndex41 = i51;
                        columnIndex33 = columnIndex33;
                        columnIndex32 = columnIndex32;
                    }
                    sQLiteStatementPrepare2.close();
                    return arrayList2;
                } catch (Throwable th2) {
                    sQLiteStatementPrepare2.close();
                    throw th2;
                }
        }
    }
}
