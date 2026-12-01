package defpackage;

import androidx.room.AmbiguousColumnResolver;
import androidx.room.util.SQLiteStatementUtil;
import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteStatement;
import androidx.work.impl.model.SystemIdInfo;
import androidx.work.impl.model.SystemIdInfoDao_Impl;
import androidx.work.impl.model.WorkSpecDao_Impl;
import java.io.Serializable;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class l02 implements Function1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Serializable b;
    public final /* synthetic */ int c;

    public /* synthetic */ l02(int i, String str) {
        this.a = (byte) 2;
        this.c = i;
        this.b = str;
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) throws Exception {
        byte b = this.a;
        int i = this.c;
        Serializable serializable = this.b;
        switch (b) {
            case 0:
                String str = (String) serializable;
                SQLiteConnection sQLiteConnection = (SQLiteConnection) obj;
                SystemIdInfoDao_Impl.Companion companion = SystemIdInfoDao_Impl.Companion;
                sQLiteConnection.getClass();
                SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare("DELETE FROM SystemIdInfo where work_spec_id=? AND generation=?");
                try {
                    sQLiteStatementPrepare.mo10bindText(1, str);
                    sQLiteStatementPrepare.mo8bindLong(2, i);
                    sQLiteStatementPrepare.step();
                    return w82.INSTANCE;
                } finally {
                    sQLiteStatementPrepare.close();
                }
            case 1:
                String str2 = (String) serializable;
                SQLiteConnection sQLiteConnection2 = (SQLiteConnection) obj;
                SystemIdInfoDao_Impl.Companion companion2 = SystemIdInfoDao_Impl.Companion;
                sQLiteConnection2.getClass();
                SQLiteStatement sQLiteStatementPrepare2 = sQLiteConnection2.prepare("SELECT * FROM SystemIdInfo WHERE work_spec_id=? AND generation=?");
                try {
                    sQLiteStatementPrepare2.mo10bindText(1, str2);
                    sQLiteStatementPrepare2.mo8bindLong(2, i);
                    return sQLiteStatementPrepare2.step() ? new SystemIdInfo(sQLiteStatementPrepare2.getText(SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "work_spec_id")), (int) sQLiteStatementPrepare2.getLong(SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "generation")), (int) sQLiteStatementPrepare2.getLong(SQLiteStatementUtil.getColumnIndexOrThrow(sQLiteStatementPrepare2, "system_id"))) : null;
                } finally {
                    sQLiteStatementPrepare2.close();
                }
            case 2:
                String str3 = (String) serializable;
                SQLiteConnection sQLiteConnection3 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion3 = WorkSpecDao_Impl.Companion;
                sQLiteConnection3.getClass();
                SQLiteStatement sQLiteStatementPrepare3 = sQLiteConnection3.prepare("UPDATE workspec SET stop_reason=? WHERE id=?");
                try {
                    sQLiteStatementPrepare3.mo8bindLong(1, i);
                    sQLiteStatementPrepare3.mo10bindText(2, str3);
                    sQLiteStatementPrepare3.step();
                    return w82.INSTANCE;
                } finally {
                    sQLiteStatementPrepare3.close();
                }
            case 3:
                String str4 = (String) serializable;
                SQLiteConnection sQLiteConnection4 = (SQLiteConnection) obj;
                WorkSpecDao_Impl.Companion companion4 = WorkSpecDao_Impl.Companion;
                sQLiteConnection4.getClass();
                SQLiteStatement sQLiteStatementPrepare4 = sQLiteConnection4.prepare("UPDATE workspec SET next_schedule_time_override=9223372036854775807 WHERE (id=? AND next_schedule_time_override_generation=?)");
                try {
                    sQLiteStatementPrepare4.mo10bindText(1, str4);
                    sQLiteStatementPrepare4.mo8bindLong(2, i);
                    sQLiteStatementPrepare4.step();
                    return w82.INSTANCE;
                } finally {
                    sQLiteStatementPrepare4.close();
                }
            default:
                ArrayList arrayList = (ArrayList) serializable;
                List list = (List) obj;
                AmbiguousColumnResolver ambiguousColumnResolver = AmbiguousColumnResolver.INSTANCE;
                list.getClass();
                Iterator it = list.iterator();
                if (!it.hasNext()) {
                    kq0.p();
                    return null;
                }
                int iIntValue = ((Number) it.next()).intValue();
                while (it.hasNext()) {
                    int iIntValue2 = ((Number) it.next()).intValue();
                    if (iIntValue > iIntValue2) {
                        iIntValue = iIntValue2;
                    }
                }
                Iterator it2 = list.iterator();
                if (!it2.hasNext()) {
                    kq0.p();
                    return null;
                }
                int iIntValue3 = ((Number) it2.next()).intValue();
                while (it2.hasNext()) {
                    int iIntValue4 = ((Number) it2.next()).intValue();
                    if (iIntValue3 < iIntValue4) {
                        iIntValue3 = iIntValue4;
                    }
                }
                ((List) arrayList.get(i)).add(new i6(new dm0(iIntValue, iIntValue3, 1), list));
                return w82.INSTANCE;
        }
    }

    public /* synthetic */ l02(Serializable serializable, int i, byte b) {
        this.a = b;
        this.b = serializable;
        this.c = i;
    }
}
