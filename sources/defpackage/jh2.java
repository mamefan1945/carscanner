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
import java.util.Iterator;
import java.util.List;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class jh2 implements Function1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ String b;
    public final /* synthetic */ List c;
    public final /* synthetic */ WorkSpecDao_Impl d;

    public /* synthetic */ jh2(String str, List list, WorkSpecDao_Impl workSpecDao_Impl, byte b) {
        this.a = b;
        this.b = str;
        this.c = list;
        this.d = workSpecDao_Impl;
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
        int i8 = 1;
        int i9 = 0;
        WorkSpecDao_Impl workSpecDao_Impl = this.d;
        List list = this.c;
        String str = this.b;
        switch (b) {
            case 0:
                SQLiteConnection sQLiteConnection = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion = WorkSpecDao_Impl.Companion;
                sQLiteConnection.getClass();
                SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare(str);
                try {
                    Iterator it = list.iterator();
                    int i10 = 1;
                    while (it.hasNext()) {
                        sQLiteStatementPrepare.mo10bindText(i10, (String) it.next());
                        i10++;
                    }
                    int i11 = 0;
                    ib ibVar = new ib(0);
                    ib ibVar2 = new ib(0);
                    while (sQLiteStatementPrepare.step()) {
                        String text = sQLiteStatementPrepare.getText(i11);
                        if (!ibVar.containsKey(text)) {
                            ibVar.put(text, new ArrayList());
                        }
                        String text2 = sQLiteStatementPrepare.getText(0);
                        if (!ibVar2.containsKey(text2)) {
                            ibVar2.put(text2, new ArrayList());
                        }
                        i11 = 0;
                    }
                    sQLiteStatementPrepare.reset();
                    workSpecDao_Impl.b(sQLiteConnection, ibVar);
                    workSpecDao_Impl.a(sQLiteConnection, ibVar2);
                    ArrayList arrayList = new ArrayList();
                    while (sQLiteStatementPrepare.step()) {
                        String text3 = sQLiteStatementPrepare.getText(0);
                        WorkInfo.State stateIntToState = WorkTypeConverters.intToState((int) sQLiteStatementPrepare.getLong(i8));
                        Data dataFromByteArray = Data.Companion.fromByteArray(sQLiteStatementPrepare.getBlob(2));
                        int i12 = (int) sQLiteStatementPrepare.getLong(3);
                        int i13 = (int) sQLiteStatementPrepare.getLong(4);
                        long j = sQLiteStatementPrepare.getLong(14);
                        long j2 = sQLiteStatementPrepare.getLong(15);
                        long j3 = sQLiteStatementPrepare.getLong(16);
                        BackoffPolicy backoffPolicyIntToBackoffPolicy = WorkTypeConverters.intToBackoffPolicy((int) sQLiteStatementPrepare.getLong(17));
                        long j4 = sQLiteStatementPrepare.getLong(18);
                        long j5 = sQLiteStatementPrepare.getLong(19);
                        int i14 = (int) sQLiteStatementPrepare.getLong(20);
                        long j6 = sQLiteStatementPrepare.getLong(21);
                        int i15 = (int) sQLiteStatementPrepare.getLong(22);
                        Constraints constraints = new Constraints(WorkTypeConverters.b(sQLiteStatementPrepare.getBlob(6)), WorkTypeConverters.intToNetworkType((int) sQLiteStatementPrepare.getLong(5)), ((int) sQLiteStatementPrepare.getLong(7)) != 0, ((int) sQLiteStatementPrepare.getLong(8)) != 0, ((int) sQLiteStatementPrepare.getLong(9)) != 0, ((int) sQLiteStatementPrepare.getLong(10)) != 0, sQLiteStatementPrepare.getLong(11), sQLiteStatementPrepare.getLong(12), WorkTypeConverters.byteArrayToSetOfTriggers(sQLiteStatementPrepare.getBlob(13)));
                        Object objA = wv0.A(ibVar, sQLiteStatementPrepare.getText(0));
                        objA.getClass();
                        List list2 = (List) objA;
                        Object objA2 = wv0.A(ibVar2, sQLiteStatementPrepare.getText(0));
                        objA2.getClass();
                        arrayList.add(new WorkSpec.WorkInfoPojo(text3, stateIntToState, dataFromByteArray, j, j2, j3, constraints, i12, backoffPolicyIntToBackoffPolicy, j4, j5, i14, i13, j6, i15, list2, (List) objA2));
                        i8 = 1;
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
                SQLiteStatement sQLiteStatementPrepare2 = sQLiteConnection2.prepare(str);
                try {
                    Iterator it2 = list.iterator();
                    int i16 = 1;
                    while (it2.hasNext()) {
                        sQLiteStatementPrepare2.mo10bindText(i16, (String) it2.next());
                        i16++;
                    }
                    int i17 = 0;
                    ib ibVar3 = new ib(0);
                    ib ibVar4 = new ib(0);
                    while (sQLiteStatementPrepare2.step()) {
                        String text4 = sQLiteStatementPrepare2.getText(i17);
                        if (!ibVar3.containsKey(text4)) {
                            ibVar3.put(text4, new ArrayList());
                        }
                        String text5 = sQLiteStatementPrepare2.getText(0);
                        if (!ibVar4.containsKey(text5)) {
                            ibVar4.put(text5, new ArrayList());
                        }
                        i17 = 0;
                    }
                    sQLiteStatementPrepare2.reset();
                    workSpecDao_Impl.b(sQLiteConnection2, ibVar3);
                    workSpecDao_Impl.a(sQLiteConnection2, ibVar4);
                    ArrayList arrayList2 = new ArrayList();
                    while (sQLiteStatementPrepare2.step()) {
                        String text6 = sQLiteStatementPrepare2.getText(0);
                        WorkInfo.State stateIntToState2 = WorkTypeConverters.intToState((int) sQLiteStatementPrepare2.getLong(1));
                        Data dataFromByteArray2 = Data.Companion.fromByteArray(sQLiteStatementPrepare2.getBlob(2));
                        int i18 = (int) sQLiteStatementPrepare2.getLong(3);
                        int i19 = (int) sQLiteStatementPrepare2.getLong(4);
                        long j7 = sQLiteStatementPrepare2.getLong(14);
                        long j8 = sQLiteStatementPrepare2.getLong(15);
                        long j9 = sQLiteStatementPrepare2.getLong(16);
                        BackoffPolicy backoffPolicyIntToBackoffPolicy2 = WorkTypeConverters.intToBackoffPolicy((int) sQLiteStatementPrepare2.getLong(17));
                        long j10 = sQLiteStatementPrepare2.getLong(18);
                        long j11 = sQLiteStatementPrepare2.getLong(19);
                        int i20 = (int) sQLiteStatementPrepare2.getLong(20);
                        long j12 = sQLiteStatementPrepare2.getLong(21);
                        int i21 = (int) sQLiteStatementPrepare2.getLong(22);
                        Constraints constraints2 = new Constraints(WorkTypeConverters.b(sQLiteStatementPrepare2.getBlob(6)), WorkTypeConverters.intToNetworkType((int) sQLiteStatementPrepare2.getLong(5)), ((int) sQLiteStatementPrepare2.getLong(7)) != 0, ((int) sQLiteStatementPrepare2.getLong(8)) != 0, ((int) sQLiteStatementPrepare2.getLong(9)) != 0, ((int) sQLiteStatementPrepare2.getLong(10)) != 0, sQLiteStatementPrepare2.getLong(11), sQLiteStatementPrepare2.getLong(12), WorkTypeConverters.byteArrayToSetOfTriggers(sQLiteStatementPrepare2.getBlob(13)));
                        Object objA3 = wv0.A(ibVar3, sQLiteStatementPrepare2.getText(0));
                        objA3.getClass();
                        List list3 = (List) objA3;
                        Object objA4 = wv0.A(ibVar4, sQLiteStatementPrepare2.getText(0));
                        objA4.getClass();
                        arrayList2.add(new WorkSpec.WorkInfoPojo(text6, stateIntToState2, dataFromByteArray2, j7, j8, j9, constraints2, i18, backoffPolicyIntToBackoffPolicy2, j10, j11, i20, i19, j12, i21, list3, (List) objA4));
                        break;
                    }
                    return arrayList2;
                } finally {
                    sQLiteStatementPrepare2.close();
                }
            default:
                SQLiteConnection sQLiteConnection3 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion3 = WorkSpecDao_Impl.Companion;
                sQLiteConnection3.getClass();
                SQLiteStatement sQLiteStatementPrepare3 = sQLiteConnection3.prepare(str);
                try {
                    Iterator it3 = list.iterator();
                    int i22 = 1;
                    while (it3.hasNext()) {
                        sQLiteStatementPrepare3.mo10bindText(i22, (String) it3.next());
                        i22++;
                    }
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
                        String text9 = sQLiteStatementPrepare3.getText(i9);
                        WorkInfo.State stateIntToState3 = WorkTypeConverters.intToState((int) sQLiteStatementPrepare3.getLong(1));
                        Data dataFromByteArray3 = Data.Companion.fromByteArray(sQLiteStatementPrepare3.getBlob(i7));
                        int i23 = (int) sQLiteStatementPrepare3.getLong(i6);
                        int i24 = (int) sQLiteStatementPrepare3.getLong(i5);
                        long j13 = sQLiteStatementPrepare3.getLong(i4);
                        long j14 = sQLiteStatementPrepare3.getLong(i3);
                        long j15 = sQLiteStatementPrepare3.getLong(i2);
                        BackoffPolicy backoffPolicyIntToBackoffPolicy3 = WorkTypeConverters.intToBackoffPolicy((int) sQLiteStatementPrepare3.getLong(i));
                        long j16 = sQLiteStatementPrepare3.getLong(18);
                        long j17 = sQLiteStatementPrepare3.getLong(19);
                        int i25 = (int) sQLiteStatementPrepare3.getLong(20);
                        long j18 = sQLiteStatementPrepare3.getLong(21);
                        int i26 = (int) sQLiteStatementPrepare3.getLong(22);
                        Constraints constraints3 = new Constraints(WorkTypeConverters.b(sQLiteStatementPrepare3.getBlob(6)), WorkTypeConverters.intToNetworkType((int) sQLiteStatementPrepare3.getLong(5)), ((int) sQLiteStatementPrepare3.getLong(7)) != 0, ((int) sQLiteStatementPrepare3.getLong(8)) != 0, ((int) sQLiteStatementPrepare3.getLong(9)) != 0, ((int) sQLiteStatementPrepare3.getLong(10)) != 0, sQLiteStatementPrepare3.getLong(11), sQLiteStatementPrepare3.getLong(12), WorkTypeConverters.byteArrayToSetOfTriggers(sQLiteStatementPrepare3.getBlob(13)));
                        Object objA5 = wv0.A(ibVar5, sQLiteStatementPrepare3.getText(0));
                        objA5.getClass();
                        List list4 = (List) objA5;
                        Object objA6 = wv0.A(ibVar6, sQLiteStatementPrepare3.getText(0));
                        objA6.getClass();
                        arrayList3.add(new WorkSpec.WorkInfoPojo(text9, stateIntToState3, dataFromByteArray3, j13, j14, j15, constraints3, i23, backoffPolicyIntToBackoffPolicy3, j16, j17, i25, i24, j18, i26, list4, (List) objA6));
                        i = 17;
                        i2 = 16;
                        i3 = 15;
                        i4 = 14;
                        i5 = 4;
                        i6 = 3;
                        i7 = 2;
                        i9 = 0;
                        break;
                    }
                    return arrayList3;
                } finally {
                    sQLiteStatementPrepare3.close();
                }
        }
    }
}
